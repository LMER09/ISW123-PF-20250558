## 2026-12-06

- Hice: cree las tres capas del proyecto: Datos, Negocio y Presentacion con sus carpetas.

- Problema: ninguno.

- Como lo resolvi: no aplica.

- Commit: "Arquitectura en tres capas"



## 2026-12-07

- Hice: cree los modelos de la capa Datos: los enums TipoSala, TipoCliente y EstadoAsiento, el record Pelicula, la clase abstracta Sala con SalaNormal y SalaVip, y la clase Asiento, Funcion y Boleto. Boleto implementa IComparable para ordenarse por fecha de venta.

- Problema: dudaba que clases necesitaba y en que carpeta iba cada una.

- Como lo resolvi: hice una clase por cada tabla de la base de datos y puse las entidades en la carpeta Modelos.

- Commit: "Modelos de la capa Datos"



## 2026-12-07

- Hice: cree la base de datos Cine\_Centro\_Comercial en SQL Server con las tablas Pelicula, Sala, Asiento, Funcion y Boleto, con sus llaves y restricciones, y guarde el script en el repositorio. Despues cree la clase ConexionDB y probe la conexion.

- Problema: la conexion daba el error "Microsoft.Data.SqlClient is not supported on this platform".

- Como lo resolvi: el problema era la version del paquete. Instale la 7.0.1, y ahi funciono la conexion.

- Commit: "Script de la base de datos y prueba de conexion"



## 2026-12-08

- Hice: cree la interfaz IDescuento en utilidades y la implemente en Boleto, junto con IComparable.

- Problema: pensaba que IComparable la tenia que crear yo.

- Como lo resolvi: vi que IComparable ya viene en C# y solo hay que implementarla. La que si cree yo fue IDescuento.

- Commit: "Interfaz IDescuento"



## 2026-12-08

- Hice: cree el atributo ColumnaAtributo y lo puse en las propiedades de Boleto y la clase Cartelera con IEnumerable

- Problema: ninguno.

- Como lo resolvi: no aplica.

- Commit: "Atributo Columna y Cartelera"



## 2026-12-08

- Hice: cree las clases DAL de cada tabla de la base de datos (PeliculaDAL, SalaDAL, AsientoDAL, FuncionDAL y BoletoDAL). Tambien cambie la interfaz IDescuento: la saque de Boleto y la implemente en la capa Negocio, en la clase CalculadoraDePrecio.

- Problema: ninguno.

- Como lo resolvi: no aplica.

- Commit: "Clases DAL y CalculadoraDePrecio"



## 2026-12-08

- Hice: En negocio cree la clase BoletoServicio para vender los boletos. Revisa que se elija al menos un asiento, que el asiento sea de la sala de la funcion y que no se venda dos veces en la misma funcion. Para esto ultimo cree la excepcion AsientoOcupadoException. Tambien cree el evento FuncionAgotada, que avisa cuando se vende el ultimo asiento de una funcion.

- Problema: al principio el evento se disparaba por cada boleto vendido y no tenia sentido.

- Como lo resolvi: lo cambie para que solo avise cuando la funcion se agota.

- Commit: "BoletoServicio, evento FuncionAgotada y excepción AsientoOcupadoException"



## 2026-12-08

- Hice: Las clases BLL de peliculas, salas, funciones, asientos y boletos. La de salas crea los asientos al guardar la sala y la de funciones no deja que se choquen los horarios. Tambien termine BoletoServicio con las validaciones de la venta.

- Problema: la clase FuncionBLL se repetia en otro archivo y daba errores.

- Como lo resolvi: deje cada clase en su propio archivo.

- Commit: "Clases BLL y validaciones de BoletoServicio"



## 2026-12-08

- Hice: cree las dos clases que se suscriben al evento FuncionAgotada: HistorialAgotadas, que guarda un registro de cada funcion que se agota, y AvisoAgotadas, que guarda el ultimo aviso para mostrarlo en pantalla.

- Problema: ninguno.

- Como lo resolvi: no aplica.

- Commit: "Suscriptores HistorialAgotadas y AvisoAgotadas"



## 2026-12-09

- Hice: reorganice las carpetas del proyecto. Datos queda con Modelos y DAL, y Negocio con Servicios

- Problema: los DAL y la interfaz de descuento estaban en una carpeta de utilidades que no les correspondia, y ConexionDB estaba con los modelos

- Como lo resolvi: renombre la carpeta a DAL, movi ConexionDB ahi, pase Cartelera y ColumnaAtributo a Modelos, y arregle los namespaces y los using

- Commit: "Reorganice carpetas por capa"



## 2026-12-09

- Hice: cree la carpeta Utilidades en Negocio con la clase MetodosExtension (MonedaDO y NoImportanMayusculas) y la clase generica Resultado

- Problema: el enunciado dice que las extensiones van en Utilidades, pero no decia en que capa

- Como lo resolvi: las puse en Negocio porque son herramientas de la logica y Datos es solo para la base de datos

- Commit: "Metodos de extension y clase generica Resultado"



## 2026-12-09

- Hice: converti PrecioBase y PorcentajeDescuento a switch expression con patrones

- Problema: el enunciado pide switch expression con patrones y yo tenia switch normal

- Como lo resolvi: use los casos con => y el patron or para juntar menores y tercera edad

- Commit: "Switch expression con patrones en CalculadoraDePrecio"



## 2026-12-09

- Hice: cree la clase ReporteBoletos que lee con reflection las propiedades de Boleto marcadas con ColumnaAtributo, usando typeof(Boleto).GetProperties() y GetCustomAttribute para sacar su titulo

- Problema: no aplica

- Como lo resolvi: no aplica

- Commit: "Reflection sobre ColumnaAtributo en ReporteBoletos"



## 2026-12-09

- Hice: complete ReporteBoletos con GenerarTexto: titulos y filas con StringBuilder, precio y fecha con formato dominicano, y total por tipo de cliente con un Dictionary

- Problema: no aplica

- Como lo resolvi: no aplica

- Commit: "Reporte de boletos con StringBuilder y total por cliente"



## 2026-12-09

- Hice: agregue a ReporteBoletos un filtro con lambda y la exportacion del reporte a un archivo con async, progreso y cancelacion

- Problema: no aplica

- Como lo resolvi: no aplica

- Commit: "Filtro con lambda y exportacion async en ReporteBoletos"



## 2026-12-09

- Hice: la tabla Empleado con su enum de roles, la clase, el DAL y el BLL con inicio de sesion.

- Problema: no aplica

- Como lo resolvi: no aplica

- Commit: "Empleado: tabla, modelo, DAL y BLL"



## 2026-12-10

- Hice: el formulario de login, que valida el usuario y la clave con EmpleadoBLL y deja entrar con el rol del empleado.

- Problema: no aplica

- Como lo resolvi: no aplica

- Commit: "Pantalla de login"



## 2026-12-10

- Hice: la ventana principal con el menu lateral, el logo, el usuario y el rol, y los botones segun el rol.

- Problema: no aplica

- Como lo resolvi: no aplica

- Commit: "Ventana principal con menu lateral y roles"



## 2026-12-10

- Hice: agregue el boton Inicio al menu para volver al logo.

- Problema: no aplica

- Como lo resolvi: no aplica

- Commit: "Boton Inicio en el menu principal"



## 2026-12-10

- Hice: la pantalla de Peliculas con guardar, limpiar, eliminar y buscar, y el boton Volver al inicio.

- Problema: no aplica

- Como lo resolvi: no aplica

- Commit: "Pantalla de Peliculas"



## 2026-12-10

- Hice: la pantalla de Salas (guardar, actualizar, limpiar y eliminar) y el boton Actualizar en Peliculas.

- Problema: no aplica

- Como lo resolvi: no aplica

- Commit: "Pantalla de Salas y botón actualizar"

## 2026-12-10

- Hice: la pantalla de Funciones (guardar, actualizar, limpiar, eliminar y buscador por pelicula).

- Problema: la tabla mostraba los Id de la pelicula y la sala en vez de los nombres.

- Como lo resolvi: cree la clase FuncionLista en Utilidades y el metodo ObtenerLista en FuncionBLL, que busca los nombres.

- Commit: "Pantalla de Funciones con buscador"

## 2026-12-10

- Hice: la pantalla de Venta de boletos con asientos, total y aviso de funcion agotada.

- Problema: la parte de abajo se veia cortada.

- Como lo resolvi: baje la altura de los paneles.

- Commit: "Pantalla de Venta de boletos"

## 2026-12-10

- Hice: la pantalla de Boletos vendidos con filtro por cliente, anular boleto y exportar el reporte con barra de progreso y cancelar.

- Problema: no podia probar el boton Cancelar porque el reporte terminaba muy rapido.

- Como lo resolvi: subi la pausa entre lineas de 100 a 500 milisegundos.

- Commit: "Pantalla Boletos vendidos con reporte"

## 2026-12-10

- Hice la pantalla de Empleados, ordene los boletos con Sort usando CompareTo, puse los comentarios de los requisitos en el codigo y quite los avisos de nulos.

- Problema: salian 19 avisos de nulos en varias pantallas.

- Como lo resolvi: use Buscar y Reemplazar para cambiar .Value.ToString() por .Value + "" y puse ! y ? donde hacia falta en frmVenta.

- Commit: "Pantalla de Empleados y comentarios de requisitos"
-
## 2026-12-10

- Hice: renombre las carpetas de los proyectos a Cine_Centro_Comercial_Presentacion, Cine_Centro_Comercial_Datos y Cine_Centro_Comercial_Negocio, y agregue el README con las reglas, la estructura y donde esta cada requisito.

- Problema: despues de renombrar, Visual Studio tenia archivos abiertos con la ruta vieja y salia error.

- Como lo resolvi: corregi las rutas en el .slnx y en los .csproj, cerre las pestañas viejas y volvi a abrir los archivos.

- Commit: "Renombre de carpetas de los proyectos y README"

## 2026-12-10

- Hice: use la clase Cartelera (IEnumerable) en FuncionBLL.ObtenerDisponibles, que arma la cartelera con las funciones que no han empezado y la recorre con foreach.

- Problema: no aplica.

- Como lo resolvi: no aplica.

- Commit: "Cambio de Cartelera"