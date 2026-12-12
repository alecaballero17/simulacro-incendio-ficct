# Simulacro de incendio FICCT

Parcial de Programación Gráfica. Simulacro de evacuación en primera persona sobre la base de clase de [kenjikv](https://github.com/kenjikv/simulador-evacuacion-unity). La arquitectura representa un edificio docente de cuatro plantas, con aulas, laboratorio, escaleras y patio sur. La distribución se diseñó para el simulacro a partir del enunciado.

## Jugar en Windows

Extrae toda la carpeta Windows y abre **Simulacro FICCT.exe**. Conserva la carpeta de datos y los demás archivos junto al ejecutable.

| Control | Acción |
| --- | --- |
| WASD o flechas | Caminar |
| Ratón | Mirar |
| Mayús izquierda | Correr |
| C (mantener) | Agacharse. Reduce el daño del humo |
| E | Usar el pulsador, recoger el extintor, abrir la puerta auxiliar o entregar un botiquín |
| Clic izquierdo (mantener) | Rociar con el extintor equipado |
| R | Reiniciar desde la pantalla de resultados |
| Esc | Salir del ejecutable |

## Misiones

1. Localiza el **pulsador rojo** en el pasillo de la planta baja y actívalo con E.
2. Guía a **Lucía** (piso 2, aula sur), **Mateo** (piso 3, laboratorio) y **Camila** (piso 4, aula sur). Acércate, mira a la persona herida y pulsa E para darle un botiquín. Verás la entrega y cómo se incorpora para seguirte a una distancia mayor. El aviso aparece en la parte inferior de la pantalla. El rescate se registra cuando esa persona alcanza el patio.
3. Evacúa por la **salida de emergencia al sur** después de que los escombros cierren la salida principal al este. En el punto de encuentro, espera a quienes te siguen. Para terminar con éxito debes llegar con los tres rescates antes de perder toda la salud o agotar el tiempo.
4. El extintor está señalizado cerca del pulsador. Puedes controlar con él el foco pequeño del pasillo. El incendio grande continúa activo y requiere cambiar de ruta.

## Ingeniero Kevin

El gato atigrado de la facultad pasea cerca del pulsador de la planta baja. Cuando suena la alarma, va por su cuenta al punto de encuentro con NavMesh. Su estado aparece arriba a la derecha y en los resultados. El maullido es suave y espacial. Se oye al inicio y cuando Kevin empieza a evacuar. Kevin no forma parte del conteo de personas ni de los tres rescates.

## Dónde está implementado cada requisito

| Requisito | Implementación |
| --- | --- |
| Cuatro plantas, aulas, laboratorio, patio, escaleras, colisiones y dos salidas | Escena `Assets/Scenes/FICCT.unity` generada por `Assets/Editor/GeneradorFicct.cs`. Las escaleras tienen peldaños visibles y una superficie continua de colisión. |
| Primera persona y agachado | `Assets/Scripts/ControladorPrimeraPersona.cs` conserva el CharacterController y amplía altura, cámara y controles. |
| 24 NPC autónomos y 3 personas que necesitan ayuda | `Assets/Scripts/FICCT/PersonaFicct.cs`, `Assets/Editor/GeneradorFicct.Actores.cs` y `Assets/FICCT/Navegacion.asset`. Lucía permanece desorientada hasta la interacción. |
| Mascota de la FICCT | `GeneradorFicct.Kevin.cs` modela el gato en 3D. `IngenieroKevin.cs` anima su marcha y coordina la evacuación al patio. |
| Alarma, primeros auxilios con E y registro de rescate | `InteractorJugador.cs`, `InteraccionFicct.cs` y `SimulacroFicct.cs`. La animación de entrega de botiquín e incorporación está en `AuxilioFicct.cs`. La llegada al patio se registra una vez por persona. |
| Extintor con rayo y partículas | `SimulacroFicct.cs` calcula el impacto, comprueba obstrucciones y controla la carga. `Fuego.cs` define los focos apagables. |
| Crecimiento, propagación y humo | `Assets/Scripts/FICCT/Fuego.cs` conserva el prefab de fuego de clase y añade crecimiento, exposición y extinción. `SimulacroFicct.cs` enciende nuevos focos con retrasos por zona. |
| Cierre y ruta alternativa | `Assets/Scripts/Simulacion/BloqueoRuta.cs` y el grupo **Cierre dinámico** de la escena. Los escombros tienen colisión física y NavMeshObstacle con Carve. |
| Luces y Shader Graph | `Assets/Materiales/SG_Senal.shadergraph`, `Assets/Scripts/Interaccion/SenalEstado.cs` y `SimulacroFicct.cs`. La emergencia corta las luces normales, activa las de emergencia y actualiza los letreros. |
| Resultados y reinicio | `SimulacroFicct.cs` y `ResultadosFicct.cs`. El panel muestra tiempo, salud, personas evacuadas, rescates, misiones, fuego controlado y desenlace. |

## Abrir y compilar con Unity

1. Abre la carpeta en Unity Hub con **Unity 6000.4.9f1**.
2. Abre `Assets/Scenes/FICCT.unity` y pulsa Play.
3. Usa **FICCT → Generar escena** para regenerarla o **FICCT → Compilar Windows x64** para obtener el ejecutable Mono en `Entregables/Windows/`. La escena original del docente sigue disponible en `Assets/Scenes/Escenario.unity`.

En modo batch, los métodos son `GeneradorFicct.Generar`, `GeneradorFicct.Compilar` y `GeneradorFicct.GenerarYCompilar`. El ejecutable admite `-ficct-test` para recorrer la partida con el controlador real y validar el resultado, `-ficct-test-fallo` para comprobar la llegada al patio sin rescates y `-ficct-test-seguridad` para recorrer 25 puntos de colisión y pulsar R desde el resultado final. `-ficct-test-mateo` verifica que se pueda entregar el botiquín desde atrás con E y que una pared bloquee el acceso. Los eventos se escriben en el log de Unity.

## Verificación en Windows

El ejecutable completó la prueba de éxito con 3 rescates, 27 personas en el patio y un foco apagado. Tras el cierre de la salida este, el recorrido de prueba pasó de 6.0 m a 21.2 m. También se verificó que el incendio grande sigue activo, que agacharse reduce el daño por humo y que llegar al patio sin hacer los rescates muestra el resultado de fracaso.

La prueba de seguridad empujó al jugador contra 25 puntos de paredes, escaleras y perímetro. También pulsó R desde el resultado y comprobó que la escena y los contadores volvieran a su estado inicial. La partida completa verificó los tres botiquines y los tres rescates.

## Créditos

El tutorial del docente aporta el controlador en primera persona, el sistema de interacción, el bloqueo de ruta, el Shader Graph, la alarma y la escena de clase. Se reutilizaron también el prefab, las partículas, los materiales y el audio del fuego de la copia local de clase. El mobiliario, la arquitectura y los personajes del parcial se generan en el proyecto.

El maullido de Kevin se adaptó a mono, con filtro de graves y fundidos, a partir de una grabación CC0 de George Miquilena. [Grabación original](https://commons.wikimedia.org/wiki/File:Maullido_de_gata_hembra_joven.ogg) · [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/)
