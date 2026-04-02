using ejerciciosApp.Data;
using ejerciciosApp.Utils;

namespace ejerciciosApp.Ejercicios.Nivel_Select;

public static class Nombre
{
    public static void Ejecutar()
    {
        Terminal.Titulo("Ej 3 | Obtener solo nombres (Select)");

        var videojuegos = Listas.Videojuegos();
        var nombres = videojuegos.Select(v => v.Nombre);

        Terminal.Lista(nombres);
    }
}