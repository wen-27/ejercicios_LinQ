using ejerciciosApp.Data;
using ejerciciosApp.Utils;

namespace ejerciciosApp.Ejercicios.Nivel_GroupBy;

public static class EstudianteCurso
{
    public static void Ejecutar()
    {
        Terminal.Titulo("Ej 10 | Agrupar estudiantes por curso (GroupBy)");

        var estudiantes = Listas.Estudiantes();
        var grupos = estudiantes.GroupBy(e => e.Curso);

        foreach (var grupo in grupos)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n  Curso: {grupo.Key}");
            Console.ResetColor();

            foreach (var estudiante in grupo)
                Console.WriteLine($"    - {estudiante.Nombre}");
        }
    }
}