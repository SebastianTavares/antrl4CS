# Custom Language Compiler (ANTLR4 + C#)

![.NET Version](https://img.shields.io/badge/.NET-10.0.1-512BD4?style=flat&logo=dotnet)
![Language](https://img.shields.io/badge/Language-C%23-239120?style=flat&logo=csharp)
![Tool](https://img.shields.io/badge/Parser-ANTLR4-orange)
![Pattern](https://img.shields.io/badge/Pattern-Visitor-blue)

> Un compilador robusto para un lenguaje de programación orientado a objetos y fuertemente tipado, implementado desde cero utilizando **ANTLR4** y **.NET 10**.

## 📋 Descripción del Proyecto

Este proyecto es la implementación completa del Frontend de un compilador. Define un lenguaje de programación propio con sintaxis moderna y reglas semánticas estrictas.

El sistema toma código fuente, realiza un análisis léxico y sintáctico para generar un **CST (Concrete Syntax Tree)**, lo transforma en un **AST (Abstract Syntax Tree)** optimizado mediante el patrón **Visitor**, y finalmente ejecuta un **Análisis Semántico** riguroso para validar tipos, ámbitos (scopes) y flujo de control.

### ✨ Características del Lenguaje

El lenguaje diseñado soporta:
* **Tipado Fuerte:** Tipos primitivos abreviados: `i` (integer), `f` (float), `b` (boolean), `s` (string).
* **Programación Orientada a Objetos:** Definición de clases (`object`) y miembros.
* **Funciones y Entry Point:** Soporte para funciones con retorno (`gives`) y punto de entrada explícito (`entry func`).
* **Estructuras de Control:** * Condicionales: `check` ... `otherwise`
    * Ciclos: `loop` (tipo for) y `repeat` (tipo while).
* **Built-ins:** Funciones nativas como `len`, `convertToInt`, `readfile`, etc.

---

## 🏗️ Arquitectura del Compilador

El proyecto sigue una arquitectura de pipeline clásica de compiladores:

```mermaid
graph LR
    A[Código Fuente] --> B(Lexer)
    B --> C(Parser)
    C --> D[CST - Árbol Sintáctico]
    D --> E{AstBuilderVisitor}
    E --> F[AST - Árbol Abstracto]
    F --> G{Semantic Analyzer}
    G --> H[Validación Exitosa / Error]
