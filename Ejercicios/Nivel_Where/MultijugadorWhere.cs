using ejerciciosApp.Data;
using ejerciciosApp.Utils;

namespace ejerciciosApp.Ejercicios.Nivel_Where;

public static class MultijugadorWhere
{
    public static void Ejecutar()
    {
        Terminal.Titulo("Ej 1 | Filtrar videojuegos multijugador (Where)");

        var videojuegos = Listas.Videojuegos();
        var multijugador = videojuegos.Where(v => v.EsMultijugador);

        Terminal.Lista(multijugador.Select(v => v.Nombre));
    }
}