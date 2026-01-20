using System.Diagnostics;

class Program
{
	static object _lock = new object();
	
    static async Task Main(string[] args)
    {
        Console.WriteLine("Ejemplo de método async con delay aleatorio en .NET\n");

        int lanzamientos = 10;
        Console.Write("¿Cuántos lanzamientos deseas realizar? (default 10): ");
        var input = Console.ReadLine();
        if (int.TryParse(input, out int n) && n > 0)
            lanzamientos = n;

        Console.WriteLine("\nElige el tipo de lanzamiento:");
        Console.WriteLine("1. Con umbral");
        Console.WriteLine("2. Directo (sin umbral)");
        Console.Write("Opción (1/2, default 1): ");
        var modoInput = Console.ReadLine();
        bool conUmbral = modoInput != "2";

        int umbralMs = 10;
        if (conUmbral)
        {
            Console.Write($"Ingresa el umbral en ms (default {umbralMs}): ");
            var umbralInput = Console.ReadLine();
            if (int.TryParse(umbralInput, out int u) && u > 0)
                umbralMs = u;
        }

        int cuentaA = 0, cuentaB = 0, sin_cta = 0;

        for (int i = 0; i < lanzamientos; i++)
        {
            string resultado;
            if (conUmbral)
            {
                resultado = await LanzamientoConUmbral(umbralMs);
                if (resultado == "B") cuentaB++;
                else if (resultado == "A") cuentaA++;
                else sin_cta++;
                Console.WriteLine($"Lanzamiento {i + 1}: Responde {resultado}");
            }
            else
            {
                resultado = await LanzamientoDirecto();
                Console.WriteLine($"Lanzamiento {i + 1}: {resultado}");
                if (resultado.StartsWith("A")) cuentaA++;
                else if (resultado.StartsWith("B")) cuentaB++;
            }
        }

        Console.WriteLine("\n--- Estadísticas ---");
        Console.WriteLine($"Total lanzamientos: {lanzamientos}");
        Console.WriteLine($"Responde A: {cuentaA}");
        Console.WriteLine($"Responde B: {cuentaB}");
        if (conUmbral)
            Console.WriteLine($"Sin respuesta: {sin_cta}");
    }

    static async Task<string> LanzamientoConUmbral(int umbralMs)
	{
		var tareaA = MetodoAsyncConDelay(3, 2); // A: Handler
		var tareaB = MetodoAsyncConDelay(13, 6); // B: Core
		var umbralTask = Task.Delay(umbralMs);
		var todas = Task.WhenAll(tareaA, tareaB);
		var terminado = await Task.WhenAny(todas, umbralTask);

		if (umbralTask.IsCompleted)
		{
			if (tareaB.IsCompleted)
				return "B";
			else if (tareaA.IsCompleted)
				return "A";
			else
			{
				// Ninguna tarea terminó, esperar hasta que alguna termine
				var siguiente = await Task.WhenAny(tareaA, tareaB);
				if (siguiente == tareaB)
					return "B";
				else
					return "A";
			}
		}
		else
		{
			// Ambas tareas terminaron antes del umbral, priorizamos B si terminó
			if (tareaB.IsCompleted)
				return "B";
			else if (tareaA.IsCompleted)
				return "A";
			else
				return "Ninguna";
		}
    }
    static async Task<string> LanzamientoDirecto()
	{
		var tareaA = MetodoAsyncConDelay(3, 2); // A: Handler
		var tareaB = MetodoAsyncConDelay(13, 3); // B: Core
		var terminado = await Task.WhenAny(tareaA, tareaB);

        if (terminado == tareaB)
            return "B: " + await tareaB;
        else
            return "A: " + await tareaA;

	}


	/// <summary>
	/// Método asíncrono que espera un tiempo aleatorio basado en un parámetro en milisegundos y un gap, luego devuelve un resultado.
	/// </summary>
	/// <param name="milisegundos">Tiempo base en milisegundos.</param>
	/// <param name="gap">Diferencia máxima aleatoria a sumar al tiempo base.</param>
	/// <returns>Un string con el tiempo total esperado.</returns>
	static async Task<string> MetodoAsyncConDelay(int milisegundos, int gap)
	{
		var random = new Random();
		int extra = random.Next(0, gap + 1); // gap incluido
		int total = milisegundos + extra;
		Console.WriteLine($"Esperando {total} ms (base: {milisegundos}, gap: {extra})...");
		var sw = Stopwatch.StartNew();
		await Task.Delay(total);
		sw.Stop();
		return $"Esperado: {total} ms, Real: {sw.ElapsedMilliseconds} ms";
	}


}
