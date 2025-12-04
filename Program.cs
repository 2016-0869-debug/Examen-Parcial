using System;

class Program
{   //*Crear un programa que pida al usuario n cantidad de estudiantes y para cada estudiante,
    //el nombre, la cantidad de asignaturas, el nombre de la asignatura y cuatro calificaciones para cada asignatura.
    //Imprimir el nombre del estudiante, el nombre de cada asignatura, las 4 calificaciones y el promedio de las calificaciones.
    //Calcular un promedio general del estudiante.
    static void Main(string[] args)
    {
        int cantEstudiantes, cantAsignaturas;

        Console.Write("Ingrese la cantidad de estudiantes: ");
        cantEstudiantes = int.Parse(Console.ReadLine()!);

        //Aqui limito la cantidad de estudiante a 10
        if (cantEstudiantes <= 10)
        {

          for (int e = 1; e <= cantEstudiantes; e++)
        {
            Console.WriteLine($"\n=== Estudiante #{e} ===");

            Console.Write("Nombre del estudiante: ");
            string nombreEst = Console.ReadLine()!;

            Console.Write("Cantidad de asignaturas: ");
            cantAsignaturas = int.Parse(Console.ReadLine()!);

            double sumaPromedios = 0;

            for (int a = 1; a <= cantAsignaturas; a++)
            {
                Console.WriteLine($"\n--- Asignatura #{a} ---");

                Console.Write("Nombre de la asignatura: ");
                string nombreAsig = Console.ReadLine()!;

                double[] notas = new double[4];

                for (int n = 0; n < 4; n++)
                {
                    Console.Write($"Nota #{n + 1}: ");
                    notas[n] = double.Parse(Console.ReadLine()!);
                }

                double promAsig = (notas[0] + notas[1] + notas[2] + notas[3]) / 4;

                Console.WriteLine("\nResultados:");
                Console.WriteLine($"Estudiante: {nombreEst}");
                Console.WriteLine($"Asignatura: {nombreAsig}");
                Console.WriteLine($"Notas: {notas[0]}, {notas[1]}, {notas[2]}, {notas[3]}");
                Console.WriteLine($"Promedio de la asignatura: {promAsig:F2}");

                sumaPromedios += promAsig;
            }

            double promGeneral = sumaPromedios / cantAsignaturas;

            Console.WriteLine("\n=======================================");
            Console.WriteLine($"PROMEDIO GENERAL DEL ESTUDIANTE {nombreEst}: {promGeneral:F2}");

            Console.WriteLine("=======================================\n");
            }
        }
        else if (cantEstudiantes >= 11) 
        {
            Console.WriteLine("Ha superado la cantidad limite de estudiante(10)");


        }

        Console.WriteLine("Fin del programa.");
    }
}
