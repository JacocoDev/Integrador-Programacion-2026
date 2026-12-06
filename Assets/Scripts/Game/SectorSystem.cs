using UnityEngine;

public class SectorSystem : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;

    [Header("Sector Configuration")]
    [HideInInspector] public int sectorCount = 4;
    [SerializeField] private float sectorRadius = 12f;

    [Header("Feedback")]
    [SerializeField] private Color aimedColor;
    [SerializeField] private Color shotColor;
    [SerializeField] private float shotFlashDuration = 0.15f;

    [HideInInspector] public int currentSector = -1;
    [HideInInspector] public Transform[] sectorTransforms;

    private MeshRenderer[] sectorRenderers;
    private Material[] sectorMaterials;

    private int lastShotSector = -1;

    private float shotFlashTimer;
    private float initialPlayerRotationY;

    private void Awake()
    {
        sectorCount = GameSettings.sectorCount;
        initialPlayerRotationY = player.eulerAngles.y;

        CreateSectors();
    }

    private void Update()
    {
        UpdateCurrentSector();
        UpdateShotFlash();
        UpdateSectorVisuals();
    }

    private void CreateSectors()
    {
        sectorTransforms = new Transform[sectorCount];
        sectorRenderers = new MeshRenderer[sectorCount];
        sectorMaterials = new Material[sectorCount];

        float anglePerSector = 360f / sectorCount;

        for (int i = 0; i < sectorCount; i++)
        {
            GameObject sector = new($"Sector {i}");

            sector.transform.SetParent(transform);
            sector.transform.localPosition = Vector3.zero;
            sector.transform.localRotation = Quaternion.Euler(0f, -anglePerSector / 2f + i * anglePerSector, 0f);

            MeshFilter meshFilter = sector.AddComponent<MeshFilter>();
            MeshRenderer meshRenderer = sector.AddComponent<MeshRenderer>();

            meshFilter.mesh = CreateSectorMesh(anglePerSector);

            Material material = new(Shader.Find("Universal Render Pipeline/Lit"));
            material.color = aimedColor;

            meshRenderer.material = material;
            meshRenderer.enabled = false;

            sectorTransforms[i] = sector.transform;
            sectorRenderers[i] = meshRenderer;
            sectorMaterials[i] = material;
        }
    }

    private Mesh CreateSectorMesh(float angle)
    {
        Mesh mesh = new();

        int segments = 20;
        Vector3[] vertices = new Vector3[segments + 2];
        int[] triangles = new int[segments * 3];

        for (int i = 0; i <= segments; i++)
        {
            float currentAngle = angle / segments * i;
            vertices[i + 1] = GetPointOnCircle(currentAngle);
        }

        for (int i = 0; i < segments; i++)
        {
            int triangleIndex = i * 3;

            triangles[triangleIndex] = 0;
            triangles[triangleIndex + 1] = i + 1;
            triangles[triangleIndex + 2] = i + 2;
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        return mesh;
    }

    private Vector3 GetPointOnCircle(float angle)
    {
        float radians = angle * Mathf.Deg2Rad;

        return new Vector3(
            Mathf.Sin(radians) * sectorRadius,
            0f,
            Mathf.Cos(radians) * sectorRadius
        );
    }

    private void UpdateCurrentSector()
    {
        float relativeAngle = Mathf.DeltaAngle(initialPlayerRotationY, player.eulerAngles.y);
        float sectorAngle = 360f / sectorCount;
        float adjustedAngle = Mathf.Repeat(relativeAngle + sectorAngle / 2f, 360f);

        currentSector = Mathf.FloorToInt(adjustedAngle / sectorAngle);
    }

    private void UpdateShotFlash()
    {
        if (shotFlashTimer <= 0f) return;

        shotFlashTimer -= Time.deltaTime;

        if (shotFlashTimer > 0f) return;

        lastShotSector = -1;
    }

    private void UpdateSectorVisuals()
    {
        for (int i = 0; i < sectorRenderers.Length; i++)
        {
            if (i == lastShotSector)
            {
                sectorMaterials[i].color = shotColor;
                sectorRenderers[i].enabled = true;
            }
            else if (i == currentSector)
            {
                sectorMaterials[i].color = aimedColor;
                sectorRenderers[i].enabled = true;
            }
            else
            {
                sectorRenderers[i].enabled = false;
            }
        }
    }

    public int ShootCurrentSector()
    {
        if (currentSector < 0) return -1;

        lastShotSector = currentSector;
        shotFlashTimer = shotFlashDuration;

        return currentSector;
    }
}