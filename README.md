<div align="center">

# 🏠 Gestor de Proyectos Inmobiliarios

**Sistema de escritorio para la gestión de proyectos inmobiliarios, clientes y reportes de una cooperativa**

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET_Framework_4.6.1-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows_Forms-0078D6?style=for-the-badge&logo=windows&logoColor=white)
![Visual Studio](https://img.shields.io/badge/Visual_Studio-5C2D91?style=for-the-badge&logo=visualstudio&logoColor=white)

</div>

---

## 📋 Descripción

**Gestor de Proyectos Inmobiliarios** es una aplicación de escritorio desarrollada en **C# con Windows Forms** que permite administrar proyectos inmobiliarios de una cooperativa: registrar propiedades, asociar clientes interesados, filtrar proyectos disponibles por distrito y características, y generar reportes de ventas.

El sistema aplica el patrón de diseño **MVC (Modelo - Vista - Controladora)** separando claramente la lógica de negocio de la interfaz de usuario, con manejo de colecciones en memoria usando `List<T>` y LINQ.

---

## ✨ Funcionalidades

| Módulo | Descripción |
|---|---|
| 🏗️ **Registro de Proyectos** | Alta de proyectos inmobiliarios con código, propietario, estado, habitaciones, estacionamientos, metraje, precio, distrito y más |
| 👤 **Registro de Clientes** | Asociación de clientes (con DNI, email, móvil) a uno o más proyectos registrados |
| 🔍 **Búsqueda con Filtros** | Listar proyectos **libres** filtrando por distrito, metraje y cantidad de habitaciones |
| 💰 **Proyectos Vendidos** | Reporte de proyectos firmados con la **suma total de precios** |
| 📝 **Actualizar Comentarios** | Edición de comentarios de proyectos existentes |

### 📊 Reportes disponibles

- 🔍 Listar proyectos **libres** por distrito (filtro obligatorio) + metraje y habitaciones (filtros opcionales)
- 💰 Listar proyectos **vendidos/firmados** con la suma acumulada de precios
- 📝 Visualizar y **actualizar comentarios** de proyectos

---

## 🏗️ Arquitectura del Proyecto

```
gestor-proyectos-inmobiliarios/
├── CCliente.cs                    → Modelo: Cliente (DNI, nombre, email, móvil)
├── CProyectoInmobiliario.cs       → Modelo: Proyecto Inmobiliario (contiene lista de clientes)
├── CControladora.cs               → Controladora: toda la lógica de negocio
├── Program.cs                     → Punto de entrada de la aplicación
│
└── Vistas (Windows Forms)
    ├── frmMain                    → Menú principal con navegación
    ├── frmProyectoInmobiliario    → Registro y visualización de proyectos
    ├── frmCliente                 → Registro de clientes asociados a proyectos
    ├── frmListarProyectosPorFiltros          → Búsqueda de proyectos libres
    ├── frmProyectosVendidosConSumaPrecios    → Reporte de ventas con totales
    └── frmActualizarComentarios              → Edición de comentarios
```

---

## 🚀 Cómo ejecutar el proyecto

### Pre-requisitos

- Windows 10 o superior
- [Visual Studio 2019+](https://visualstudio.microsoft.com/) con carga de trabajo **Desarrollo de escritorio .NET**
- .NET Framework 4.6.1 o superior

### Pasos

1. Clona el repositorio:
   ```bash
   git clone https://github.com/LuisUmina/gestor-proyectos-inmobiliarios.git
   ```

2. Abre el archivo de solución en Visual Studio:
   ```
   gestor-proyectos-inmobiliarios.sln
   ```

3. Compila y ejecuta con `F5` o el botón ▶️ **Iniciar**

> **Nota:** Los datos son en memoria — se reinician al cerrar la aplicación.

---

## 🎬 Desarrollo en YouTube

> Video donde se documenta el proceso de desarrollo completo del sistema en tiempo real con música de fondo.

<div align="center">

<a href="https://www.youtube.com/watch?v=dG-wfATK_zI">
  <img src="https://img.youtube.com/vi/dG-wfATK_zI/hqdefault.jpg" width="60%" alt="Code with me — Gestor de Proyectos Inmobiliarios"/>
</a>

<br/>

<a href="https://www.youtube.com/watch?v=dG-wfATK_zI">
  <strong>▶️ Code with me · Cooperativa Inmobiliaria</strong>
</a>

</div>

---

## 🧩 Conceptos aplicados

- ✅ Programación Orientada a Objetos (POO)
- ✅ Patrón MVC (Modelo - Vista - Controladora)
- ✅ Colecciones genéricas `List<T>` y multilistas
- ✅ LINQ (`.Find()`, `.FindAll()`, `.Exists()`)
- ✅ Windows Forms (ListView, MenuStrip, ComboBox)
- ✅ Validación de datos en formularios
- ✅ Relación de entidades (Proyecto → Clientes)

---

## 👤 Autor

**Luis Umina**

[![GitHub](https://img.shields.io/badge/GitHub-181717?style=flat&logo=github&logoColor=white)](https://github.com/LuisUmina)

---

<div align="center">
<sub>Desarrollado con ❤️ en C# · Windows Forms · Visual Studio</sub>
</div>
