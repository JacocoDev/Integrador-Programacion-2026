**## Implementado hasta el momento (Jueves 29/10)**

A partir de la quinta entrega se continuó desarrollando el proyecto, incorporando nuevas mecánicas para la escopeta, mejoras en el comportamiento y audio de los enemigos, ajustes al sistema de oleadas y una ampliación de las opciones de configuración. También se desarrolló un sistema de navegación mediante carteles interactivos, transiciones entre escenas y persistencia del entorno, junto con nuevos ajustes de audio y mejoras en la interfaz.

**## Player FPS**

* Se mantiene el jugador en primera persona utilizando una `Capsule` como cuerpo y una cámara configurada mediante:
  * `CameraPivot`
  * `Main Camera`
* La cámara permite controlar la orientación horizontal y vertical mediante el sistema **Unity Input System**, utilizando la acción `Look` vinculada al movimiento del mouse.
* La sensibilidad se configura desde el menú de Settings y se almacena mediante `PlayerPrefs`, conservando el valor entre ejecuciones.
* El cursor permanece bloqueado y oculto durante la partida. Al finalizar, se desbloquea y vuelve a estar visible.

**## Sistema de sectores**

* El escenario se divide en una cantidad configurable de sectores mediante `SectorSystem.cs`.
* Se permiten configuraciones de 4, 6 u 8 direcciones, distribuyendo cada sector en una porción equivalente de los 360°.
* La orientación inicial del jugador funciona como referencia para determinar las direcciones, sin depender de una orientación geográfica específica.
* El sistema identifica el sector al que apunta el jugador y proporciona información a los sistemas de disparo y aparición de enemigos.
* El sector apuntado se resalta visualmente en amarillo y cambia a rojo al realizar un disparo.
* Los enemigos aparecen asociados a un sector determinado, permitiendo que el jugador los ataque apuntando en la dirección correspondiente.

**## Sistema de disparo**

* La escopeta utiliza el sistema **Unity Input System**, con una acción `Fire` vinculada al botón izquierdo del mouse.
* Cada disparo consume un cartucho y utiliza el sector al que apunta el jugador para localizar enemigos mediante `EnemySystem`.
* Se mantiene un tiempo de bloqueo entre disparos para evitar ejecuciones consecutivas no deseadas.
* El disparo no puede realizarse durante una recarga, mientras exista un bloqueo activo o cuando no haya munición disponible.
* Se incorporó una mecánica de accionamiento manual de la recámara mediante la acción `Rack`. Después de disparar, la recámara queda vacía y es necesario accionar la escopeta antes de poder realizar otro disparo.
* Si se intenta disparar sin haber accionado la recámara, no se produce el disparo y se registra un error que genera feedback visual y sonoro.
* El sistema diferencia entre los cartuchos disponibles, el estado de la recámara y los cartuchos que ya fueron disparados.
* El disparo produce retroceso y efectos de sonido, además de aplicar daño al enemigo alcanzado.

**## Sistema de munición y recarga**

* La cantidad máxima de munición se configura mediante `GameSettings`.
* La recarga se realiza de manera individual, incorporando un cartucho por cada etapa de carga.
* Se utiliza la acción `Reload` para iniciar la recarga. Mantenerla permite continuar cargando cartuchos mientras haya espacio disponible.
* La recarga se divide en distintas fases:
  * `Lowering`: descenso de la escopeta.
  * `RotatingDown`: rotación hacia la posición de carga.
  * `Loading`: incorporación de cartuchos.
  * `RotatingUp`: regreso de la escopeta a su posición original.
  * `Raising`: elevación hasta la posición de disparo.
* Se permite interrumpir la recarga y revertir parcialmente el movimiento durante la fase de retorno. Si se vuelve a solicitar la recarga, el sistema puede continuar con el proceso.
* Durante las fases correspondientes, el disparo permanece bloqueado.
* Se incorporó la acción `Rack`, que permite accionar manualmente la recámara y preparar el siguiente disparo.
* El sistema contempla diferentes situaciones de accionamiento, incluyendo la presencia de un cartucho en la recámara o la necesidad de retirar el estado de cartucho disparado.
* Se registran contadores de disparos, errores, intentos de disparo sin accionar la recámara, accionamientos y etapas de carga. Estos datos son utilizados por los sistemas de animación y audio.

**## Estructura de la escopeta**

* La escopeta se encuentra dentro del jugador, organizada mediante un objeto padre llamado `Shotgun Holder`.
* Este objeto contiene los scripts `Shotgun`, `ShotgunAnimation` y `ShotgunAudio`, además del `AudioSource`.
* El modelo 3D de la escopeta se encuentra como hijo de `Shotgun Holder`, utilizando su propio prefab y transformación.
* Esta separación permite que las animaciones modifiquen el contenedor sin alterar directamente la transformación propia del modelo 3D.

**## Sistema de animaciones de la escopeta**

* `ShotgunAnimation` controla las animaciones sobre el objeto `Shotgun Holder`.
* Se implementó el retroceso producido al disparar, modificando temporalmente la posición y rotación de la escopeta y recuperando gradualmente su posición original.
* La recarga cuenta con animaciones diferenciadas para cada una de sus fases.
* Se incorporó una vibración horizontal para representar errores de disparo o intentos de utilizar la escopeta sin accionar la recámara.
* Al finalizar las acciones, el sistema recupera la transformación original de la escopeta.

**## Sistema de enemigos**

* Se mantiene una estructura modular para los enemigos, utilizando `EnemyData` para configurar sus características y separando la lógica principal de las animaciones y el audio.
* `EnemySystem` administra la aparición de enemigos, su asociación con los sectores y el registro de los enemigos activos.
* Cada enemigo recibe las referencias necesarias al jugador, `GameManager` y sus datos de configuración al ser inicializado.
* Los enemigos pueden tener distintas cantidades de vida, puntuaciones, velocidades y tiempos de ataque según su tipo y dificultad.
* Se mantiene el sistema de búsqueda de enemigos por sector, permitiendo que los disparos afecten al enemigo correspondiente.
* Los enemigos que mueren dejan de ejecutar su comportamiento normal y permanecen en escena durante su secuencia de muerte. Una vez finalizada la animación, `EnemySystem` se encarga de retirarlos y destruirlos.

**## Tipos de enemigos**

Se mantienen cuatro tipos de enemigos, cada uno con características propias configuradas mediante `EnemyData`.

* **Normal Zombie**
  * Posee 1 punto de vida.
  * No tiene grito especial de aparición ni efecto de aturdimiento al recibir daño.
* **Brute Zombie**
  * Cuenta con parámetros propios de movimiento y ataque.
  * Su aparición aumenta progresivamente durante las primeras oleadas.
* **Fast Zombie**
  * Se caracteriza por una velocidad de movimiento superior.
  * Reproduce un grito antes de comenzar a avanzar y permanece en preparación durante un tiempo configurable.
* **Tank Zombie**
  * Posee 2 puntos de vida, por lo que necesita recibir dos disparos para morir.
  * Al recibir el primer disparo puede quedar aturdido, deteniendo temporalmente su avance.

Todos los tipos comparten los sistemas generales de movimiento, ataque, daño, muerte, animación y audio. Las diferencias se establecen mediante sus respectivos datos de configuración.

**## Sistema de vida y daño de los enemigos**

* La vida inicial de cada enemigo se determina mediante `EnemyData`.
* Al recibir un disparo, se reduce su vida según el daño correspondiente.
* Cuando la vida llega a cero, comienza una secuencia de muerte que detiene su comportamiento habitual y ejecuta la animación correspondiente.
* Los enemigos no se destruyen inmediatamente al morir. Permanecen en escena hasta que finaliza la secuencia de muerte.
* `EnemySystem` detecta cuándo un enemigo está listo para ser eliminado y se encarga de destruirlo.
* La puntuación correspondiente se otorga únicamente cuando el enemigo muere, no por cada disparo recibido.

**## Sistema de movimiento y ataque de los enemigos**

* Los enemigos avanzan horizontalmente hacia la posición del jugador.
* La velocidad de movimiento se configura mediante `EnemyData` y puede variar según la dificultad.
* Al alcanzar una distancia de ataque de 2 unidades respecto al jugador, el enemigo detiene su avance e inicia el ataque.
* Cada enemigo dispone de un tiempo de espera entre ataques, configurable según su tipo y dificultad.
* El ataque utiliza una animación de inclinación hacia el jugador.
* El daño al jugador se aplica en el momento correspondiente de la animación y no simplemente al comenzar el ataque.
* Una vez completado el movimiento, el enemigo recupera su orientación original y continúa con su comportamiento.

**## Sistema de estados de los enemigos**

Se mantienen los siguientes estados para controlar el comportamiento de cada enemigo:

* `Preparing`: el enemigo permanece en preparación antes de comenzar a avanzar. Se utiliza, por ejemplo, para los enemigos que reproducen un grito al aparecer.
* `Moving`: el enemigo avanza hacia el jugador.
* `Attacking`: el enemigo ejecuta su animación de ataque y aplica daño al jugador.
* `Stunned`: el enemigo queda temporalmente aturdido y detiene su movimiento.
* `Dying`: el enemigo inicia su secuencia de muerte y deja de ejecutar sus comportamientos habituales.

**## Sistema de animaciones de los enemigos**

* Se mantiene `EnemyAnimation` como sistema independiente encargado de controlar las animaciones de los enemigos.
* Durante el ataque, el modelo se inclina hacia el jugador durante un tiempo configurable.
* El daño se aplica al completar el movimiento correspondiente y luego el modelo vuelve a su rotación original.
* Al morir, el objeto del enemigo realiza una animación de caída hacia el suelo.
* La caída utiliza una duración configurable y una orientación determinada en función de la posición del jugador.
* Al finalizar la animación, `EnemyAnimation` informa a `Enemy` que el objeto ya puede ser destruido por `EnemySystem`.

**## Sistema de audio**

* Se mantiene una estructura modular para administrar los sonidos del juego, separando el audio del jugador, la escopeta, los enemigos, las oleadas y el ambiente.
* Se utiliza `AudioMixer` para controlar los distintos grupos de volumen:
  * `MasterVolume`
  * `PlayerVolume`
  * `ShotgunVolume`
  * `ZombiesVolume`
  * `WavesVolume`
  * `UIVolume`
  * `AmbientVolume`
* Los sonidos de los enemigos utilizan audio espacial 3D, mientras que los sonidos del jugador, la escopeta y las oleadas utilizan reproducción 2D.
* Los volúmenes de los distintos grupos pueden modificarse desde el menú de Settings.

**## Audio del jugador**

* `PlayerAudio` detecta los cambios en la vida del jugador.
* Cuando recibe daño y continúa con vida, reproduce el sonido correspondiente.
* Si la vida llega a cero, reproduce el sonido de muerte en lugar del sonido habitual de daño.
* El volumen se controla mediante el grupo correspondiente del `AudioMixer`.

**## Audio de la escopeta**

* `ShotgunAudio` administra los sonidos relacionados con las acciones de la escopeta.
* Se reproducen efectos para:
  * Disparo.
  * Descenso y elevación durante la recarga.
  * Incorporación de cartuchos.
  * Errores de acción.
  * Accionamiento de la recámara.
  * Caída de un cartucho.
  * Intentos de disparo sin haber accionado la recámara.
* Los sonidos se sincronizan con los estados y contadores registrados por `Shotgun`.
* El sonido de caída del cartucho se programa teniendo en cuenta la duración del clip de accionamiento.

**## Audio de los enemigos**

* `EnemyAudio` administra los sonidos de cada enemigo utilizando fuentes de audio separadas para pasos y efectos.
* Los pasos y gemidos se reproducen con intervalos aleatorios configurados mediante `EnemyData`.
* Los sonidos normales se interrumpen durante los ataques y mientras se reproducen determinados efectos.
* Al comenzar un ataque, se reproduce el sonido correspondiente.
* Los enemigos pueden reproducir un grito al aparecer y un sonido específico al quedar aturdidos.
* Al morir, se detienen los sonidos normales y se reproduce el efecto de muerte.
* Los clips y los intervalos de reproducción se configuran individualmente para cada tipo de enemigo.

**## Audio de las oleadas**

* `WaveAudio` administra los sonidos asociados al inicio y finalización de las oleadas.
* Reproduce el sonido de inicio cuando termina el tiempo de espera correspondiente.
* Al completar una oleada, reproduce el sonido de finalización, exceptuando el primer ciclo.
* El sistema detecta los cambios de estado y evita reproducir repetidamente los mismos efectos.

**## Audio ambiental**

* Se incorporó `AmbientAudio` para reproducir un sonido ambiental durante la escena.
* Al comenzar, asigna el clip configurado al `AudioSource` y comienza su reproducción.
* Actualmente, el `AudioSource` está configurado en modo Loop para mantener la reproducción continua.
* Su volumen se controla mediante el grupo `AmbientVolume` del `AudioMixer`.

**## Sistema de generación del bosque**

* Se incorporó `ForestGenerator` para generar árboles de manera automática a partir de distintos prefabs configurados en el Inspector.
* Cada tipo de árbol permite establecer una cantidad determinada de instancias.
* La generación distribuye los árboles dentro de un área circular delimitada por un radio mínimo y uno máximo.
* Se utilizan escalas aleatorias y rotaciones opcionales para variar la distribución y apariencia de los árboles.
* El sistema contempla una separación mínima entre árboles, utilizando sus escalas para determinar las distancias necesarias.
* Se utiliza una semilla configurable para controlar la generación aleatoria y permitir obtener una distribución reproducible.
* La generación y actualización del bosque están orientadas al modo de edición de Unity, permitiendo regenerar los árboles al modificar los parámetros.
* Los árboles generados se identifican mediante un prefijo en sus nombres, lo que permite eliminarlos y regenerarlos sin afectar otros objetos.

**## Persistencia del entorno entre escenas**

* Se incorporó `ForestEnvironmentPersistence` para conservar la configuración del entorno al cambiar de escena.
* El objeto `Environment` se encuentra actualmente en la escena `Main Menu` y contiene:
  * `Forest`, que incluye `ForestGenerator`.
  * `Fog`.
  * `Plane`.
  * `Directional Light`.
* El bosque se genera inicialmente en la escena `Main Menu` y se conserva al pasar a las demás escenas, sin volver a generarse en cada cambio.
* `ForestEnvironmentPersistence` utiliza `DontDestroyOnLoad` para mantener la información del entorno y restaurar los parámetros de iluminación.
* Se conservan la configuración del Skybox, la iluminación ambiental, la niebla, la intensidad de las reflexiones y la referencia a la luz direccional.
* Al aplicar la configuración, se actualiza la iluminación dinámica mediante `DynamicGI.UpdateEnvironment()`.

**## Sistema de generación probabilística de enemigos**

* `EnemySpawnSystem` determina qué tipo de enemigo debe aparecer en función de la oleada actual.
* Se utiliza un sistema de probabilidades dinámicas basado en curvas de distribución gaussiana.
* Cada tipo de enemigo tiene una oleada de aparición máxima (`peak wave`) y un parámetro de dispersión (`spread`) que determina cómo varía su probabilidad alrededor de ese punto.
* Las probabilidades se normalizan para que la suma total sea del 100%.
* La selección se realiza aleatoriamente según las probabilidades calculadas.
* Los enemigos pueden aparecer antes o después de su oleada máxima, aunque su probabilidad disminuye a medida que se alejan de ese punto.
* El sistema permite que los distintos tipos de enemigos continúen apareciendo en oleadas avanzadas, evitando que alguno quede completamente excluido.

**## Probabilidades según dificultad**

Las oleadas máximas de aparición de cada tipo de enemigo varían según la dificultad seleccionada.

| Tipo de enemigo | Easy | Hard |
|---|---:|---:|
| Normal Zombie | 3 | 2 |
| Brute Zombie | 6 | 4 |
| Fast Zombie | 9 | 6 |
| Tank Zombie | 12 | 8 |

La dificultad modifica la distribución de probabilidades y adelanta la aparición de los enemigos más peligrosos en el modo Hard.

**## Sistema de aparición de enemigos**

* `EnemySystem` solicita a `EnemySpawnSystem` el tipo de enemigo que debe aparecer.
* Se selecciona aleatoriamente uno de los sectores disponibles y se determina una posición de aparición a partir de su dirección.
* El enemigo se instancia como hijo del sector correspondiente.
* Durante la inicialización se asignan las referencias al jugador, `GameManager` y `EnemyData`.
* Los enemigos activos se almacenan en una lista para poder localizarlos y administrarlos.
* Al disparar, el sistema busca el enemigo correspondiente al sector apuntado.
* Cuando un enemigo muere, se mantiene registrado hasta que finaliza su animación y puede ser eliminado.
* El sistema permite consultar la cantidad de enemigos que permanecen vivos.

**## Sistema de oleadas**

* `WaveSystem` administra la progresión de las oleadas y la cantidad de enemigos que deben aparecer.
* Se incorporó un tiempo de espera inicial antes de comenzar la primera oleada.
* La cantidad inicial de enemigos depende de la dificultad:
  * Easy: 3 enemigos.
  * Hard: 5 enemigos.
* La cantidad total aumenta en uno por cada nueva oleada, hasta alcanzar un máximo de 10 enemigos.
* Los enemigos aparecen secuencialmente: no se genera otro mientras haya uno vivo.
* Entre apariciones se utiliza un tiempo aleatorio configurable mediante `GameSettings`, que varía según la dificultad.
* Cuando todos los enemigos de una oleada fueron generados y eliminados, comienza un tiempo de espera de 10 segundos antes de iniciar la siguiente.
* Al completar una oleada, se otorgan los puntos correspondientes y se actualiza la interfaz con la información de la próxima.

**## Sistema de puntuación**

* `ScoreManager` administra la puntuación acumulada durante la partida.
* Cada tipo de enemigo otorga una cantidad de puntos diferente, configurada mediante `EnemyData`.
* También se otorgan puntos adicionales al completar una oleada.
* Se mantiene un registro de los enemigos eliminados por tipo para mostrar un resumen al finalizar la partida.
* La puntuación se actualiza en la interfaz y se utilizan notificaciones para informar los puntos obtenidos.

**## Multiplicador de puntuación**

* La dificultad modifica la puntuación obtenida mediante un multiplicador:
  * Easy: 1x.
  * Hard: 1.5x.
* El multiplicador se aplica sobre los puntos base obtenidos por enemigos y oleadas.

**## Sistema de interfaz**

* `UIManager` administra los elementos principales de la interfaz durante la partida.
* Se muestra la munición disponible, la vida del jugador, la oleada actual, la puntuación y la cantidad de enemigos eliminados respecto del total.
* Se informa cuándo se completa una oleada y cuánto falta para comenzar la siguiente.
* Las notificaciones muestran los puntos obtenidos y el tipo de enemigo correspondiente.
* Se incorporó una indicación visual del estado de la recámara: cuando es necesario accionar la escopeta, el indicador de munición cambia a rojo.
* Al finalizar la partida, la interfaz muestra el mensaje de Game Over, la puntuación final, un resumen de resultados y el acceso a Leaderboards.

**## Sistema de Game Over**

* Cuando la vida del jugador llega a cero, se activa el estado Game Over.
* Se detiene el tiempo de juego para impedir que los sistemas continúen procesando la partida.
* El cursor se desbloquea y vuelve a estar visible.
* Se muestra la puntuación final y un resumen de los resultados obtenidos.
* Se habilita el acceso a Leaderboards.
* Antes de cambiar de escena, se guardan temporalmente los datos de la partida para utilizarlos durante el registro del resultado.

**## Sistema de Leaderboards**

* Se mantiene un sistema de clasificación local que almacena los resultados en formato JSON dentro de `Application.persistentDataPath`.
* Cada registro contiene:
  * Nombre del jugador.
  * Puntuación.
  * Dificultad.
  * Cantidad de direcciones.
  * Fecha del resultado.
* Los resultados se ordenan por puntuación de mayor a menor. En caso de empate, se prioriza el registro anterior.
* Se conservan hasta 25 resultados por categoría.
* Se permite consultar las clasificaciones correspondientes a partidas de 4, 6 u 8 direcciones.
* La información se almacena localmente, sin utilizar un servidor externo.

**## Registro de resultados**

* Al acceder a Leaderboards desde una partida finalizada, se recuperan los datos guardados temporalmente.
* Se solicita al jugador que ingrese un nombre para registrar su resultado.
* El jugador puede confirmar el registro o elegir omitirlo.
* Una vez confirmado, el resultado se incorpora a la clasificación correspondiente, respetando el orden y los límites establecidos.

**## Sistema de configuración de partida**

* `GameSettings` administra los parámetros de cada partida y permite conservarlos al cambiar de escena.
* Se pueden configurar:
  * Cantidad de sectores.
  * Dificultad.
  * Vida del jugador.
  * Munición máxima.
  * Tiempo mínimo entre apariciones.
  * Tiempo máximo entre apariciones.
* Al abrir el menú de configuración de partida, `GameConfigurationMenu` ejecuta `GameSettings.Reset()` para reiniciar la configuración de partida.

**## Dificultad**

Se mantienen dos niveles de dificultad con diferencias en los parámetros del jugador, la aparición de enemigos y el comportamiento de estos.

* **Easy**
  * 3 puntos de vida para el jugador.
  * 6 cartuchos de munición.
  * Intervalos de aparición de enemigos de 3 a 5 segundos.
  * Multiplicador de puntuación de 1x.
  * Utiliza los parámetros Easy de `EnemyData`.
* **Hard**
  * 1 punto de vida para el jugador.
  * 6 cartuchos de munición.
  * Intervalos de aparición de enemigos de 1,5 a 3 segundos.
  * Multiplicador de puntuación de 1.5x.
  * Utiliza los parámetros Hard de `EnemyData`.

La dificultad también modifica la velocidad de movimiento, los tiempos de ataque, los tiempos de preparación y aturdimiento y la distribución de probabilidades de aparición de los enemigos.

**## Menú principal**

* Se mantiene el menú principal como punto de acceso a las distintas secciones del juego.
* Incluye las opciones para iniciar una partida, acceder a Leaderboards, abrir Settings, consultar Credits y salir del juego.
* La navegación se realiza mediante carteles interactivos que permiten seleccionar y confirmar las opciones.

**## Menú de configuración de partida**

* Permite seleccionar la cantidad de direcciones: 4, 6 u 8.
* Permite seleccionar la dificultad: Easy o Hard.
* Las selecciones actualizan los valores correspondientes de `GameSettings`.
* Se incorporó un sistema de selección y confirmación de opciones mediante carteles.
* Para habilitar el inicio de la partida, primero deben confirmarse las opciones correspondientes a la cantidad de direcciones y la dificultad.
* La opción `Customize Parameters` continúa sin estar implementada.

**## Sistema de navegación mediante carteles**

* Se incorporó un sistema general de navegación basado en carteles interactivos.
* Cada cartel utiliza `MenuOption` para definir su acción, grupo, textos, escena asociada y otros parámetros necesarios.
* `MenuSelectionController` utiliza un Raycast desde la cámara para detectar los carteles sobre los que interactúa el jugador.
* Al hacer clic una primera vez, se selecciona una opción. Al hacer clic nuevamente sobre ella, se confirma.
* Las opciones pueden organizarse en grupos para establecer un orden de selección y controlar cuáles se encuentran disponibles.
* Al confirmar una opción, `MenuTransitionController` ejecuta una animación física: el cartel deja de ser cinemático, recibe un impulso en dirección a la cámara y una fuerza hacia arriba, además de una rotación.
* Después de un tiempo configurable, se ejecuta la acción correspondiente.
* Se incorporaron opciones de navegación para regresar al menú principal desde Settings, Leaderboards y Credits mediante carteles `Return`.
* El sistema permite configurar acciones para cargar escenas, salir del juego, establecer la cantidad de sectores y seleccionar la dificultad.

**## Sistema de transiciones entre escenas**

* Se incorporó `SceneTransitionManager` para administrar las transiciones entre escenas.
* El sistema utiliza un singleton persistente mediante `DontDestroyOnLoad`.
* Las escenas se cargan de manera aditiva para permitir realizar una transición visual entre la cámara de la escena anterior y la de la nueva.
* La transición se desarrolla en dos tramos:
  * Primero se rota la cámara de la escena anterior mientras se carga la nueva escena.
  * Luego se activa la nueva escena, se habilita su cámara y se deshabilita la anterior. Finalmente, se descarga la escena previa y continúa la rotación con la cámara nueva.
* `SceneTransitionTarget` permite definir el objetivo de rotación y la cámara asociada a cada escena.
* También permite desactivar temporalmente los comportamientos configurados, como los controles de entrada, durante una transición.
* Se incorporó una sincronización del ángulo interno de rotación con la orientación real del objetivo de cámara al iniciar una transición de escena y antes de ejecutar una salida del juego que incluya rotación.
* Esta corrección evita inconsistencias en la orientación al realizar recorridos entre escenas, incluyendo el regreso desde Leaderboards al menú principal.
* El sistema utiliza un estado de transición para impedir que se ejecuten nuevas acciones mientras una transición está en curso.

**## Sistema de Settings**

* Se amplió el menú de configuración para permitir modificar individualmente la sensibilidad y los distintos grupos de audio.
* La sensibilidad se controla mediante un Slider entero de 0 a 10, con valor predeterminado de 5.
* Los grupos de audio también utilizan Sliders enteros de 0 a 10:
  * Master.
  * Player.
  * Shotgun.
  * Zombies.
  * Waves.
  * UI.
  * Ambient.
* Los valores se almacenan mediante `PlayerPrefs`, por lo que se conservan entre ejecuciones.
* Los valores de volumen se aplican al `AudioMixer` correspondiente.
* El valor 0 se convierte en -80 dB para silenciar el grupo. Los demás valores se convierten mediante una escala logarítmica.
* La sensibilidad se utiliza desde `PlayerLook`, que transforma el valor configurado en el rango interno de sensibilidad.
* Se incorporó la opción de restaurar los valores predeterminados:
  * Sensibilidad: 5.
  * Volúmenes: 10.
* La restauración actualiza los valores almacenados y los controles del menú.

**## Sistema de Credits**

* Se mantiene la escena Credits con la información del proyecto y sus participantes.
* Se incluyen los apartados correspondientes a dirección, programación, efectos de sonido, controlador físico Arduino, Feria de Ciencias 2026 y concepto del juego.
* Se incorporó la navegación de regreso al menú principal mediante el cartel `Return`.

**## Sistema de navegación de Leaderboards**

* Se mantiene la visualización de las clasificaciones separadas por cantidad de direcciones: 4, 6 u 8.
* Se permite cambiar entre categorías y consultar los resultados correspondientes.
* Se incorporó la búsqueda de jugadores por nombre.
* Se muestra la posición de cada resultado y la cantidad total de registros, junto con la cantidad de resultados filtrados.
* La interfaz permite desplazarse por la lista de resultados mediante scroll.
* Se incorporó la navegación de regreso al menú principal mediante el cartel `Return`.

**## Scripts desarrollados**

**### Forest**
* `ForestEnvironmentPersistence.cs`: conserva la configuración visual y de iluminación del entorno entre escenas mediante un objeto persistente. Guarda y restaura los parámetros del Skybox, iluminación ambiental, niebla, reflexiones y luz direccional.
* `ForestGenerator.cs`: genera y distribuye árboles a partir de prefabs configurados, utilizando radios, escalas, separación mínima, rotaciones aleatorias y una semilla para controlar la generación.

**### Game**
* `AmbientAudio.cs`: inicia la reproducción del sonido ambiental mediante un `AudioSource`.
* `CursorManager.cs`: administra el estado y la visibilidad del cursor durante el juego.
* `Enemy.cs`: controla los estados, la vida, el movimiento, el ataque, el daño recibido y la muerte de los enemigos. También inicializa sus modelos, animaciones y audio.
* `EnemyAnimation.cs`: controla las animaciones de ataque y muerte de los enemigos, incluyendo la inclinación, aplicación de daño y caída.
* `EnemyAudio.cs`: administra los sonidos de pasos, gemidos, ataques, muerte, aparición y aturdimiento de los enemigos.
* `EnemyData.cs`: almacena las características de cada tipo de enemigo, incluyendo vida, puntos, prefab, parámetros de movimiento y ataque, diferencias de dificultad y clips de audio.
* `EnemySpawnSystem.cs`: calcula las probabilidades de aparición de los distintos tipos de enemigos según la oleada y la dificultad.
* `EnemySystem.cs`: administra la aparición, inicialización, búsqueda, registro y eliminación de enemigos.
* `GameManager.cs`: administra el estado general de la partida.
* `PlayerAudio.cs`: controla los sonidos de daño y muerte del jugador.
* `PlayerDamageAnimation.cs`: controla la animación visual asociada al daño recibido por el jugador.
* `PlayerHealth.cs`: administra la vida del jugador y el daño recibido.
* `PlayerLook.cs`: controla la orientación de la cámara y la sensibilidad de movimiento del jugador.
* `ScoreManager.cs`: administra la puntuación, los puntos obtenidos por enemigos y oleadas y los registros de eliminaciones.
* `SectorSystem.cs`: administra los sectores del escenario, detecta la dirección apuntada y controla su representación visual.
* `Shotgun.cs`: administra el disparo, la munición, la recarga, el accionamiento manual de la recámara y los estados de funcionamiento de la escopeta.
* `ShotgunAnimation.cs`: controla las animaciones de disparo, retroceso, recarga y feedback visual de errores de la escopeta.
* `ShotgunAudio.cs`: administra los sonidos de disparo, recarga, accionamiento de la recámara, caída de cartuchos y errores.
* `UIManager.cs`: actualiza la interfaz de partida, munición, vida, oleadas, puntuación, notificaciones y Game Over. También prepara los datos para acceder a Leaderboards.
* `WaveAudio.cs`: controla los sonidos de inicio y finalización de las oleadas.
* `WaveSystem.cs`: administra la progresión de oleadas, cantidad de enemigos, tiempos de aparición y pausas entre oleadas.

**### Menús y configuración**
* `CreditsMenuManager.cs`: administra los elementos y la información de la escena Credits.
* `GameConfigurationMenu.cs`: administra las opciones del menú de configuración de partida y reinicia sus parámetros al abrirlo.
* `GameSettings.cs`: almacena y administra los parámetros de configuración de la partida.
* `LeaderboardManager.cs`: administra el almacenamiento, ordenamiento y consulta de los resultados de Leaderboards.
* `LeaderboardRow.cs`: administra la información y presentación de cada fila de resultados.
* `LeaderboardUIManager.cs`: controla la interfaz de Leaderboards, las categorías, la búsqueda y la visualización de resultados.
* `MenuOption.cs`: define las opciones de navegación, sus acciones, grupos, disponibilidad y comportamiento visual al seleccionar o confirmar.
* `MenuSelectionController.cs`: detecta y administra la selección y confirmación de carteles interactivos mediante Raycast.
* `MenuTransitionController.cs`: ejecuta la animación física de los carteles al confirmar una opción y coordina el momento de ejecución de su acción.
* `SceneTransitionManager.cs`: administra las transiciones entre escenas, la carga aditiva, la rotación de cámaras y la persistencia del sistema de transición.
* `SceneTransitionTarget.cs`: define los objetivos de rotación y las cámaras de cada escena, además de permitir controlar comportamientos durante las transiciones.
* `Settings.cs`: almacena y recupera mediante `PlayerPrefs` los valores de sensibilidad y volumen de los distintos grupos de audio.
* `SettingsMenuManager.cs`: administra los controles de sensibilidad y volumen, aplica los valores al `AudioMixer` y permite restaurar la configuración predeterminada.