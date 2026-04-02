using ejerciciosApp.Data;
using ejerciciosApp.Utils;

namespace ejerciciosApp.Ejercicios.Nivel_Count;

public static class ContarVideojuegos
{
    public static void Ejecutar()
    {
        Terminal.Titulo("Ej 7 | Contar videojuegos > 90 puntos (Count)");

        var videojuegos = Listas.Videojuegos();
        int cantidad = videojuegos.Count(v => v.Puntos > 90);

        Terminal.Resultado("Videojuegos con más de 90 puntos", cantidad);
    }
}