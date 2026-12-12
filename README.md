<p align="center">
  <img src="docs/portada-ficct.png" alt="Simulacro de incendio FICCT, segundo parcial de Programación Gráfica. El Ingeniero Kevin junto al pulsador de alarma.">
</p>

# Simulacro de incendio FICCT

**Segundo parcial de Programación Gráfica · Alejandro Caballero Pereira · FICCT–UAGRM**

Recorre en primera persona los cuatro pisos de la facultad. Activa la alarma, encuentra a Lucía, Mateo y Camila y guíalos hasta el patio cuando el incendio bloquee la salida principal.

**[Descargar para Windows](https://github.com/alecaballero17/simulacro-incendio-ficct/releases/latest/download/Simulacro-FICCT-Windows.zip)** · **[Descargar mi video de la defensa (1:38)](https://github.com/alecaballero17/simulacro-incendio-ficct/releases/download/v1.0.0/Demostracion-FICCT-Alejandro.mp4)** · **[Abrir en Unity](#abrir-en-unity)**

[Controles](#controles) · [Misiones](#misiones) · [Requisitos del parcial](#requisitos-del-parcial) · [Pruebas](#pruebas)

| Pisos | Estudiantes autónomos | Rescates | Punto de encuentro |
| :---: | :---: | :---: | :---: |
| 4 | 24 | 3 | Patio sur |

## Galería

| Ruta de emergencia | Resultado de la evacuación |
| :---: | :---: |
| ![Salida sur hacia el patio durante la alarma](docs/salida-sur.jpg) | ![Evacuación completada con 3 rescates y 27 personas en el patio](docs/resultados.jpg) |

## Jugar en Windows

Descarga y extrae el ZIP completo. En la carpeta `Windows`, abre **Simulacro FICCT.exe**. El ejecutable incluye los archivos que necesita y se abre sin instalar Unity.

### Controles

| Tecla | Acción |
| --- | --- |
| `WASD` o flechas | Caminar |
| Ratón | Mirar |
| `Mayús izquierda` | Correr |
| `C` (mantener) | Agacharse para reducir el daño del humo |
| `E` | Accionar el pulsador, recoger el extintor, abrir la puerta auxiliar o entregar un botiquín |
| Clic izquierdo (mantener) | Rociar con el extintor equipado |
| `R` | Reiniciar desde el resultado |
| `Esc` | Salir del ejecutable |

## Misiones

1. **Activa la alarma.** Busca el pulsador rojo del pasillo de la planta baja y pulsa **E**.
2. **Atiende a las tres personas heridas.** Encuentra a **Lucía** (piso 2, aula sur), **Mateo** (piso 3, laboratorio) y **Camila** (piso 4, aula sur). Entrégales un botiquín con **E** para que se incorporen y te sigan.
3. **Guíalas al patio.** Cuando se cierre la salida este, sigue la señalización de emergencia hacia el sur. Cada rescate se registra al llegar al punto de encuentro. Si el pasillo tiene un fuego pequeño, puedes apagarlo con el extintor señalizado cerca del pulsador.

> **Ingeniero Kevin.** El gato atigrado de la FICCT pasea por la planta baja, maúlla y evacúa por su cuenta al patio cuando suena la alarma. Su estado aparece durante la partida y en el resultado.

## Requisitos del parcial

| Requisito | Dónde verlo en el proyecto |
| --- | --- |
| Edificio, cuatro plantas, aulas, laboratorio, escaleras, patio, dos salidas y colisiones | [Escena FICCT](Assets/Scenes/FICCT.unity) · [Generador de la escena](Assets/Editor/GeneradorFicct.cs) |
| Primera persona y agachado | [Controlador de primera persona](Assets/Scripts/ControladorPrimeraPersona.cs) |
| NavMesh, actividad previa a la alarma y evacuación | [Comportamiento de los estudiantes](Assets/Scripts/FICCT/PersonaFicct.cs) · [Posiciones y recorridos](Assets/Editor/GeneradorFicct.Actores.cs) |
| Tres heridos, botiquines, seguimiento, rescates y pulsador de alarma | [Interacción con E](Assets/Scripts/Interaccion/InteractorJugador.cs) · [Primeros auxilios](Assets/Scripts/FICCT/AuxilioFicct.cs) · [Lógica del simulacro](Assets/Scripts/FICCT/SimulacroFicct.cs) |
| Extintor con raycast y partículas, focos grandes, crecimiento del fuego y daño por humo | [Lógica del simulacro](Assets/Scripts/FICCT/SimulacroFicct.cs) · [Fuego y humo](Assets/Scripts/FICCT/Fuego.cs) |
| Derrumbe y recálculo de ruta con NavMeshObstacle y Carve | [Bloqueo de ruta](Assets/Scripts/Simulacion/BloqueoRuta.cs) · [Escombros](Assets/Editor/GeneradorFicct.Actores.cs) |
| Shader Graph e iluminación de emergencia | [Shader Graph de señalización](Assets/Materiales/SG_Senal.shadergraph) · [Estados de los letreros](Assets/Scripts/Interaccion/SenalEstado.cs) · [Cambio de luces con la alarma](Assets/Scripts/FICCT/SimulacroFicct.cs) |
| Tiempo, personas salvadas, misiones, éxito o fracaso y reinicio | [Panel de resultados](Assets/Scripts/FICCT/ResultadosFicct.cs) · [Lógica del simulacro](Assets/Scripts/FICCT/SimulacroFicct.cs) |
| Mascota de la facultad | [Evacuación y maullidos de Kevin](Assets/Scripts/FICCT/IngenieroKevin.cs) |

## Abrir en Unity

Abre el repositorio desde Unity Hub con **Unity 6000.4.9f1**, carga [`FICCT.unity`](Assets/Scenes/FICCT.unity) y pulsa **Play**. La escena original del docente está en [`Escenario.unity`](Assets/Scenes/Escenario.unity).

Para generar el ejecutable, usa **FICCT → Compilar Windows x64**. El build queda en `Entregables/Windows/`. El menú también incluye **FICCT → Generar escena**.

## Pruebas

| Prueba del ejecutable | Verificación |
| --- | --- |
| `-ficct-test` | Partida completa con 3 rescates y 27 personas en el patio. Foco pequeño apagado, foco grande activo, daño de humo reducido al agacharse y desvío de la salida este. |
| `-ficct-test-seguridad` | 25 puntos de colisión. Antes de la alarma se encienden las luces normales y la luz de día. Al sonar, solo quedan encendidas las de emergencia. **R** restaura el estado inicial. |
| `-ficct-test-mateo` | El botiquín se puede entregar con **E** desde atrás de Mateo. Una pared bloquea la interacción. |
| `-ficct-test-fallo` | Llegar al patio sin rescatar a los tres muestra el resultado de evacuación incompleta. |

## Créditos

**Desarrollo del proyecto · Alejandro Caballero Pereira**

Proyecto académico construido sobre el [simulador de evacuación del docente](https://github.com/kenjikv/simulador-evacuacion-unity). Se reutilizaron el controlador, la interacción, la alarma, el Shader Graph y recursos del fuego de la base de clase.

El maullido de Kevin se adaptó de una [grabación de George Miquilena](https://commons.wikimedia.org/wiki/File:Maullido_de_gata_hembra_joven.ogg) publicada bajo [CC0](https://creativecommons.org/publicdomain/zero/1.0/).
