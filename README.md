# Cine Caribe

Proyecto final de ISW-123 Programacion Media.
Sistema para un cine de centro comercial hecho en C# con Windows Forms.

- Estudiante: Luzmairy Espiritusanto Rodriguez
- Matricula: 20250558
- GitHub: LMER09

## Que hace el sistema

- Entrar con usuario y clave (Cajero o Administrador).
- Registrar, editar, buscar y eliminar peliculas, salas, funciones y empleados.
- Vender boletos: se elige la funcion, los asientos y la cantidad de cada tipo de cliente.
- Ver los boletos vendidos, filtrarlos por tipo de cliente, anularlos y exportar un reporte.

## Reglas del negocio

| Regla | Valor |
|---|---|
| Precio sala normal | RD$300 |
| Precio sala 3D | RD$450 |
| Precio sala VIP | RD$700 |
| Descuento menores y tercera edad | 30% |
| Descuento de los martes | 20% |
| Si aplican dos descuentos | no se suman, se usa el mayor |
| Menores en peliculas 18+ | no pueden comprar |
| Asiento ya vendido | no se puede vender otra vez |
| Funcion sin asientos libres | se avisa que quedo agotada |

Roles:
- **Administrador:** puede usar todas las pantallas.
- **Cajero:** solo Venta de boletos y Boletos vendidos.

## Estructura del proyecto

Tres proyectos separados:

| Carpeta | Contenido |
|---|---|
| Cine_Centro_Comercial_Datos | Modelos y acceso a la base de datos (DAL) |
| Cine_Centro_Comercial_Negocio | Reglas del negocio (Servicios) y utilidades |
| Cine_Centro_Comercial_Presentacion | Pantallas de Windows Forms |

Las pantallas solo muestran datos. Las reglas y validaciones estan en la capa de negocio.

## Como ejecutarlo

1. Tener Visual Studio 2022 o superior con .NET 8 y SQL Server local.
2. Abrir `Cine_Centro_Comercial.sql` en SQL Server Management Studio y ejecutarlo. Crea la base de datos `Cine_Centro_Comercial`, las tablas y un administrador inicial.
3. Abrir `ISW123-PF-20250558.slnx` en Visual Studio.
4. Revisar la cadena de conexion en `Cine_Centro_Comercial_Datos/DAL/ConexionDB.cs` (por defecto `Server=.` con autenticacion de Windows).
5. Poner `Cine_Centro_Comercial_Presentacion` como proyecto de inicio y ejecutar.

Usuario inicial: `admin`  Clave: `admin123`

## Requisitos del enunciado y donde estan

Rutas dentro de las carpetas `Cine_Centro_Comercial_Datos` (Datos), `Cine_Centro_Comercial_Negocio` (Negocio) y `Cine_Centro_Comercial_Presentacion` (Presentacion).

| Requisito | Archivo | Donde |
|---|---|---|
| Validaciones con if / switch | Negocio/Servicios (PeliculaBLL, SalaBLL, FuncionBLL, EmpleadoBLL, BoletoServicio) | Registrar, Actualizar y VenderBoletos |
| Switch expression con patrones | Negocio/Servicios/CalculadoraDePrecio.cs | PrecioBase y PorcentajeDescuento |
| Ciclos sobre List y Dictionary | Negocio/Utilidades/ReporteBoletos.cs | recorrido de boletos y totales por tipo |
| Evento propio | Negocio/Servicios/BoletoServicio.cs | evento de funcion agotada |
| Dos suscriptores del evento | Negocio/Servicios/HistorialAgotadas.cs y AvisoAgotadas.cs | clases suscriptoras |
| Delegado y lambda para filtrar | ReporteBoletos.cs y Presentacion/frmBoletos.cs | Filtrar (Func) y lambda en CargarBoletos |
| async/await con progreso y cancelacion | ReporteBoletos.cs y frmBoletos.cs | ExportarAsync y btnExportar_Click |
| Excepcion propia y catch especifico | Negocio/Servicios/AsientoOcupadoException.cs y Presentacion/frmVenta.cs | btnVender_Click |
| enum | Datos/Modelos/TipoSala.cs y TipoCliente.cs | enums |
| record | Datos/Modelos/Pelicula.cs | record Pelicula |
| Clase generica | Negocio/Utilidades/Resultado.cs | Resultado<T> |
| Dos metodos de extension | Negocio/Utilidades/MetodosExtension.cs | MonedaDO y NoImportanMayusculas |
| Clase abstracta con dos hijas | Datos/Modelos/Sala.cs, SalaNormal.cs y SalaVIP.cs | jerarquia de salas |
| Interfaz propia | Datos/DAL/IDescuento.cs | IDescuento |
| IComparable | Datos/Modelos/Boleto.cs | CompareTo (ordena por fecha) |
| IEnumerable | Datos/Modelos/Cartelera.cs y Negocio/Servicios/FuncionBLL.cs | Cartelera se recorre con foreach en ObtenerDisponibles |
| Atributo propio y reflection | Datos/Modelos/ColumnaAtributo.cs y ReporteBoletos.cs | ObtenerColumnas |
| Reporte con StringBuilder y formato es-DO | ReporteBoletos.cs | GenerarTexto |
| Busqueda sin importar mayusculas | Presentacion/frmPeliculas.cs y Negocio/Servicios/FuncionBLL.cs | txtBuscar_TextChanged y ObtenerLista |

## Notas

- El reporte se exporta como archivo de texto (.txt).
- Las claves de los empleados se guardan como texto simple, solo para fines del proyecto.
- El sistema guarda los datos en una base de datos SQL Server local (script `Cine_Centro_Comercial.sql`).

## Bitacora

El avance del proyecto esta en [BITACORA.md](BITACORA.md).
