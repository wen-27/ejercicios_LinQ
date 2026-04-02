# Taller progresivo de LINQ en C# 🎯

Pequeño proyecto de consola en C# para practicar LINQ de forma progresiva (15 ejercicios), usando listas de videojuegos, estudiantes y equipos de fútbol.  

## Objetivo 📌

Aprender paso a paso los operadores básicos de LINQ en C# trabajando siempre sobre colecciones en memoria (`List<T>`):

- `Where` para **filtrar**
- `Select` para **proyectar/transformar**
- `OrderBy` / `OrderByDescending` / `ThenBy` para **ordenar**
- `Count` y `Any` para **consultas rápidas**
- `FirstOrDefault` para **obtener un elemento**
- `GroupBy` para **agrupar por clave**

Al final se resuelve un reto que combina varios operadores en una sola consulta.

## Requisitos ⚙️

- .NET SDK 6 o superior instalado.
- Conocimientos básicos de:
  - C# (clases, propiedades, colecciones genéricas)
  - Estructura de una app de consola (.NET)

## Estructura de datos 📚

El taller trabaja siempre con estas clases:

```csharp
public class Videojuego
{
    public string Nombre { get; set; }
    public string Genero { get; set; }
    public int Puntos { get; set; }
    public bool EsMultijugador { get; set; }
}

public class Estudiante
{
    public string Nombre { get; set; }
    public int Edad { get; set; }
    public double Nota { get; set; }
    public string Curso { get; set; }
}

public class Equipo
{
    public string Nombre { get; set; }
    public int Puntos { get; set; }
    public int GolesFavor { get; set; }
    public int GolesContra { get; set; }
}
```

Y estas listas de ejemplo:

```csharp
var videojuegos = new List<Videojuego>
{
    new Videojuego { Nombre = "Minecraft", Genero = "Sandbox", Puntos = 95, EsMultijugador = true },
    new Videojuego { Nombre = "FIFA", Genero = "Deportes", Puntos = 88, EsMultijugador = true },
    new Videojuego { Nombre = "Celeste", Genero = "Plataformas", Puntos = 92, EsMultijugador = false },
    new Videojuego { Nombre = "Mario Kart", Genero = "Carreras", Puntos = 90, EsMultijugador = true },
    new Videojuego { Nombre = "Hollow Knight", Genero = "Aventura", Puntos = 94, EsMultijugador = false }
};

var estudiantes = new List<Estudiante>
{
    new Estudiante { Nombre = "Ana", Edad = 12, Nota = 4.8, Curso = "6A" },
    new Estudiante { Nombre = "Luis", Edad = 13, Nota = 3.2, Curso = "6A" },
    new Estudiante { Nombre = "Marta", Edad = 12, Nota = 4.5, Curso = "6B" },
    new Estudiante { Nombre = "Carlos", Edad = 14, Nota = 2.9, Curso = "6B" },
    new Estudiante { Nombre = "Sofía", Edad = 13, Nota = 5.0, Curso = "6A" }
};

var equipos = new List<Equipo>
{
    new Equipo { Nombre = "Tigres FC", Puntos = 15, GolesFavor = 12, GolesContra = 6 },
    new Equipo { Nombre = "Leones FC", Puntos = 22, GolesFavor = 18, GolesContra = 10 },
    new Equipo { Nombre = "Águilas FC", Puntos = 19, GolesFavor = 10, GolesContra = 5 },
    new Equipo { Nombre = "Toros FC", Puntos = 8, GolesFavor = 6, GolesContra = 14 }
};
```

En el proyecto se centralizan en una clase estática `Listas` dentro de `Data/` para poder reutilizarlas en todos los ejercicios.

## Estructura del proyecto 🗂️

```txt
ejerciciosApp/
├── Program.cs                     // Punto de entrada, ejecuta todo el taller
├── Models/
│   ├── Videojuego.cs
│   ├── Estudiante.cs
│   └── Equipo.cs
├── Data/
│   └── Listas.cs                  // Devuelve las listas de prueba
├── Utils/
│   ├── Terminal.cs                // Métodos para imprimir en consola
│   └── Verificacion.cs            // Helpers para LINQ (aprobado, diferencia de gol, etc.)
└── Ejercicios/
    ├── Nivel_Where/
    ├── Nivel_Select/
    ├── Nivel_OrderBy/
    ├── Nivel_Count/
    ├── Nivel_GroupBy/
    └── Taller15/
        └── Taller15Ejercicios.cs  // Implementación de los 15 ejercicios
```

`Program.cs` llama a `Taller15Ejercicios.EjecutarTodo()` para ejecutar en orden todos los ejercicios del taller.

## Ejercicios del taller 🧪

### Bloque 1: Filtrar (`Where`)

1. **Videojuegos multijugador**  
   Mostrar solo los nombres de los videojuegos que sean multijugador.
2. **Estudiantes aprobados**  
   Mostrar estudiantes con nota mayor o igual a 3.0.
3. **Equipos con buen ataque**  
   Mostrar equipos con más de 10 goles a favor.

---

### Bloque 2: Transformar (`Select`)

4. **Solo nombres de videojuegos**  
   Devolver solo los nombres de todos los videojuegos.
5. **Nombre y curso**  
   Mostrar cada estudiante en formato `Nombre - Curso`.
6. **Diferencia de gol**  
   Mostrar para cada equipo `Nombre - DiferenciaDeGol` donde la diferencia es `GolesFavor - GolesContra`.

---

### Bloque 3: Ordenar (`OrderBy`, `ThenBy`)

7. **Ranking de videojuegos**  
   Ordenar videojuegos de mayor a menor por puntos.
8. **Ranking de estudiantes**  
   Ordenar estudiantes de mayor a menor por nota.
9. **Tabla de posiciones**  
   Ordenar equipos por puntos (desc). Si empatan, por goles a favor (desc).

---

### Bloque 4: Consultas rápidas (`Count`, `Any`, `FirstOrDefault`)

10. **Contar videojuegos top**  
    Contar cuántos videojuegos tienen más de 90 puntos (`Count`).
11. **Verificar reprobados**  
    Comprobar si existe al menos un estudiante con nota menor a 3.0 (`Any`).
12. **Mejor equipo**  
    Obtener el primer equipo de la tabla de posiciones usando ordenado descendente y `FirstOrDefault`.

---

### Bloque 5: Agrupar y combinar (`GroupBy`)

13. **Agrupar estudiantes por curso**  
    Agrupar estudiantes por `Curso` y mostrar los nombres de cada grupo.
14. **Agrupar videojuegos por género**  
    Agrupar videojuegos por `Genero` y mostrar cuántos hay en cada género.
15. **Reto final**  
    Tomar equipos con diferencia de gol positiva, ordenarlos por puntos y proyectar solo:
    - Nombre
    - Puntos
    - DiferenciaGol

## Cómo ejecutar ▶️

Desde la carpeta del proyecto:

```bash
dotnet run
```

Esto compila la app de consola y ejecuta en orden los 15 ejercicios del taller usando LINQ sobre las listas de ejemplo.