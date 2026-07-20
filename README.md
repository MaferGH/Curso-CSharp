<img width="1414" height="648" alt="Curso C#" src="https://github.com/user-attachments/assets/bd79f208-5dad-41c4-bccb-052909bae3ac" />

Repositorio con mis apuntes y ejercicios mientras aprendo **C#** desde cero. Cada tema está organizado en su propia carpeta con un proyecto de ejemplo (con comentarios explicando el concepto) y un proyecto `Ejercicio` para practicar por mi cuenta.

## Contenido

### 00 · Introducción

| Carpeta               | Tema                                                               |
|-----------------------|---------------------------------------------------------------------|
| `01-PrimerPrograma`   | Primer programa de consola: `Console.WriteLine` / `Console.Write` |

### 01 · Fundamentos

| Carpeta               | Tema                                                               |
|-----------------------|---------------------------------------------------------------------|
| `VariablesYTipos`     | Variables y tipos de datos                                        |
| `OperadoresYCalculos` | Operadores aritméticos y cálculos                                 |
| `EntradaDeDatos`      | Lectura de datos por consola (`Console.ReadLine`)                 |
| `Condicionales`       | Estructuras condicionales (`if`, `else`, `switch`)                 |
| `Ciclos`              | Bucles (`for`, `while`, `do-while`)                                |
| `Metodos`             | Métodos y funciones                                                |

### 02 · Datos Organizados

| Carpeta               | Tema                                                               |
|-----------------------|---------------------------------------------------------------------|
| `Arreglos`            | Arreglos (arrays)                                                  |
| `Listas`              | Listas (`List<T>`)                                                 |
| `Cadenas`             | Manejo de cadenas de texto (strings)                               |

### 03 · Programación Orientada a Objetos

| Carpeta               | Tema                                                               |
|-----------------------|---------------------------------------------------------------------|
| `ClasesYObjetos`      | Clases y objetos                                                   |
| `Constructores`       | Constructores                                                      |
| `Encapsulacion`       | Encapsulación (propiedades, modificadores de acceso)              |
| `Herencia`            | Herencia                                                            |
| `Polimorfismo`        | Polimorfismo                                                        |
| `Interfaces`          | Interfaces                                                          |

### 04 · Programas Robustos

| Carpeta               | Tema                                                               |
|-----------------------|---------------------------------------------------------------------|
| `Excepciones`         | Manejo de excepciones (`try`, `catch`, `finally`)                  |

## Estructura de carpetas

Cada tema sigue el mismo patrón:

```
NN-Tema/
├── NN-Tema/          # Proyecto de ejemplo, con teoría y comentarios
│   ├── Program.cs
│   └── NN-Tema.csproj
└── Ejercicio/         # Proyecto para practicar el tema
    ├── Program.cs
    └── Ejercicio.csproj
```

## Cómo ejecutar los proyectos

Requisitos: tener instalado el [.NET SDK](https://dotnet.microsoft.com/download).

1. Clona el repositorio:
   ```bash
   git clone https://github.com/MaferGH/Curso-C.git
   cd "Curso C#"
   ```
2. Entra a la carpeta del proyecto que quieras ejecutar, por ejemplo:
   ```bash
   cd "01-Fundamentos/Condicionales/04-Condicionales"
   ```
3. Ejecuta el proyecto:
   ```bash
   dotnet run
   ```

## Objetivo del repositorio

Este repositorio documenta mi progreso aprendiendo C#, tema por tema, y sirve como referencia rápida y material de práctica. Si te sirve para aprender o repasar, ¡adelante!

## Contacto

- ✉️ Email: [mafergariah@gmail.com](mailto:mafergariah@gmail.com)
- 🐙 GitHub: [@MaferGH](https://github.com/MaferGH)
- 📸 Instagram: [@b2b.dev](https://instagram.com/b2b.dev)

---

*Curso en progreso — este README se irá actualizando a medida que avance.*
