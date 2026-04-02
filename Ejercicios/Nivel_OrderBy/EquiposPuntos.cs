using ejerciciosApp.Data;
using ejerciciosApp.Utils;

namespace ejerciciosApp.Ejercicios.Nivel_OrderBy;

public static class EquiposPuntos
{
    public static void Ejecutar()
    {
        Terminal.Titulo("Ej 5 | Equipos ordenados por puntos (OrderByDescending)");

        var equipos = Listas.Equipos();
        var tabla = equipos
            .OrderByDescending(e => e.Puntos)
            .Select(e => $"{e.Nombre} - {e.Puntos} pts");

        Terminal.Lista(tabla);
    }
}