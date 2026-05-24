using System;

namespace HelloWorld
{
  class Program
  {
    public static void CalcularPromedio(int[] calificacion){
      int suma =0;
      for(int i=0; i<calificacion.Length;i++){
        suma = suma + calificacion[i];
      }
      double promedio =(double)suma/calificacion.Length;
      Console.WriteLine("Promedio: " + promedio);

    }
    public static string ObtenerClasificacion(int calificacion){
      if(calificacion >= 70){
        return "Aprobado";
      }
      else{
        return "Reprobado";
      }
    }
    public static void MejorEstudiante(string[] nombres, string[] cursos, int[] calificaciones){
      int mejorCalificacion = calificaciones[0];
      string mejorNombre = nombres[0];
      string mejorCurso = cursos[0];
      for(int i = 1; i < calificaciones.Length; i++){
        if(calificaciones[i] > mejorCalificacion){
          mejorCalificacion = calificaciones[i];
          mejorNombre = nombres[i];
          mejorCurso = cursos[i];
        }
      }

    Console.WriteLine("Mejor estudiante:");
    Console.WriteLine("Nombre: " + mejorNombre);
    Console.WriteLine("Curso: " + mejorCurso);
    Console.WriteLine("Calificacion: " + mejorCalificacion);
    }
    public static void ClasificarAlumnos(string[] nom, string[] curso, int[] cal){
      int  aprobado =0;
      int reprobado =0;
      for( int i =0; i<nom.Length; i++){
          string calificacion = ObtenerClasificacion(cal[i]);
          if(calificacion == "Aprobado"){
            aprobado++;
          }else{
            reprobado++;
          }

          Console.WriteLine(nom[i] + " - " +
                  curso[i] + " - " +
                  cal[i] + " - " +
                  calificacion);
        }
        Console.WriteLine("Aprobado " + aprobado);
        Console.WriteLine("Reprobado " + reprobado);

    }
    static void Main(string[] args)
    {
      Console.WriteLine("Cantidad de Estudiantes: ");
      int cantidadEstudiantes = int.Parse(Console.ReadLine());
      while(cantidadEstudiantes <= 0){
        Console.WriteLine("La cantidad debe ser mayor a 0:");
        cantidadEstudiantes = int.Parse(Console.ReadLine());
      }
      string[] nombresEstudiantes = new string[cantidadEstudiantes];
      string[] nombreCurso = new string[cantidadEstudiantes];
      int[] calificaciones = new int [cantidadEstudiantes];

      for(int i=0; i<cantidadEstudiantes; i++){
        Console.WriteLine("Estudiante " + (i+1));
        Console.WriteLine("Nombre: ");
        string nombre = Console.ReadLine();
        Console.WriteLine("Curso: ");
        string curso = Console.ReadLine();
        Console.WriteLine("Calificacion: ");
        int calificacion = int.Parse(Console.ReadLine());
        while(calificacion < 0 || calificacion > 100){
          Console.WriteLine("Calificacion invalida. Ingrese nuevamente:");
          calificacion = int.Parse(Console.ReadLine());
        }

        nombresEstudiantes[i] = nombre;
        nombreCurso[i] = curso;
        calificaciones[i]= calificacion;
      }
      Console.WriteLine("---------------------------------");
      ClasificarAlumnos(nombresEstudiantes,nombreCurso,calificaciones);
      CalcularPromedio(calificaciones);
      MejorEstudiante(nombresEstudiantes, nombreCurso, calificaciones);

    }
  }
}
