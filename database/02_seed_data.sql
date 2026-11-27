select IdProveedor, NombreEmpresa, NombreContacto, Telefono, Email, TipoServicio    from proveedores
go
select *  from Inspecciones	
go
select *  from Empleados	
go



INSERT INTO Cargos (NombreCargo, Descripcion)
VALUES ('Administrador MASTER', 'Administrador general con acceso total al sistema.');

go
-- =============================================
-- INSERTAR EMPLEADO MASTER CON TODOS LOS PERMISOS
-- =============================================
INSERT INTO Empleados (
  Nombre, 
  IdCargo, 
  Usuario, 
  Contrasena, 
  Activo, 
  VehiculosGestion, VehiculosEliminar,
  ClientesGestion, ClientesEditar, ClientesEliminar,
  RentasGestion, RentasEditar, RentasEliminar,
  SegurosGestion,
  EmpleadosGestion, EmpleadosPermisos, CargosGestion,
  InspeccionesGestion, ReportesAcceso, ProveedoresGestion
)
VALUES (
  'Administrador General',
  (SELECT IdCargo FROM Cargos WHERE NombreCargo = 'Administrador MASTER'),
  'admin','$2a$12$3sN3RKok/t0VwR6JyE8PvudbE2NiilqJ04UfLHfyrgecPHrgP7zAm'
  ,
  1,
  1, 1,
  1, 1, 1,
  1, 1, 1,
  1,
  1, 1, 1,
  1, 1, 1
);

go 


-- =============================================
-- INSERTAR CLIENTES
-- =============================================
INSERT INTO Clientes (
  Nombre, FechaNacimiento, Sexo, DUI, Pasaporte, NumeroLicencia,
  FechaVencimientoLicencia, Telefono, TelefonoAdicional,
  Email, DireccionCompleta, TipoSangre, Padecimientos
)
VALUES
('Carlos Hernández', '1990-05-14', 'M', '01234567-8', NULL, 'A1234567',
 '2030-12-31', '7777-8888', '7666-9999', 'carlos.hernandez@example.com',
 'Colonia Escalón, San Salvador', 'O+', 'Ninguno'),
('María López', '1985-11-23', 'F', '98765432-1', 'P987654321', NULL,
 NULL, '7722-3344', NULL, 'maria.lopez@example.com',
 'Santa Tecla, La Libertad', 'A-', 'Asma leve'),
('Jorge Ramírez', '1995-03-09', 'M', '12345678-9', NULL, 'B7654321',
 '2028-09-10', '7890-1234', NULL, 'jorge.ramirez@example.com',
 'Santa Ana, Col. San José', 'B+', NULL);

 go
-- =============================================
-- INSERTAR PROVEEDORES
-- =============================================
INSERT INTO Proveedores (
  NombreEmpresa, NombreContacto, Telefono, Email, Direccion, TipoServicio
)
VALUES
('Seguros El Salvador S.A.', 'Ana Martínez', '2250-1122', 'contacto@segurossv.com',
 'Av. Roosevelt #23, San Salvador', 'Seguros vehiculares'),
('AutoParts Plus', 'Luis Pérez', '2225-7788', 'ventas@autopartsplus.com',
 'Blvd. Los Próceres #45, San Salvador', 'Repuestos y mantenimiento'),
('Mecánica Express', 'Ricardo Gómez', '2260-9922', 'servicio@mecanicaexpress.com',
 'Santa Tecla, Av. El Boquerón', 'Reparación y servicio técnico');

 go
-- =============================================
-- INSERTAR SEGUROS (RELACIONADOS CON PROVEEDORES)
-- =============================================
INSERT INTO Seguros (
  IdProveedor, Tipo, Costo, Cobertura, Descripcion, NumeroPoliza,
  FechaVigenciaInicio, FechaVigenciaFin, Activo
)
VALUES
(
  (SELECT IdProveedor FROM Proveedores WHERE NombreEmpresa = 'Seguros El Salvador S.A.'),
  'Seguro Total Vehicular', 350.00,
  'Cobertura completa ante robo, accidente y daños a terceros.',
  'Plan premium para flota completa.',
  'POL-001-2025',
  '2025-01-01', '2026-01-01', 1
),
(
  (SELECT IdProveedor FROM Proveedores WHERE NombreEmpresa = 'Seguros El Salvador S.A.'),
  'Seguro Básico Vehicular', 180.00,
  'Cobertura ante colisiones y daños parciales.',
  'Plan estándar de cobertura limitada.',
  'POL-002-2025',
  '2025-03-01', '2026-03-01', 1
);








SELECT 
        i.IdInspeccion,i.IdRenta,i.Tipo,i.FechaInspeccion,e.Nombre,i.Combustible,i.Kilometraje,i.Observaciones,i.Danios
    FROM Inspecciones i
    LEFT JOIN Empleados e ON i.IdEmpleado = e.IdEmpleado
    ORDER BY i.FechaInspeccion DESC
go

    -- =============================================
-- INSERCIÓN DE EJEMPLO EN LA TABLA VEHICULOS
-- =============================================

INSERT INTO Vehiculos (
    Placa, 
    Marca, 
    Modelo, 
    Anio, 
    Color, 
    Tipo, 
    TipoTransmision, 
    NumeroAsientos, 
    Kilometraje, 
    Estado, 
    PrecioPorDia, 
    PrecioPorHora, 
    ImagenVehiculo
)
VALUES (
    -- Placa (Llave primaria, debe ser única)
    'S678901', 
    -- Marca (OBLIGATORIO)
    'Honda', 
    -- Modelo (OBLIGATORIO)
    'CR-V', 
    -- Anio
    2024, 
    -- Color
    'Negro Diamante', 
    -- Tipo (Ej: Sedán, SUV, Camioneta, Hatchback)
    'SUV', 
    -- TipoTransmision
    'Automática', 
    -- NumeroAsientos
    5, 
    -- Kilometraje (Usando un valor inicial bajo, aunque el DEFAULT es 0)
    1500, 
    -- Estado (Usando el DEFAULT 'Disponible')
    'Disponible', 
    -- PrecioPorDia (OBLIGATORIO)
    75.50, 
    -- PrecioPorHora (Calculado para flexibilidad)
    10.00, 
    -- ImagenVehiculo (Ruta a la imagen para mostrar en la app)
    '~/Recursos/Imagenes/HondaCRV_2024.jpg'
);

go


-- =============================================
-- INSERCIÓN DE EJEMPLO EN LA TABLA RENTAS
-- =============================================

INSERT INTO Rentas (
    IdCliente, 
    Placa, 
    IdEmpleadoRegistra, 
    IdSeguro, 
    FechaHoraInicio, 
    FechaHoraFin, 
    NumeroContrato, 
    RutaDocumentos, 
    PrecioPorDia, 
    PrecioPorHora, 
    Subtotal, 
    CostoSeguro, 
    Total, 
    ObservacionesPrevias, 
    TieneAlarma, 
    DaniosPrevios, 
    Estado
)
VALUES (
    -- IdCliente
    1, 
    -- Placa
    'S678901', 
    -- IdEmpleadoRegistra
    1, 
    -- IdSeguro
    2, 
    -- FechaHoraInicio (Comienza el 27/10 a las 10:00 AM)
    '2025-10-27 10:00:00', 
    -- FechaHoraFin (Termina el 30/10 a las 10:00 AM, 3 días)
    '2025-10-30 10:00:00', 
    -- NumeroContrato (Debe ser único)
    'RENT-2025-10-00129', 
    -- RutaDocumentos
    'C:\RentasDocs\Contrato_00125.pdf', 
    -- PrecioPorDia
    75.50, 
    -- PrecioPorHora
    10.00, 
    -- Subtotal (75.50 * 3 días = 226.50)
    226.50, 
    -- CostoSeguro (15.00 * 3 días = 45.00)
    45.00, 
    -- Total (Subtotal + CostoSeguro = 271.50)
    271.50, 
    -- ObservacionesPrevias
    'El cliente solicitó GPS. Se verifica licencia y DUI en regla.', 
    -- TieneAlarma
    1, -- BIT = 1 (Sí)
    -- DaniosPrevios
    'Ningún daño visible. Se documenta kilometraje inicial 12500.', 
    -- Estado
    'Cancelado'
);
go
select * from  Seguros

go
SELECT Placa,Marca, Modelo,Anio,Color,Tipo,Estado,PrecioPorDia,Kilometraje FROM Vehiculos ORDER BY Placa;

go

