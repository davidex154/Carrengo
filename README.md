# 🚗 Carrengo — Sistema Integral de Gestión de Alquiler de Vehículos (Rent-a-Car)

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![WPF](https://img.shields.io/badge/WPF-Windows_Presentation_Foundation-blue?logo=windows&logoColor=white)](https://docs.microsoft.com/en-us/visualstudio/designers/getting-started-with-wpf)
[![Entity Framework Core](https://img.shields.io/badge/EF%20Core-9.0.9-blueviolet)](https://learn.microsoft.com/ef/core/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-2019%2B-CC292B?logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)
[![Security](https://img.shields.io/badge/Security-BCrypt-critical)](https://github.com/BcryptNet/bcrypt.net)
[![UI](https://img.shields.io/badge/UI-Material%20Design%20XAML-008080)](http://materialdesigninxaml.net/)

> **Carrengo** es una aplicación de escritorio empresarial desarrollada en C# y WPF (.NET 8) orientada a optimizar, digitalizar y centralizar el ciclo operativo de empresas de alquiler de vehículos automotores.

---

## 📌 Tabla de Contenidos

- [Acerca del Proyecto](#-acerca-del-proyecto)
- [Características Principales](#-características-principales)
- [Stack Tecnológico](#-stack-tecnológico)
- [Arquitectura de Software](#-arquitectura-de-software)
- [Módulos del Sistema](#-módulos-del-sistema)
- [Modelo de Base de Datos](#-modelo-de-base-de-datos)
- [Instalación y Configuración](#-instalación-y-configuración)
- [Credenciales de Acceso](#-credenciales-de-acceso)
- [Capturas de Pantalla](#-capturas-de-pantalla)
- [Licencia](#-licencia)

---

## 💡 Acerca del Proyecto

En la industria de renta de automóviles, la pérdida de trazabilidad en las condiciones del vehículo, la falta de control en los seguros contratados y los cobros inexactos representan riesgos operativos considerables. **Carrengo** fue concebido como una plataforma integral que abarca desde la admisión del cliente y asignación vehicular, hasta la auditoría física por inspección de entrega/devolución y la emisión de contratos e informes ejecutivos.

---

## ✨ Características Principales

* 🔒 **Autenticación Robusta & Criptografía**: Hash y validación de credenciales con **BCrypt** (factor de costo 12).
* 🛡️ **Seguridad Basada en Roles (RBAC Granular)**: Sistema de permisos por empleado para controlar visualización, edición, creación y eliminación en cada módulo.
* 📈 **Dashboard Interactivo y Analítica**: Gráficos dinámicos con **LiveCharts** para monitorear rentas activas, estadísticas por marca/modelo y vehículos con mayor demanda.
* 📋 **Flujo Operativo de Inspección**: Registro detallado del estado del auto antes de la salida y tras la recepción (combustible, daños, kilometraje y observaciones).
* 📄 **Generador de Reportes PDF**: Exportación automática de balances, rentas e inventario mediante **iTextSharp**, con visor integrado vía **Microsoft.Web.WebView2**.
* 🎨 **Interfaz Moderna & UX Pulida**: Basada en los lineamientos de **Material Design**, fuentes Montserrat/Quicksand y soporte para estados de navegación reactivos.

---

## 🛠️ Stack Tecnológico

| Capa / Componente | Tecnología | Propósito |
| :--- | :--- | :--- |
| **Lenguaje** | C# 12 (.NET 8.0 Windows) | Núcleo y lógica de negocio |
| **Presentación (GUI)** | WPF (XAML) | Interfaz de usuario rica y fluida |
| **Estilos & UI Kit** | Material Design in XAML | Componentes visuales modernos |
| **ORM / Acceso a Datos** | Entity Framework Core 9.0 | Mapeo objeto-relacional y consultas Linq |
| **Motor de Base de Datos** | Microsoft SQL Server | Almacenamiento transaccional de datos |
| **Criptografía** | BCrypt.Net-Next | Hashing seguro de contraseñas |
| **Gráficos & Métricas** | LiveCharts.Wpf | Renderizado de estadísticas en tiempo real |
| **Generación de Documentos** | iTextSharp | Construcción de reportes tabulares en PDF |
| **Visor de Documentos** | Microsoft.Web.WebView2 | Vista previa en tiempo real de los PDF generados |

---

## 🏗️ Arquitectura de Software

La aplicación aplica buenas prácticas de desacoplamiento y patrones de diseño consolidados:

* **Patrón Singleton (`ServicioNavegacion`)**: Gestiona la transición entre vistas (`UserControls`) dentro del contenedor principal, manteniendo una pila (Stack LIFO) que permite navegación hacia atrás fluida sin instanciaciones redundantes.
* **Separación de Responsabilidades**:
  * `/Models`: Entidades mapeadas mediante EF Core (`Vehiculo`, `Cliente`, `Renta`, `Empleado`, etc.).
  * `/Views`: Vistas especializadas organizadas por módulo de negocio.
  * `/Clases`: Utilidades transversales (Cifrado BCrypt, Servicios de Navegación, Helpers).
  * `/Converters`: Conversores de datos XAML (ej. `BoolToVisibilityConverter`).

---

## 📊 Módulos del Sistema

1. **Dashboard**: Panel ejecutivo con métricas de flota, índice de rentas y distribución de seguros.
2. **Gestión de Rentas**: Contratación de servicios vinculando cliente, vehículo disponible, seguro contratado y cálculo de tarifas por período.
3. **Flota Vehicular**: Catálogo detallado de vehículos, control de placas, disponibilidad, marca y modelo.
4. **Clientes & Documentación**: Registro de clientes con DUI, licencia de conducir, pasaporte y ficha médica preventiva.
5. **Inspecciones & Devoluciones**: Registro técnico del vehículo en entrega y recepción, evaluando daños y kilometraje.
6. **Seguros & Proveedores**: Control de convenios con compañías aseguradoras y pólizas asignadas.
7. **Empleados y Permisos**: Administración de personal y configuración de permisos de acceso.
8. **Reportes**: Generación y exportación a PDF con filtros avanzados por fechas para balances e inventario.

---

## 🗄️ Modelo de Base de Datos

El sistema utiliza un esquema relacional normalizado con integridad referencial y acciones en cascada:

```
[Proveedores] ──< [Seguros] ─────────┐
                                      ├──< [Rentas] ──< [Pagos]
[Clientes] ──────────────────────────┤       │
                                      │       └──< [Inspecciones] ──< [Devoluciones]
[Vehículos] ─────────────────────────┘
                                       
[Cargos] ──< [Empleados (con banderas RBAC)]
```

Los scripts de creación y datos iniciales se encuentran organizados en la carpeta [`/database`](./database):
* [`01_schema.sql`](./database/01_schema.sql): Estructura de tablas, relaciones y llaves foráneas.
* [`02_seed_data.sql`](./database/02_seed_data.sql): Roles iniciales, usuario administrador y datos de prueba.

---

## 🚀 Instalación y Configuración

### Prerrequisitos
* [Visual Studio 2022](https://visualstudio.microsoft.com/) (con la carga de trabajo *.NET Desktop Development*).
* [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).
* [Microsoft SQL Server](https://www.microsoft.com/sql-server) (o SQL Server Express / LocalDB) y [SSMS](https://learn.microsoft.com/sql/ssms/download-sql-server-management-studio-ssms).

### Paso 1: Clonar el Repositorio
```bash
git clone https://github.com/TU_USUARIO/Carrengo.git
cd Carrengo
```

### Paso 2: Configurar la Base de Datos
1. Abre SQL Server Management Studio (SSMS).
2. Ejecuta el script [`database/01_schema.sql`](./database/01_schema.sql) para crear la base de datos `Carrengo` y sus tablas.
3. Ejecuta el script [`database/02_seed_data.sql`](./database/02_seed_data.sql) para cargar el usuario administrador y datos base.

### Paso 3: Ajustar Cadena de Conexión
Verifica que la cadena de conexión en `Carrengo/Models/carrengoContext.cs` coincida con tu instancia local de SQL Server:
```csharp
optionsBuilder.UseSqlServer("Server=.;Database=Carrengo;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;");
```
*(Reemplaza `Server=.` por el nombre de tu servidor local si no utilizas la instancia por defecto).*

### Paso 4: Compilar y Ejecutar
1. Abre la solución `Carrengo/Carrengo.sln` en Visual Studio.
2. Restaura los paquetes NuGet (`Clic derecho en la solución -> Restaurar paquetes NuGet`).
3. Presiona `F5` o haz clic en **Iniciar** para ejecutar la aplicación.

---

## 🔐 Credenciales de Acceso

El script de inicialización incluye un usuario con privilegios de Administrador Maestro:

| Campo | Valor por Defecto |
| :--- | :--- |
| **Usuario** | `admin` |
| **Contraseña** | `1234` |
| **Rol** | Administrador MASTER (Acceso total) |

---

## 📸 Capturas de Pantalla

*(Agrega aquí capturas de pantalla de la aplicación para hacer el repositorio aún más visual)*

| Iniciar Sesión | Dashboard General |
| :---: | :---: |
| *(Captura de Login)* | *(Captura de Dashboard con Gráficas)* |

| Gestión de Rentas | Generación de Reportes PDF |
| :---: | :---: |
| *(Captura de Rentas)* | *(Captura de Reportes con WebView2)* |

---

## 🤝 Autor y Licencia

Desarrollado como proyecto de ciclo formativo en **Programación Orientada a Eventos / Objetos (POE)**.

Distribuido bajo la licencia [MIT](LICENSE).
