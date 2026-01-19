using System;

namespace ControlEscolar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("<<<<< BIENVENID@ A CONTROL ESCOLAR >>>>> ");
            
            // se ingresa cant. de alumnos
            Console.Write(" Cuantos alumnos se ingresaran?: "); 
            int cantidadAlumnos = int.Parse(Console.ReadLine());
            
            int cantidadMaterias; 
            
            // para que sean entre 3 y 8 materias
            do
            {
                Console.Write(" Cuantas materias a evaluar (Min.3/Max.8)?: "); 
                cantidadMaterias = int.Parse(Console.ReadLine());
                if (cantidadMaterias < 3 || cantidadMaterias > 8)
                {
                    Console.WriteLine("Error: Solo se permiten entre 3 y 8 materias."); 
                }
            } while (cantidadMaterias < 3 || cantidadMaterias > 8);
            
            // se piden nombres de las materias una vez
            string[] nombresMaterias = new string[cantidadMaterias];
            
            Console.WriteLine("\n<<<<< Ingrese los nombres de las materias >>>>>");
            for (int i = 0; i < cantidadMaterias; i++)
            {
                Console.Write($"Nombre de la materia {i + 1}: ");
                nombresMaterias[i] = Console.ReadLine();
            }

            // ingreso de alumno (c/u)
            for (int i = 1; i <= cantidadAlumnos; i++)
            {
                Console.Clear(); 
                Console.WriteLine($"\n<<<<< DATOS DEL ALUMN@ {i} >>>>>");
                
                Console.Write("Ingresa el nombre del alumn@: ");
                string nombreAlumno = Console.ReadLine();

                // para hacer las comparaciones de calificaciones
                float suma = 0;
                float masAlta = 0; 
                float masBaja = 10; 

                // para guardar las calif. del alumno
                float[] calificaciones = new float[cantidadMaterias];

                // ingres de calif. se comparan y se hace el promedio general
                for (int j = 0; j < cantidadMaterias; j++)
                {
                    Console.Write($"Calificacion de {nombresMaterias[j]}: ");
                    calificaciones[j] = float.Parse(Console.ReadLine());
                    
                    
                    suma = suma + calificaciones[j];

                    // comparacion calif. alta y baja
                    if (calificaciones[j] > masAlta)
                    {
                        masAlta = calificaciones[j];
                    }
                    
                    if (calificaciones[j] < masBaja)
                    {
                        masBaja = calificaciones[j];
                    }
                }

                // promedio final
                float promedio = suma / cantidadMaterias;

                
                Console.WriteLine($"\n>>>>>>>>>>>>>>>>>>>>>>>>");
                Console.WriteLine($" BOLETA DE: {nombreAlumno}"); 
                Console.WriteLine($"<<<<<<<<<<<<<<<<<<<<<<<<");

                // clasificacion de calificaciones
                for (int j = 0; j < cantidadMaterias; j++)
                {
                    float nota = calificaciones[j];
                    string letrero = "";

                    if (nota < 6)
                    {
                        letrero = "BAJA";
                    }
                    else if (nota >= 6 && nota <= 8)
                    {
                        letrero = "INTERMEDIA";
                    }
                    else 
                    {
                        letrero = "ALTA";
                    }

                    Console.WriteLine($"- {nombresMaterias[j]}: {nota} [{letrero}]");
                }
                // se imprimen los datos
                Console.WriteLine(">>>>>>>>>>>>>>>>>>>>>>>>>>>>");
                Console.WriteLine($"PROMEDIO FINAL: {promedio}");
                Console.WriteLine($"Calificacion mas alta: {masAlta}");
                Console.WriteLine($"Calificacion mas baja: {masBaja}");
                Console.WriteLine("<<<<<<<<<<<<<<<<<<<<<<<<<<<<");
                
                Console.WriteLine("\nPresiona una teccla para capturar al siguiente alumno");
                Console.ReadLine(); 
            }

            Console.WriteLine("Se han ingresado todos los alumnos, fin del programa");
            Console.ReadLine();
        }
    }
}