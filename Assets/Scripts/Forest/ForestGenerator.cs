/// <remarks>
/// **Nota importante:** Este archivo se podría borrar antes del examen.
/// </remarks>

using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class ForestTreeType
{
    public GameObject prefab;
    public int amount = 10;
}

[ExecuteAlways]
public class ForestGenerator : MonoBehaviour
{
    [Header("Modelos de arboles")]
    [SerializeField] private List<ForestTreeType> treeTypes = new();

    [Header("Generacion")]
    [SerializeField] private float minRadius = 12f;
    [SerializeField] private float maxRadius = 25f;
    [SerializeField] private int seed = 12345;

    private float minTreeScale = 0.75f;
    private float maxTreeScale = 1.25f;
    private float minSeparation = 4f;
    private int maxAttemptsPerTree = 100;

    private bool isGenerating;
    private bool needsRegeneration;

    private void OnEnable()
    {
        if (Application.isPlaying == false)
        {
            needsRegeneration = true;
        }
    }

    private void OnValidate()
    {
        if (minRadius < 0f)
        {
            minRadius = 0f;
        }

        if (maxRadius < minRadius)
        {
            maxRadius = minRadius;
        }

        for (int i = 0; i < treeTypes.Count; i++)
        {
            if (treeTypes[i].amount < 0)
            {
                treeTypes[i].amount = 0;
            }
        }

        if (Application.isPlaying == false)
        {
            needsRegeneration = true;
        }
    }

    private void Update()
    {
        if (Application.isPlaying) return;

        if (needsRegeneration)
        {
            needsRegeneration = false;
            GenerateTrees();
        }
    }

    private void AlignTreeToGround(GameObject tree)
    {
        Renderer[] renderers = tree.GetComponentsInChildren<Renderer>();

        if (renderers.Length == 0) return;

        float lowestPoint = float.MaxValue;

        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i].enabled == false) continue;

            if (renderers[i].bounds.min.y < lowestPoint)
            {
                lowestPoint = renderers[i].bounds.min.y;
            }
        }

        if (lowestPoint == float.MaxValue) return;

        float correctionY = transform.position.y - lowestPoint;

        tree.transform.position += new Vector3(0f, correctionY, 0f);
    }

    [ContextMenu("Regenerar bosque")]
    public void GenerateTrees()
    {
        if (isGenerating) return;

        isGenerating = true;

        ClearGeneratedTrees();

        Random.InitState(seed);

        List<Vector3> positions = new();
        List<float> separationRadii = new();

        int totalTrees = 0;

        for (int i = 0; i < treeTypes.Count; i++)
        {
            if (treeTypes[i].prefab != null)
            {
                totalTrees += treeTypes[i].amount;
            }
        }

        int attempts = 0;
        int totalAttempts = totalTrees * maxAttemptsPerTree;

        for (int i = 0; i < treeTypes.Count; i++)
        {
            GameObject prefab = treeTypes[i].prefab;
            int amount = treeTypes[i].amount;

            if (prefab == null || amount <= 0) continue;

            for (int j = 0; j < amount; j++)
            {
                bool validPosition = false;
                Vector3 position = transform.position;
                float treeScale = Random.Range(minTreeScale, maxTreeScale);

                while (validPosition == false && attempts < totalAttempts)
                {
                    attempts++;

                    float angle = Random.Range(0f, 360f);
                    float radius = Random.Range(minRadius, maxRadius);
                    float radians = angle * Mathf.Deg2Rad;

                    position = transform.position;
                    position.x += Mathf.Cos(radians) * radius;
                    position.z += Mathf.Sin(radians) * radius;

                    validPosition = true;

                    for (int k = 0; k < positions.Count; k++)
                    {
                        float distance = Vector2.Distance(
                            new Vector2(position.x, position.z),
                            new Vector2(positions[k].x, positions[k].z)
                        );

                        float requiredDistance = minSeparation * (treeScale + separationRadii[k]) * 0.5f;

                        if (distance < requiredDistance)
                        {
                            validPosition = false;
                            break;
                        }
                    }

                    if (validPosition)
                    {
                        positions.Add(position);
                        separationRadii.Add(treeScale);
                    }
                }

                if (validPosition)
                {
                    GameObject tree = Instantiate(prefab, position, Quaternion.identity, transform);

                    tree.name = "Forest_" + prefab.name + "_" + j;
                    tree.transform.localScale = prefab.transform.localScale * treeScale;

                    float randomY = Random.Range(0f, 360f);

                    Quaternion rotationCorrection = Quaternion.Euler(-90f, 0f, 0f);
                    tree.transform.rotation = Quaternion.Euler(0f, randomY, 0f) * rotationCorrection;

                    AlignTreeToGround(tree);
                }
                else
                {
                    break;
                }
            }
        }

        isGenerating = false;
    }

    [ContextMenu("Eliminar bosque generado")]
    public void ClearGeneratedTrees()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);

            if (child.name.StartsWith("Forest_"))
            {
                if (Application.isPlaying)
                {
                    Destroy(child.gameObject);
                }
                else
                {
                    DestroyImmediate(child.gameObject);
                }
            }
        }
    }
}