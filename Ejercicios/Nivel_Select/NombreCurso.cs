using ejerciciosApp.Data;
using ejerciciosApp.Utils;

namespace ejerciciosApp.Ejercicios.Nivel_Select;

public static class NombreCurso
{
    public static void Ejecutar()
    {
        Terminal.Titulo("Ej 4 | Nombre y Curso (Select + interpolación)");

        var estudiantes = Listas.Estudiantes();
        var resumen = estudiantes.Select(e => $"{e.Nombre} - {e.Curso}");

        Terminal.Lista(resumen);
    }
}