using ejerciciosApp.Data;
using ejerciciosApp.Utils;

namespace ejerciciosApp.Ejercicios.Taller15;

public static class Taller15Ejercicios
{
    public static void EjecutarTodo()
    {
        Ej01_VideoJuegosMultijugador();
        Ej02_EstudiantesAprobados();
        Ej03_EquiposBuenAtaque();
        Ej04_NombresVideojuegos();
        Ej05_NombreYCurso();
        Ej06_DiferenciaGol();
        Ej07_RankingVideojuegos();
        Ej08_RankingEstudiantes();
        Ej09_TablaPosiciones();
        Ej10_ContarVideojuegosTop();
        Ej11_VerificarReprobados();
        Ej12_MejorEquipo();
        Ej13_AgruparPorCurso();
        Ej14_AgruparPorGenero();
        Ej15_RetoFinal();
    }

    public static void Ej01_VideoJuegosMultijugador()
    {
        Terminal.Titulo("Taller Ej 1 | Videojuegos multijugador");
        var datos = Listas.Videojuegos();
        var resultado = datos.Where(v => v.EsMultijugador).Select(v => v.Nombre);
        Terminal.Lista(resultado);
    }

    public static void Ej02_EstudiantesAprobados()
    {
        Terminal.Titulo("Taller Ej 2 | Estudiantes aprobados");
        var datos = Listas.Estudiantes();
        var resultado = datos.Where(e => e.Nota >= 3.0).Select(e => $"{e.Nombre} - {e.Nota}");
        Terminal.Lista(resultado);
    }

    public static void Ej03_EquiposBuenAtaque()
    {
        Terminal.Titulo("Taller Ej 3 | Equipos con buen ataque");
        var datos = Listas.Equipos();
        var resultado = datos.Where(e => e.GolesFavor > 10).Select(e => $"{e.Nombre} - {e.GolesFavor} goles");
        Terminal.Lista(resultado);
    }

    public static void Ej04_NombresVideojuegos()
    {
        Terminal.Titulo("Taller Ej 4 | Solo nombres de videojuegos");
        var datos = Listas.Videojuegos();
        Terminal.Lista(datos.Select(v => v.Nombre));
    }

    public static void Ej05_NombreYCurso()
    {
        Terminal.Titulo("Taller Ej 5 | Nombre y Curso de estudiantes");
        var datos = Listas.Estudiantes();
        Terminal.Lista(datos.Select(e => $"{e.Nombre} - {e.Curso}"));
    }

    public static void Ej06_DiferenciaGol()
    {
        Terminal.Titulo("Taller Ej 6 | Diferencia de gol por equipo");
        var datos = Listas.Equipos();
        var resultado = datos.Select(e => $"{e.Nombre} - DG: {Verificacion.DiferenciaGol(e)}");
        Terminal.Lista(resultado);
    }

    public static void Ej07_RankingVideojuegos()
    {
        Terminal.Titulo("Taller Ej 7 | Ranking videojuegos");
        var datos = Listas.Videojuegos();
        var resultado = datos.OrderByDescending(v => v.Puntos).Select(v => $"{v.Nombre} - {v.Puntos} pts");
        Terminal.Lista(resultado);
    }

    public static void Ej08_RankingEstudiantes()
    {
        Terminal.Titulo("Taller Ej 8 | Ranking estudiantes por nota");
        var datos = Listas.Estudiantes();
        var resultado = datos.OrderByDescending(e => e.Nota).Select(e => $"{e.Nombre} - {e.Nota}");
        Terminal.Lista(resultado);
    }

    public static void Ej09_TablaPosiciones()
    {
        Terminal.Titulo("Taller Ej 9 | Tabla de posiciones");
        var datos = Listas.Equipos();
        var resultado = datos
            .OrderByDescending(e => e.Puntos)
            .ThenByDescending(e => e.GolesFavor)
            .Select(e => $"{e.Nombre} - {e.Puntos} pts ({e.GolesFavor} GF)");
        Terminal.Lista(resultado);
    }

    public static void Ej10_ContarVideojuegosTop()
    {
        Terminal.Titulo("Taller Ej 10 | Contar videojuegos top (Count)");
        var datos = Listas.Videojuegos();
        int cantidad = datos.Count(v => v.Puntos > 90);
        Terminal.Resultado("Videojuegos con más de 90 pts", cantidad);
    }

    public static void Ej11_VerificarReprobados()
    {
        Terminal.Titulo("Taller Ej 11 | ¿Hay reprobados? (Any)");
        var datos = Listas.Estudiantes();
        bool hayReprobados = datos.Any(e => e.Nota < 3.0);
        Terminal.Resultado("¿Existe al menos un reprobado?", hayReprobados);
    }

    public static void Ej12_MejorEquipo()
    {
        Terminal.Titulo("Taller Ej 12 | Mejor equipo");
        var datos = Listas.Equipos();
        var mejor = datos.OrderByDescending(e => e.Puntos).FirstOrDefault();

        if (mejor is not null)
            Terminal.Resultado("Equipo líder", $"{mejor.Nombre} con {mejor.Puntos} pts");
    }

    public static void Ej13_AgruparPorCurso()
    {
        Terminal.Titulo("Taller Ej 13 | Agrupar estudiantes por curso");
        var datos = Listas.Estudiantes();
        var grupos = datos.GroupBy(e => e.Curso);

        foreach (var grupo in grupos)
        {
            Console.WriteLine($"\nCurso: {grupo.Key}");
            Terminal.Lista(grupo.Select(e => e.Nombre));
        }
    }

    public static void Ej14_AgruparPorGenero()
    {
        Terminal.Titulo("Taller Ej 14 | Videojuegos por género");
        var datos = Listas.Videojuegos();
        var resumen = datos.GroupBy(v => v.Genero).Select(g => $"{g.Key}: {g.Count()} juego(s)");
        Terminal.Lista(resumen);
    }

    public static void Ej15_RetoFinal()
    {
        Terminal.Titulo("Taller Ej 15 | Reto final");
        var datos = Listas.Equipos();

        var resultado = datos
            .Where(Verificacion.TieneDiferenciaPositiva)
            .OrderByDescending(e => e.Puntos)
            .Select(e => new
            {
                e.Nombre,
                e.Puntos,
                DiferenciaGol = Verificacion.DiferenciaGol(e)
            });

        foreach (var item in resultado)
            Console.WriteLine($"  • {item.Nombre} | {item.Puntos} pts | DG: +{item.DiferenciaGol}");
    }
}