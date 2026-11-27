-- ============================================
-- BASE DE DATOS CARRENGO - VERSIÓN MEJORADA
-- Con CASCADE y relación Proveedores-Seguros
-- ============================================

CREATE DATABASE Carrengo;
GO

USE Carrengo;
GO

-- =============================================
-- TABLA CARGOS (Roles)
-- =============================================
CREATE TABLE Cargos(
  IdCargo INT PRIMARY KEY IDENTITY,
  NombreCargo NVARCHAR(50) NOT NULL UNIQUE,
  Descripcion NVARCHAR(200)
);

-- =============================================
-- TABLA EMPLEADOS (con Permisos integrados)
-- =============================================
CREATE TABLE Empleados (
  IdEmpleado INT PRIMARY KEY IDENTITY,
  Nombre NVARCHAR(100) NOT NULL,
  IdCargo INT FOREIGN KEY REFERENCES Cargos(IdCargo) 
    ON UPDATE CASCADE 
    ON DELETE SET NULL,
  Usuario NVARCHAR(50) UNIQUE NOT NULL,
  Contrasena NVARCHAR(256) NOT NULL,
  Activo BIT DEFAULT 1,
  FechaContratacion DATE DEFAULT GETDATE(),
  
  -- PERMISOS (RBAC)
  VehiculosGestion BIT DEFAULT 0,--si
  VehiculosEliminar BIT DEFAULT 0, --si 

  ClientesGestion BIT DEFAULT 0, --si
  ClientesEditar BIT DEFAULT 0, --si
  ClientesEliminar BIT DEFAULT 0, --si


  RentasGestion BIT DEFAULT 0,--  si
  RentasEditar BIT DEFAULT 0,--  si
  RentasEliminar BIT DEFAULT 0,-- no se esta usandoooo

  SegurosGestion BIT DEFAULT 0, -- si

  EmpleadosGestion BIT DEFAULT 0,--  si
  EmpleadosPermisos BIT DEFAULT 0,--si 
  CargosGestion BIT DEFAULT 0, --si

  InspeccionesGestion BIT DEFAULT 0, --si
  ReportesAcceso BIT DEFAULT 0,  --si  
  ProveedoresGestion BIT DEFAULT 0   --si
);

-- =============================================
-- TABLA CLIENTES
-- =============================================
CREATE TABLE Clientes(
  IdCliente INT PRIMARY KEY IDENTITY,
  Nombre NVARCHAR(100) NOT NULL,
  FechaNacimiento DATE NOT NULL,
  Sexo CHAR(1) CHECK (Sexo IN ('M', 'F')),
  DUI VARCHAR(15) UNIQUE,
  Pasaporte VARCHAR(30),
  NumeroLicencia VARCHAR(30),
  FechaVencimientoLicencia DATE,
  Telefono VARCHAR(20) NOT NULL,
  TelefonoAdicional VARCHAR(20),
  Email NVARCHAR(100),
  DireccionCompleta NVARCHAR(300),
  TipoSangre VARCHAR(5),
  Padecimientos NVARCHAR(500),
  FechaRegistro DATETIME DEFAULT GETDATE()
);

-- =============================================
-- TABLA VEHÍCULOS
-- =============================================
CREATE TABLE Vehiculos (
  Placa VARCHAR(15) PRIMARY KEY,
  Marca NVARCHAR(50) NOT NULL,
  Modelo NVARCHAR(50) NOT NULL,
  Anio INT,
  Color VARCHAR(20),
  Tipo NVARCHAR(50),
  TipoTransmision VARCHAR(20),
  NumeroAsientos INT,
  Kilometraje INT DEFAULT 0,
  Estado NVARCHAR(20) DEFAULT 'Disponible',
  PrecioPorDia DECIMAL(10,2) NOT NULL,
  PrecioPorHora DECIMAL(10,2),
  ImagenVehiculo VARBINARY(MAX) NULL
);


-- =============================================
-- TABLA PROVEEDORES
-- =============================================
CREATE TABLE Proveedores(
  IdProveedor INT PRIMARY KEY IDENTITY,
  NombreEmpresa NVARCHAR(100) NOT NULL,
  NombreContacto NVARCHAR(100),
  Telefono VARCHAR(20),
  Email NVARCHAR(100),
  Direccion NVARCHAR(300),
  TipoServicio NVARCHAR(100),
  FechaRegistro DATETIME DEFAULT GETDATE()
);

-- =============================================
-- TABLA SEGUROS (Conectada con Proveedores)
-- =============================================
CREATE TABLE Seguros(
  IdSeguro INT PRIMARY KEY IDENTITY,
  IdProveedor INT FOREIGN KEY REFERENCES Proveedores(IdProveedor) 
    ON UPDATE CASCADE 
    ON DELETE SET NULL,  -- Si se elimina proveedor, el seguro queda sin proveedor
  Tipo VARCHAR(50) NOT NULL,
  Costo DECIMAL(10,2) NOT NULL,
  Cobertura NVARCHAR(300),
  Descripcion NVARCHAR(500),
  NumeroPoliza VARCHAR(50),  -- Número de póliza con el proveedor
  FechaVigenciaInicio DATE,
  FechaVigenciaFin DATE,
  Activo BIT DEFAULT 1
);

-- =============================================
-- TABLA RENTAS
-- =============================================
CREATE TABLE Rentas (
  IdRenta INT PRIMARY KEY IDENTITY,
  IdCliente INT FOREIGN KEY REFERENCES Clientes(IdCliente) 
    ON UPDATE CASCADE 
    ON DELETE CASCADE,
  Placa VARCHAR(15) FOREIGN KEY REFERENCES Vehiculos(Placa) 
    ON UPDATE CASCADE 
    ON DELETE CASCADE,
  IdEmpleadoRegistra INT FOREIGN KEY REFERENCES Empleados(IdEmpleado) 
    ON UPDATE NO ACTION 
    ON DELETE NO ACTION,
  IdSeguro INT FOREIGN KEY REFERENCES Seguros(IdSeguro) 
    ON UPDATE CASCADE 
    ON DELETE SET NULL,
  
  FechaReserva DATETIME DEFAULT GETDATE(),
  FechaHoraInicio DATETIME NOT NULL,
  FechaHoraFin DATETIME NOT NULL,
  NumeroContrato VARCHAR(50) UNIQUE,
  RutaDocumentos NVARCHAR(500),
  
  PrecioPorDia DECIMAL(10,2) NOT NULL,
  PrecioPorHora DECIMAL(10,2),
  DiasRentados AS (DATEDIFF(DAY, FechaHoraInicio, FechaHoraFin)) PERSISTED,
  HorasRentadas AS (DATEDIFF(HOUR, FechaHoraInicio, FechaHoraFin)) PERSISTED,
  Subtotal DECIMAL(10,2),
  CostoSeguro DECIMAL(10,2),
  Total DECIMAL(10,2) NOT NULL,
  
  ObservacionesPrevias NVARCHAR(1000),
  TieneAlarma BIT DEFAULT 0,
  DaniosPrevios NVARCHAR(500),
  Estado NVARCHAR(20) DEFAULT 'Reservado'
);

-- =============================================
-- TABLA PAGOS
-- =============================================
CREATE TABLE Pagos(
  IdPago INT PRIMARY KEY IDENTITY,
  IdRenta INT FOREIGN KEY REFERENCES Rentas(IdRenta) 
    ON UPDATE CASCADE 
    ON DELETE CASCADE,
  
  FechaPago DATETIME DEFAULT GETDATE(),
  FormaPago VARCHAR(50),
  TipoPago VARCHAR(50),
  Monto DECIMAL(10,2) NOT NULL,
  Impuestos DECIMAL(10,2) DEFAULT 0,
  Descuento DECIMAL(10,2) DEFAULT 0,
  Promocion NVARCHAR(100),
  Total AS (Monto + Impuestos - Descuento) PERSISTED,
  Estado VARCHAR(20) DEFAULT 'Completado',
  
  IdEmpleadoRegistra INT FOREIGN KEY REFERENCES Empleados(IdEmpleado) 
    ON UPDATE NO ACTION 
    ON DELETE NO ACTION
);

-- =============================================
-- TABLA INSPECCIONES
-- =============================================
CREATE TABLE Inspecciones(
  IdInspeccion INT PRIMARY KEY IDENTITY,
  IdRenta INT FOREIGN KEY REFERENCES Rentas(IdRenta) 
    ON UPDATE CASCADE 
    ON DELETE CASCADE,
  IdEmpleado INT FOREIGN KEY REFERENCES Empleados(IdEmpleado) 
    ON UPDATE NO ACTION 
    ON DELETE NO ACTION,
  
  FechaInspeccion DATETIME DEFAULT GETDATE(),
  Tipo VARCHAR(20) NOT NULL,
  Combustible VARCHAR(20),
  Kilometraje INT,
  Observaciones NVARCHAR(1000),
  Danios NVARCHAR(1000),
  RutaFotos NVARCHAR(500)
);

-- =============================================
-- TABLA DEVOLUCIONES
-- =============================================
CREATE TABLE Devoluciones(
  IdDevolucion INT PRIMARY KEY IDENTITY,
  IdInspeccion INT FOREIGN KEY REFERENCES Inspecciones(IdInspeccion) 
    ON UPDATE CASCADE 
    ON DELETE CASCADE,
  
  FechaDevolucion DATETIME NOT NULL,
  FechaDevolucionEsperada DATETIME,
  EsTardia BIT DEFAULT 0,
  DiasRetraso INT DEFAULT 0,
  MontoMulta DECIMAL(10,2) DEFAULT 0,
  CargoCombustible DECIMAL(10,2) DEFAULT 0,
  CargoDanios DECIMAL(10,2) DEFAULT 0,
  TotalCargosAdicionales AS (MontoMulta + CargoCombustible + CargoDanios) PERSISTED
);

GO




INSERT INTO Cargos (NombreCargo, Descripcion)
VALUES ('Master', 'Administrador principal con acceso total al sistema');

-- Insertar usuario Master con todos los permisos
-- Contraseña: Admin123 (Hash SHA256)
INSERT INTO Empleados (
  Nombre, 
  IdCargo, 
  Usuario, 
  Contrasena, 
  Activo,
  FechaContratacion,
  -- Todos los permisos en 1
  VehiculosGestion,
  VehiculosEliminar,
  ClientesGestion,
  ClientesEditar,
  ClientesEliminar,
  RentasGestion,
  RentasEditar,
  RentasEliminar,
  SegurosGestion,
  EmpleadosGestion,
  EmpleadosPermisos,
  CargosGestion,
  InspeccionesGestion,
  ReportesAcceso,
  ProveedoresGestion
)
VALUES (
  'Administrador Master',
  1, -- IdCargo Master
  'master',
  '$2a$12$3sN3RKok/t0VwR6JyE8PvudbE2NiilqJ04UfLHfyrgecPHrgP7zAm', --  de "Admin123" o 1234 ya no me acuerdo xD
  1,
  GETDATE(),
  1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1
);


go




CREATE PROCEDURE sp_Buscar_Empleados 
    @buscar VARCHAR(50)
AS 
BEGIN
    SELECT 
        e.IdEmpleado, 
        e.Nombre, 
        c.NombreCargo, 
        e.Usuario, 
        e.FechaContratacion 
    FROM Empleados e
    INNER JOIN Cargos c ON e.IdCargo = c.IdCargo
    WHERE e.IdEmpleado = TRY_CAST(@buscar AS INT) 
        or e.Nombre LIKE '%' + @buscar + '%'  
       or  e.Usuario LIKE '%' + @buscar + '%'
END

go
create procedure sp_Buscar_Clientes
    @buscar varchar(50)
    as 
  begin 
    select IdCliente, Nombre, FechaNacimiento, Sexo, DUI, Telefono, Email, DireccionCompleta  from clientes
    where IdCliente = TRY_CAST(@buscar as int) 
    or Nombre like '%'+@buscar+'%'
    or DUI like '%'+@buscar+'%'
    or NumeroLicencia like '%'+@buscar+'%'
    end 
go
 Create procedure sp_Buscar_Proveedor
 @buscar varchar(50)
 as 
 begin
 select IdProveedor, NombreEmpresa, NombreContacto, 
 Telefono, Email, TipoServicio 
 from proveedores
 where IdProveedor = TRY_CAST(@buscar as int)
 or  NombreContacto like  '%'+@buscar+'%'
 or NombreEmpresa like  '%'+@buscar+'%'
 or Email like  '%'+@buscar+'%'
 or  TipoServicio like  '%'+@buscar+'%'
 end
 go
 CREATE PROCEDURE sp_Buscar_Inspecciones2
@buscar varchar(50) AS 
BEGIN
    SELECT 
        i.IdInspeccion,
        i.IdRenta,
        i.Tipo,
        i.FechaInspeccion,
        e.Nombre ,
        i.Combustible,
        i.Kilometraje,
        i.Observaciones,
        i.Danios
    FROM Inspecciones i
    inner JOIN Empleados e ON i.IdEmpleado = e.IdEmpleado
    where i.IdEmpleado =  TRY_CAST(@buscar as int)
    or i.IdRenta = TRY_CAST(@buscar as int)
    or i.IdInspeccion = TRY_CAST(@buscar as int)
    or e.Nombre  like  '%'+@buscar+'%'
    or i.Tipo like  '%'+@buscar+'%'

END
go

create procedure sp_Buscar_Vehiculos
    @buscar varchar(50)
    as 
  begin 
    select Placa, Marca, Modelo, Anio, Color, Tipo, Estado, PrecioPorDia, PrecioPorHora , Kilometraje  from Vehiculos
    where Placa  like '%'+@buscar+'%'
    or Marca like '%'+@buscar+'%'
    or Modelo like '%'+@buscar+'%'
    or Color like '%'+@buscar+'%'
    or Estado like '%'+@buscar+'%'
    or Tipo like '%'+@buscar+'%'
    end 
 
 go 

 create procedure sp_Buscar_Vehiculos2
    @buscar varchar(50)
    as 
  begin 
    select Placa, Marca, Modelo, Anio, Color, Tipo, Estado, PrecioPorDia, PrecioPorHora , Kilometraje  from Vehiculos
    where (Placa  like '%'+@buscar+'%'
    or Marca like '%'+@buscar+'%'
    or Modelo like '%'+@buscar+'%'
    or Color like '%'+@buscar+'%'
    or Estado like '%'+@buscar+'%'
    or Tipo like '%'+@buscar+'%')
    and Estado = 'Disponible'
    end 
 
 go 


 go

 CREATE  PROCEDURE sp_FiltrarVehiculos
    @estado NVARCHAR(50) = NULL,
    @tipo NVARCHAR(50) = NULL
AS
BEGIN
    SELECT Placa, Marca, Modelo, Anio, Color, Tipo, Estado, PrecioPorDia, Kilometraje
    FROM Vehiculos
    WHERE
        (@estado IS NULL OR Estado = @estado)
        AND (@tipo IS NULL OR Tipo = @tipo)
    ORDER BY Placa;
END;



--CREATE PROCEDURE sp_Listar_Rentas
--AS 
--BEGIN
--    SELECT r.IdRenta,c.Nombre AS NombreCliente,r.Placa,  v.Marca,     r.FechaHoraInicio,r.FechaHoraFin,r.DiasRentados,r.Total,r.Estado
--    FROM Rentas r INNER JOIN Clientes c ON r.IdCliente = c.IdCliente INNER JOIN Vehiculos v ON r.Placa = v.Placa ORDER BY r.FechaReserva DESC
--END

--drop procedure sp_Listar_Rentas

go
 CREATE  PROCEDURE sp_FiltrarRentas
    @estado NVARCHAR(50) = NULL
AS
BEGIN
SELECT r.IdRenta,c.Nombre AS NombreCliente,r.Placa,  v.Marca,     r.FechaHoraInicio,r.FechaHoraFin,r.DiasRentados,r.Total,r.Estado
    FROM Rentas r INNER JOIN Clientes c ON r.IdCliente = c.IdCliente INNER JOIN Vehiculos v ON r.Placa = v.Placa 
    WHERE
        (@estado IS NULL OR r.Estado = @estado)

        ORDER BY r.Estado ASC
END;

go


--select *  from Rentas

---- ¿Existe la tabla?
--SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Rentas';

---- ¿Existe el stored proc?
--SELECT * FROM INFORMATION_SCHEMA.ROUTINES WHERE ROUTINE_NAME = 'sp_FiltrarRentas';

 CREATE  PROCEDURE sp_BuscarRenta
    @buscar NVARCHAR(50) = NULL
AS
BEGIN
SELECT r.IdRenta,c.Nombre AS NombreCliente,r.Placa,  v.Marca,     r.FechaHoraInicio,r.FechaHoraFin,r.DiasRentados,r.Total,r.Estado
    FROM Rentas r INNER JOIN Clientes c ON r.IdCliente = c.IdCliente INNER JOIN Vehiculos v ON r.Placa = v.Placa 
    WHERE
        c.Nombre like '%'+@buscar+'%' or 
        r.Placa like '%'+@buscar+'%' or 
        r.NumeroContrato like '%'+@buscar+'%' or 
        r.IdRenta = TRY_CAST(@buscar as int)

        ORDER BY r.Estado ASC
END;

--drop procedure sp_FiltrarRentas

go

 CREATE  PROCEDURE sp_BuscarSeguro
    @buscar NVARCHAR(50) = NULL
AS
BEGIN
select IdSeguro, Tipo, Costo, Cobertura, Descripcion,NumeroPoliza from Seguros

    WHERE
      (  Cobertura like '%'+@buscar+'%' or 
        Tipo like '%'+@buscar+'%' or 
        IdSeguro = TRY_CAST(@buscar as int) or 
       Costo = TRY_CAST(@buscar AS DECIMAL(10,2)) )
       AND Activo = 1
END;

go

--
--select IdSeguro, Tipo, Costo, Cobertura, Descripcion,NumeroPoliza from Seguros






 CREATE  PROCEDURE sp_BuscarSeguro2
    @buscar NVARCHAR(50) = NULL
AS begin
select s.IdSeguro, s.Tipo, s.Costo, s.Cobertura, s.NumeroPoliza, p.NombreEmpresa as ProveedorNombre, s.FechaVigenciaFin as Vigencia from seguros s inner join Proveedores p on s.IdProveedor = p.IdProveedor 
WHERE s.Tipo LIKE '%' + @buscar + '%' OR
s.NumeroPoliza LIKE '%' + @buscar + '%' OR
 s.IdSeguro = TRY_CAST(@buscar as int )
END

        GO 
        
   
   
 CREATE  PROCEDURE sp_FiltrarSeguro2
    @buscar NVARCHAR(50) = NULL
AS begin
select s.IdSeguro, s.Tipo, s.Costo, s.Cobertura, s.NumeroPoliza, p.NombreEmpresa as ProveedorNombre, s.FechaVigenciaFin as Vigencia from seguros s inner join Proveedores p on s.IdProveedor = p.IdProveedor 
WHERE 
 p.IdProveedor = TRY_CAST(@buscar as int )
END

GO 




