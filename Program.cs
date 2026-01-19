using System;

namespace ControlEscolar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("<<<<< BIENVENID@ A CONTROL ESCOLAR >>>>> ");

            // se ingresea cant. de alumnos
            Console.Write(" Cuantos alumnos se ingresaran?: ");
            int cantidadAlumnos = int.Parse(Console.ReadLine());

            int cantidadMaterias;

            // para que sean entre 3 y 8 maeterias
            do
            {
                Console.Write(" Cuantas materias a evaluar (Min.3/Max.8)?: ");
                cantidadMaterias = int.Parse(Console.ReadLine());
                if (cantidadMaterias < 3 || cantidadMaterias > 8)
                {
                    Console.WriteLine("Error solo se permiten entre 3 y 8 materias");
                }
            } while (cantidadMaterias < 3 || cantidadMaterias > 8);

            // se piden nombres de las materias una vez
            string[] nombresMaterias = new string[cantidadMaterias];

           
            string[] reportePorMateria = new string[cantidadMaterias];

            Console.WriteLine("\n<<<<< Ingrese los nombres de las materias >>>>>");
            for (int i = 0; i < cantidadMaterias; i++)
            {
                Console.Write($"Nombre de la materia {i + 1}: ");
                nombresMaterias[i] = Console.ReadLine();

                
                reportePorMateria[i] = "";
            }

            // ingreso de alumno (c/u)
            for (int i = 1; i <= cantidadAlumnos; i++)
            {
                Console.Clear();
                Console.WriteLine($"\n<<<<< DATOS DEL ALUMN@ {i} >>>>>");

                Console.Write("Ingresa el nombre del alumn@: ");
                string nombreAlumno = Console.ReadLine();

                // alumno actual
                float suma = 0;
                float masAlta = 0;
                float masBaja = 10;

                float[] calificaciones = new float[cantidadMaterias];

                
                for (int j = 0; j < cantidadMaterias; j++)
                {
                    Console.Write($"Calificacion de {nombresMaterias[j]}: ");
                    calificaciones[j] = float.Parse(Console.ReadLine());

                    suma = suma + calificaciones[j];

                    
                    if (calificaciones[j] > masAlta) masAlta = calificaciones[j];
                    if (calificaciones[j] < masBaja) masBaja = calificaciones[j];

                    // clasificacion
                    string rango = "";
                    if (calificaciones[j] < 6) rango = "Baja";
                    else if (calificaciones[j] >= 6 && calificaciones[j] <= 8) rango = "Intermedia";
                    else rango = "Alta";

                 
                    reportePorMateria[j] += "   * " + nombreAlumno + ": " + calificaciones[j] + " [" + rango + "]\n";
                }

                float promedio = suma / cantidadMaterias;

                // datos indivdules
                Console.WriteLine($"\n>>>>>>>>>>>>>>>>>>>>>>>>");
                Console.WriteLine($" BOLETA DE: {nombreAlumno}");
                Console.WriteLine($"<<<<<<<<<<<<<<<<<<<<<<<<");

                for (int j = 0; j < cantidadMaterias; j++)
                {
                    
                    string rango = "";
                    if (calificaciones[j] < 6) rango = "Baja";
                    else if (calificaciones[j] <= 8) rango = "Intermedia";
                    else rango = "Alta";

                    Console.WriteLine($"- {nombresMaterias[j]}: {calificaciones[j]} [{rango}]");
                }

                Console.WriteLine(">>>>>>>>>>>>>>>>>>>>>>>>>>>>");
                Console.WriteLine($"PROMEDIO FINAL: {promedio}");
                Console.WriteLine($"Calificacion mas alta: {masAlta}");
                Console.WriteLine($"Calificacion mas baja: {masBaja}");
                Console.WriteLine("<<<<<<<<<<<<<<<<<<<<<<<<<<<<");

                Console.WriteLine("\nPresiona una tecla para capturar al siguiente alumno");
                Console.ReadLine();
            }

            // datos finales de materia
            Console.Clear();
            Console.WriteLine(">>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>");
            Console.WriteLine("   REPORTE DE CALIFICACIONES POR MATERIA       ");
            Console.WriteLine("<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<");

            
            for (int j = 0; j < cantidadMaterias; j++)
            {
                Console.WriteLine($"\nMATERIA: {nombresMaterias[j]}");
                Console.WriteLine(">>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>");
                
                Console.WriteLine(reportePorMateria[j]);
            }

            Console.WriteLine("\nSe han ingresado todos los alumnos");
            Console.ReadLine();
        }
    }
}