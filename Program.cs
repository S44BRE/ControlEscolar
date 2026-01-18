using System;

namespace ControlEscolar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Variables generales
            int cantidadAlumnos;
            
            Console.WriteLine("--- SISTEMA DE CALIFICACIONES ---");
            Console.Write("¿Cuántos alumnos deseas capturar?: ");
            cantidadAlumnos = int.Parse(Console.ReadLine());

            // CICLO PRINCIPAL: Se repite por cada alumno
            for (int i = 1; i <= cantidadAlumnos; i++)
            {
                string nombreAlumno;
                float sumaCalificaciones = 0;
                float promedio = 0;
                
                // Usamos arreglos para guardar los nombres y notas de las 3 materias
                // Esto es más limpio que crear materia1, materia2, materia3
                string[] nombresMaterias = new string[3];
                float[] calificaciones = new float[3];

                Console.WriteLine("\n---------------------------------");
                Console.WriteLine("Datos del Alumno #" + i);
                Console.Write("Ingresa el nombre del alumno: ");
                nombreAlumno = Console.ReadLine();

                // CICLO SECUNDARIO: Pedir las 3 materias y calificaciones
                for (int j = 0; j < 3; j++)
                {
                    Console.Write($"Ingresa el nombre de la materia {j + 1}: ");
                    nombresMaterias[j] = Console.ReadLine();

                    Console.Write($"Ingresa la calificación de {nombresMaterias[j]}: ");
                    calificaciones[j] = float.Parse(Console.ReadLine());

                    // Vamos acumulando la suma para el promedio
                    sumaCalificaciones = sumaCalificaciones + calificaciones[j];
                }

                // CÁLCULO DEL PROMEDIO
                promedio = sumaCalificaciones / 3;

                // SALIDA DE DATOS
                Console.WriteLine("\n--- RESULTADOS PARA: " + nombreAlumno + " ---");
                Console.WriteLine("Materias cursadas:");
                // Mostramos las materias que guardamos
                for(int k = 0; k < 3; k++)
                {
                    Console.WriteLine("- " + nombresMaterias[k] + ": " + calificaciones[k]);
                }
                
                Console.WriteLine("Calificación Final (Promedio): " + promedio);

                // LÓGICA DE CLASIFICACIÓN (Rúbrica)
                // Baja: Menor a 6 (asumido por lógica)
                // Intermedia: 6 a 8 (dato explícito)
                // Alta (Mayor): Mayor a 8 (asumido por lógica)
                
                if (promedio < 6)
                {
                    Console.WriteLine("Clasificación: BAJA (Reprobado)");
                }
                else if (promedio >= 6 && promedio <= 8)
                {
                    Console.WriteLine("Clasificación: INTERMEDIA");
                }
                else
                {
                    Console.WriteLine("Clasificación: ALTA (Mayor)");
                }
            }

            // Pausa para que no se cierre la consola inmediatamente
            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}