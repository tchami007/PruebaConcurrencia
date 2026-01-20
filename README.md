# PruebaConcurrencia

Proyecto de consola clásico en .NET para pruebas de concurrencia.

## Funcionalidad principal

- Simulación de dos procesos concurrentes (A y B) que representan la ejecución de procedimientos almacenados con diferentes tiempos de respuesta.
- Opción de lanzar ambos procesos:
  - **Con umbral:** Se define un tiempo máximo de espera para priorizar la respuesta de uno de los procesos.
  - **Directo:** Se responde con el resultado del proceso que termine primero, sin umbral.
- Estadísticas de cuántas veces responde cada proceso.

## Ejecución

1. Abre una terminal en la carpeta del proyecto.
2. Ejecuta:

   ```
   dotnet run --project .
   ```

3. Sigue las instrucciones en pantalla para elegir el tipo de lanzamiento y la cantidad de pruebas.

## Personalización

Puedes modificar los parámetros de tiempo y lógica de concurrencia en `Program.cs` para experimentar con diferentes escenarios.

---

¿Dudas o sugerencias? Modifica el código y prueba otros patrones de concurrencia.