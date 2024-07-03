# Arando.Florencia.SegundoParcial

## Título: CRUD De Electrodomésticos
## Sobre Mí:
¡Hola! Como se muestra en mi repositorio mi nombre es Florencia Romina Arando. Soy de la localidad de CABA, nueva Pompeya.  Mis actividades son estudiar por la mañana y trabajar por la tarde  de lunes a sábados, en mis tiempos libres me gusta leer y hacer actividades al aire libre como los deportes, todo aquello que tenga relación con la naturaleza o las plantas y también me gusta estar informada sobre diversos temas que no tengan relación entre sí. Mis primeros pasos en programar fueron a través de cursos como Argentina Programa, Codo a Codo y luego fui parte de un bootcamp donde pude hacer una pasantía en la empresa, simulando casos reales. Mi primer lenguaje fue solo en Java hasta que al estudiar en la UTN conocí otros. El recorrido de los cursos y el conocimiento básico que pude ir adquiriendo me generaron bastante intéres en continuar y formarme en una institución para aprender un poca más sobre el mundo de la programación. 
## Resumen:
El proyecto que voy a presentar es una aplicación diseñada para gestionar un inventario de electrodomésticos que se ingresa mediante un login a través de las siguientes operaciones básicas:

 ![Captura de pantalla 2024-07-03 001834](https://github.com/Flor-Arando/Arando.Florencia.PrimerParcial/assets/99928254/bbae7ac8-7637-4fb6-a9b6-b6c87ffea4ef)

 ![Captura de pantalla 2024-07-03 003146](https://github.com/Flor-Arando/Arando.Florencia.PrimerParcial/assets/99928254/8500a9ae-3629-475b-9b7e-f4f011b6f8e1)

Crear: Permite añadir nuevos electrodomésticos al inventario que es una lista. El usuario puede introducir detalles como el tipo de electrodoméstico (por ejemplo, horno, heladera, licuadora), el nombre, el precio, la potencia, la capacidad y otras características específicas de cada tipo.

 ![Captura de pantalla 2024-07-03 002418](https://github.com/Flor-Arando/Arando.Florencia.PrimerParcial/assets/99928254/558c18a4-b585-48e2-88b3-dc57a83e7aca)
 
Leer: Permite consultar y visualizar los electrodomésticos almacenados en la lista. Esto incluye la posibilidad de ver todos los electrodomésticos.

 ![Captura de pantalla 2024-07-03 002839](https://github.com/Flor-Arando/Arando.Florencia.PrimerParcial/assets/99928254/55e8ed78-a2c6-4e27-afc9-24c33d086ca1)
 
Actualizar: Permite modificar la información de los electrodomésticos existentes. El usuario puede actualizar detalles como el precio, la potencia o cualquier otra característica del electrodoméstico seleccionado.

 ![Captura de pantalla 2024-07-03 003013](https://github.com/Flor-Arando/Arando.Florencia.PrimerParcial/assets/99928254/063c691a-ab90-4de1-a5b7-af7d2a250d05)
 
Eliminar:Permite eliminar electrodomésticos de la lista. El usuario puede seleccionar un electrodoméstico específico para eliminarlo permanentemente del sistema.


## Funcionalidades:
Interfaz de Usuario: la aplicación tiene una interfaz gráfica de usuario (GUI) que facilita la interacción con el sistema. Esto incluye formularios para añadir y editar electrodomésticos, así como tablas o listas para visualizar los datos.

Validaciones: La aplicación contiene validaciones para asegurar que los datos introducidos por el usuario sean correctos y completos.

Base de Datos: Los datos de los electrodomésticos se almacenan en una base de datos de forma automática. 

Manejo de archivos: se pueden abrir/guardar archivos sobre la información que permanece en la base de datos.  

![Captura de pantalla 2024-07-03 003909](https://github.com/Flor-Arando/Arando.Florencia.PrimerParcial/assets/99928254/d9779f00-2d77-4084-8622-5ecb99dc505e)

Manejo de Errores: El sistema muestra mensajes claros para el usuario cuando ocurren problemas (por ejemplo, cuando los datos ingresados son inválidos).

![image](https://github.com/Flor-Arando/Arando.Florencia.PrimerParcial/assets/99928254/e9fcf4b9-4204-426e-a7b6-645b867ea4f0)

Ingreso de usuarios: puede visualizarse la información del usuario que ingresó a la aplicación.

![Captura de pantalla 2024-07-03 004210](https://github.com/Flor-Arando/Arando.Florencia.PrimerParcial/assets/99928254/e4d7e724-00a2-4efd-be48-581571d80029)

## Ejemplo de Uso:
Un usuario ingresa a la aplicación con correo y contraseña. Luego puede añadir un nuevo horno al inventario. Ingresa el tipo, nombre, precio, potencia, capacidad y otras características específicas, luego se guarda la información.
Otro usuario por ejemplo el vendedor quiere ver todos los electrodomésticos disponibles lo verá reflejado en el menú principal mediante un visor de todos los electrodomésticos.
Un administrador nota que un electrodoméstico tiene un error en su información. Selecciona el electrodoméstico, actualiza los detalles correctos y guarda los cambios. Puede necesitar remover un electrodoméstico del inventario por lo que selecciona el electrodoméstico y lo elimina del sistema. Todos los usuarios pueden guardar información en un archivo ó leer archivos que deseen abrir en la aplicación. Sin embargo, no todos tienen el mismo permiso para todas las funcionalidades. A continuación se deja la información necesaria para acceder:

## Usuarios:
## ADMINISTRADOR: admin@admin.com CONTRASEÑA: 12345678 ##
## SUPERVISOR: trobinson@super.com CONTRASEÑA: 12345678 ##
## VENDEDOR: sharris@maiden.com.uk CONTRASEÑA: eddie666 ##

![Captura de pantalla 2024-07-03 022356](https://github.com/Flor-Arando/Arando.Florencia.PrimerParcial/assets/99928254/c8c5216f-02a9-4d7f-a2db-19ef82e1b62d)

## Script sobre la base de datos: descargado el proyecto de la rama segundaParte hay una carpeta llamada "elementos de la solución" abrir y seleccionar "ScriptSql.txt". También el script figura a continuacion:

USE [master]
GO
/****** Object:  Database [electrodomesticos]    Script Date: 2/7/2024 20:55:02 ******/
CREATE DATABASE [electrodomesticos]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'Electrodomesticos', FILENAME = N'C:\SQLDATA\Electrodomesticos.mdf' , SIZE = 8192KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'Electrodomesticos_log', FILENAME = N'C:\SQLDATA\Electrodomesticos_log.ldf' , SIZE = 8192KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
 WITH CATALOG_COLLATION = DATABASE_DEFAULT, LEDGER = OFF
GO
ALTER DATABASE [electrodomesticos] SET COMPATIBILITY_LEVEL = 160
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [electrodomesticos].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [electrodomesticos] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [electrodomesticos] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [electrodomesticos] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [electrodomesticos] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [electrodomesticos] SET ARITHABORT OFF 
GO
ALTER DATABASE [electrodomesticos] SET AUTO_CLOSE OFF 
GO
ALTER DATABASE [electrodomesticos] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [electrodomesticos] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [electrodomesticos] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [electrodomesticos] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [electrodomesticos] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [electrodomesticos] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [electrodomesticos] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [electrodomesticos] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [electrodomesticos] SET  DISABLE_BROKER 
GO
ALTER DATABASE [electrodomesticos] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [electrodomesticos] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [electrodomesticos] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [electrodomesticos] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [electrodomesticos] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [electrodomesticos] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [electrodomesticos] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [electrodomesticos] SET RECOVERY SIMPLE 
GO
ALTER DATABASE [electrodomesticos] SET  MULTI_USER 
GO
ALTER DATABASE [electrodomesticos] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [electrodomesticos] SET DB_CHAINING OFF 
GO
ALTER DATABASE [electrodomesticos] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [electrodomesticos] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [electrodomesticos] SET DELAYED_DURABILITY = DISABLED 
GO
ALTER DATABASE [electrodomesticos] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO
ALTER DATABASE [electrodomesticos] SET QUERY_STORE = ON
GO
ALTER DATABASE [electrodomesticos] SET QUERY_STORE (OPERATION_MODE = READ_WRITE, CLEANUP_POLICY = (STALE_QUERY_THRESHOLD_DAYS = 30), DATA_FLUSH_INTERVAL_SECONDS = 900, INTERVAL_LENGTH_MINUTES = 60, MAX_STORAGE_SIZE_MB = 1000, QUERY_CAPTURE_MODE = AUTO, SIZE_BASED_CLEANUP_MODE = AUTO, MAX_PLANS_PER_QUERY = 200, WAIT_STATS_CAPTURE_MODE = ON)
GO
USE [electrodomesticos]
GO
/****** Object:  Table [dbo].[Electrodomestico]    Script Date: 2/7/2024 20:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Electrodomestico](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[tipo] [varchar](50) NOT NULL,
	[nombre] [varchar](50) NOT NULL,
	[precio] [float] NOT NULL,
	[potencia] [int] NOT NULL,
	[capacidad] [float] NOT NULL,
	[tipoDeUso] [varchar](50) NULL,
	[tipoDeConexion] [varchar](50) NULL,
	[dispenserDeAgua] [bit] NULL,
	[luzInterior] [bit] NULL,
	[fabricaHielo] [bit] NULL,
	[noFrost] [bit] NULL,
	[temporizador] [bit] NULL,
	[termostato] [bit] NULL,
	[tienePulsador] [bit] NULL,
	[cantVelocidades] [int] NULL,
	[pantallaTactil] [bit] NULL,
	[grillElectrico] [bit] NULL,
	[tieneRanuras] [bit] NULL,
	[nivelDeTostado] [int] NULL,
 CONSTRAINT [PK_Electrodomestico] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
USE [master]
GO
ALTER DATABASE [electrodomesticos] SET  READ_WRITE 
GO


### miConexion: 
Data Source=DESKTOP-HESOEVP\SQLEXPRESS;Initial Catalog=electrodomesticos;Integrated Security=True;Encrypt=False


