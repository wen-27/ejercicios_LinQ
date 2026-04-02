using ejerciciosApp.Data;
using ejerciciosApp.Utils;

namespace ejerciciosApp.Ejercicios.Nivel_Where;

public static class AprobadosWhere
{
    public static void Ejecutar()
    {
        Terminal.Titulo("Ej 2 | Filtrar estudiantes aprobados (Where)");

        var estudiantes = Listas.Estudiantes();
        var aprobados = estudiantes.Where(Verificacion.EstaAprobado);

        Terminal.Lista(aprobados.Select(e => $"{e.Nombre} - {e.Nota}"));
    }
}