using ejerciciosApp.Data;
using ejerciciosApp.Utils;

namespace ejerciciosApp.Ejercicios.Nivel_Count;

public static class VerificarExistencia
{
    public static void Ejecutar()
    {
        Terminal.Titulo("Ej 8 | ¿Existe equipo con menos de 10 puntos? (Any)");

        var equipos = Listas.Equipos();
        bool existe = equipos.Any(e => e.Puntos < 10);

        Terminal.Resultado("¿Existe equipo con menos de 10 pts?", existe);
    }
}