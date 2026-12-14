# EXAMENPARCIAL2PROGGRAFICA

# Simulacro de incendio FICCT — Segundo parcial

## Controles
- **WASD:** moverse
- **Ratón:** mirar
- **Shift:** correr
- **C / Ctrl izquierda:** agacharse (reduce daño por humo)
- **E:** interactuar, activar pulsador, cerrar/revisar puerta, rescatar personas y recoger extintor
- **Clic izquierdo:** usar extintor
- **R:** reiniciar después de un fracaso

## Objetivo
Al sonar la alarma, evacúa al patio verde, activa el pulsador, revisa/cierra la puerta de seguridad y rescata a las tres personas atrapadas. Lleva a cada persona rescatada hasta el punto verde del patio.

## Misiones
1. Activar el pulsador rojo/amarillo.
2. Revisar y cerrar la puerta de seguridad.
3. Rescatar a las tres personas atrapadas usando **E** y llevarlas al patio.

## Implementación por requerimiento
- `GeneradorEscenarioFICCT.cs`: edificio de 4 pisos, varias aulas, laboratorio, escaleras, patio y dos salidas.
- `PersonaEvacuando.cs`: 24 personas NavMesh con velocidades/rutas variadas y una persona desorientada.
- `PersonaAtrapada.cs`: rescate con E y seguimiento hasta el punto de encuentro.
- `MisionInteractiva.cs`: pulsador y revisión/cierre de puerta.
- `SimulacroManager.cs`: alarma, cronómetro, misiones, personas salvadas y pantalla final.
- `ExtintorJugador.cs` / `ExtintorRecogible.cs`: recogida, raycast y partículas del extintor.
- `FuegoPropagable.cs`: fuegos pequeños apagables y fuegos grandes no apagables.
- `HumoAmbiente.cs` / `SaludJugador.cs`: propagación visual del humo y más daño de pie que agachado.
- `BloqueoRuta.cs`: bloqueo con `NavMeshObstacle` y carving para recalcular rutas.
- `LucesAlarma.cs`, `SenalSalida.cs` y `SenalSalida.shader`: luces y señalización verde/cian/roja según estado.
- `AlarmaAudio.cs`: alarma procedimental sin necesidad de archivos externos.
- `ZonaSalida.cs`: finalización al entrar al punto de encuentro.

## Ejecutar
Abrir `Assets/Scenes/Escenario.unity` en Unity 6000.7.0f1 o compatible y presionar Play. El generador crea el edificio y sistemas al iniciar la escena.

## Validación antes de presentar
1. Abrir la carpeta del proyecto con Unity 6000.7.0f1.
2. Esperar a que Unity importe la carpeta `Library` y compile los scripts.
3. Abrir `Assets/Scenes/Escenario.unity` y presionar Play.
4. Verificar: alarma a los 6 segundos, humo creciente, luces y señales de emergencia, bloqueo a los 25 segundos, 24 personas evacuando y tres personas rescatables.
5. Alcanzar el patio verde después de activar el pulsador, cerrar la puerta y rescatar a las tres personas.

## Build Windows
Desde Unity usa **FICCT > Build Windows**, o abre **File > Build Profiles > Windows > Build**, selecciona **Windows**, añade `Assets/Scenes/Escenario.unity` y pulsa **Build** para usar `Build/Windows`.

Si Unity muestra errores de licencias o scripts en modo batch, ejecuta la build desde la interfaz gráfica.

## Validación rápida
1. Esperar a que aparezcan 24 personas y las tres personas atrapadas.
2. Comprobar la alarma a los 6 segundos y el humo creciente.
3. Comprobar el bloqueo de ruta a los 25 segundos.
4. Activar pulsador y puerta; rescatar a las tres personas y llevarlas al patio.

## Video de respaldo
Grabar 2–3 minutos mostrando: inicio normal, alarma, movimiento, agacharse, extintor, rescate de una persona, bloque de ruta, pulsador, puerta y llegada al patio. Guardar como `Video/SimulacroFICCT.mp4`.

## Entrega Git
```bash
git push origin main
```
