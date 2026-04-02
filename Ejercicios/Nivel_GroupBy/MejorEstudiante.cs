using ejerciciosApp.Data;
using ejerciciosApp.Utils;

namespace ejerciciosApp.Ejercicios.Nivel_GroupBy;

public static class MejorEstudiante
{
    public static void Ejecutar()
    {
        Terminal.Titulo("Ej 9 | Mejor estudiante (FirstOrDefault)");

        var estudiantes = Listas.Estudiantes();
        var mejor = estudiantes
            .OrderByDescending(e => e.Nota)
            .FirstOrDefault();

        if (mejor is not null)
            Terminal.Resultado("Mejor estudiante", $"{mejor.Nombre} - {mejor.Nota}");
    }
}