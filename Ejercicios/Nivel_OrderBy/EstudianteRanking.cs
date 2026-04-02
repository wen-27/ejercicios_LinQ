using ejerciciosApp.Data;
using ejerciciosApp.Utils;

namespace ejerciciosApp.Ejercicios.Nivel_OrderBy;

public static class EstudianteRanking   
{
    public static void Ejecutar()
    {
        Terminal.Titulo("Ej 6 | Ranking de estudiantes (OrderByDescending + ThenBy)");

        var estudiantes = Listas.Estudiantes();
        var ranking = estudiantes
            .OrderByDescending(e => e.Nota)
            .ThenBy(e => e.Nombre)
            .Select(e => $"{e.Nombre} - {e.Nota}");

        Terminal.Lista(ranking);
    }
}