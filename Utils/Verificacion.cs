using ejerciciosApp.Models;

namespace ejerciciosApp.Utils;

public static class Verificacion
{
    public static int DiferenciaGol(Equipo e)
        => e.GolesFavor - e.GolesContra;

    public static bool EstaAprobado(Estudiante e)
        => e.Nota >= 3.0;

    public static bool TieneDiferenciaPositiva(Equipo e)
        => e.GolesFavor > e.GolesContra;
}