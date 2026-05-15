using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;


namespace PruebaTasksYThreads
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== PRUEBA DE CONCEPTO: Tasks y Threads en C# ===");
            Console.WriteLine();

            Console.WriteLine("--- 1. Ejemplo de Thread ---");

            Thread miThread = new Thread(() =>
            {
                Console.WriteLine("Hola desde el Thread! ID: " + Thread.CurrentThread.ManagedThreadId);
                Thread.Sleep(500); // simulamos que hace algo
                Console.WriteLine("El Thread termino de trabajar.");
            });

            miThread.Start();
            miThread.Join(); 

            Console.WriteLine();

            Console.WriteLine("--- 2. Ejemplo de Task ---");

            Task tarea1 = Task.Run(() =>
            {
                Console.WriteLine("Tarea 1 ejecutandose... ID hilo: " + Thread.CurrentThread.ManagedThreadId);
                Thread.Sleep(300);
                Console.WriteLine("Tarea 1 terminada!");
            });

            await tarea1;

            
            Task<int> tareaConResultado = Task.Run(() =>
            {
                int suma = 0;
                for (int i = 1; i <= 100; i++)
                {
                    suma += i;
                }
                return suma;
            });

            int resultado = await tareaConResultado;
            Console.WriteLine("La suma del 1 al 100 es: " + resultado);
            Console.WriteLine();

            Console.WriteLine("--- 3. Ejemplo async/await ---");

            Console.WriteLine("Antes de llamar metodo asincrono");
            string mensaje = await MetodoAsincrono("hola desde async!");
            Console.WriteLine("Respuesta: " + mensaje);
            Console.WriteLine();

            Console.WriteLine("--- 4. Paralelizacion con Task.WhenAll ---");

            Task[] tareas = new Task[5];

            for (int i = 0; i < 5; i++)
            {
                int numero = i;
                tareas[i] = Task.Run(() =>
                {
                    Console.WriteLine($"  Tarea {numero} iniciada en hilo {Thread.CurrentThread.ManagedThreadId}");
                    Thread.Sleep(200); 
                    Console.WriteLine($"  Tarea {numero} terminada");
                });
            }

            await Task.WhenAll(tareas); 
            Console.WriteLine("Todas las tareas paralelas terminaron!");
            Console.WriteLine();

            
            Console.WriteLine("--- Parallel.For ---");
            Parallel.For(0, 5, (i) =>
            {
                Console.WriteLine($"  Parallel.For iteracion {i} en hilo {Thread.CurrentThread.ManagedThreadId}");
            });
            Console.WriteLine();


            Console.WriteLine("--- 5. Colecciones Concurrentes ---");

            ConcurrentBag<int> listaConcurrente = new ConcurrentBag<int>();

            Task[] tareasAgregando = new Task[10];

            for (int i = 0; i < 10; i++)
            {
                int val = i * 10;
                tareasAgregando[i] = Task.Run(() =>
                {
                    listaConcurrente.Add(val); 
                    Console.WriteLine($"  Agregado: {val}");
                });
            }

            await Task.WhenAll(tareasAgregando);

            Console.WriteLine($"Total elementos en la coleccion: {listaConcurrente.Count}");

            ConcurrentDictionary<string, int> diccionario = new ConcurrentDictionary<string, int>();
            diccionario.TryAdd("uno", 1);
            diccionario.TryAdd("dos", 2);
            diccionario.TryAdd("tres", 3);

            Console.WriteLine("Contenido del ConcurrentDictionary:");
            foreach (var par in diccionario)
            {
                Console.WriteLine($"  {par.Key} = {par.Value}");
            }

            Console.WriteLine();
            Console.WriteLine("=== FIN DE LA PRUEBA DE CONCEPTO ===");
            Console.ReadKey();
        }

        static async Task<string> MetodoAsincrono(string texto)
        {
            Console.WriteLine("  Metodo asincrono iniciado...");
            await Task.Delay(400); 
            Console.WriteLine("  Metodo asincrono terminado!");
            return "Recibido: " + texto.ToUpper();
        }
    }
}