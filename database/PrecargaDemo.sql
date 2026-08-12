/*
    StellarMinds - Precarga de datos para demo local
    -------------------------------------------------
    IMPORTANTE: este script LIMPIA los datos de las tablas funcionales y carga
    un dataset coherente para demostraciones. Ejecutarlo sobre la BD local
    ObligatorioDWIA luego de aplicar las migraciones.

    Credenciales demo:
      Administrador: admin / Stellar1!
      Coordinador:   coord / Stellar1!
      Socio:         joaquin / Stellar1!
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- =============================================================
-- 1. LIMPIEZA (respetando claves foráneas)
-- =============================================================
DELETE FROM [dbo].[Auditorias];
DELETE FROM [dbo].[Observaciones];
DELETE FROM [dbo].[EquipoPrestamo];
DELETE FROM [dbo].[Prestamos];
DELETE FROM [dbo].[Equipos];
DELETE FROM [dbo].[ObjetosCelestes];
DELETE FROM [dbo].[Usuarios];

-- =============================================================
-- 2. USUARIOS
-- Rol: 0 Administrador | 1 Coordinador | 2 Socio
-- =============================================================
SET IDENTITY_INSERT [dbo].[Usuarios] ON;
INSERT INTO [dbo].[Usuarios]
([Id],[NombreCompleto],[Direccion_NumeroPuerta],[Telefono],[Email_Valor],[NombreUsuario],[Contrasenia_Valor],[Rol],[Direccion_Calle]) VALUES
(1,N'Administrador StellarMinds',N'1845',N'099100100',N'admin@stellarminds.uy',N'admin',N'Stellar1!',0,N'Av. 18 de Julio'),
(2,N'Lucía Fernández',N'2140',N'099210101',N'lucia.fernandez@stellarminds.uy',N'coord',N'Stellar1!',1,N'Av. Italia'),
(3,N'Martín Pereira',N'1260',N'099210102',N'martin.pereira@stellarminds.uy',N'mpereira',N'Stellar1!',1,N'Bulevar Artigas'),
(4,N'Joaquín Alonso',N'1548',N'099310101',N'joaquin.alonso@email.com',N'joaquin',N'Stellar1!',2,N'Rivera'),
(5,N'Sofía Rodríguez',N'920',N'099310102',N'sofia.rodriguez@email.com',N'srodriguez',N'Stellar1!',2,N'Colonia'),
(6,N'Mateo Silva',N'2301',N'099310103',N'mateo.silva@email.com',N'msilva',N'Stellar1!',2,N'Luis Alberto de Herrera'),
(7,N'Valentina García',N'772',N'099310104',N'valentina.garcia@email.com',N'vgarcia',N'Stellar1!',2,N'Gaboto'),
(8,N'Felipe Acosta',N'1810',N'099310105',N'felipe.acosta@email.com',N'facosta',N'Stellar1!',2,N'Constituyente'),
(9,N'Camila Méndez',N'1115',N'099310106',N'camila.mendez@email.com',N'cmendez',N'Stellar1!',2,N'Maldonado'),
(10,N'Agustín López',N'645',N'099310107',N'agustin.lopez@email.com',N'alopez',N'Stellar1!',2,N'Paysandú'),
(11,N'Florencia Núñez',N'1432',N'099310108',N'florencia.nunez@email.com',N'fnunez',N'Stellar1!',2,N'Canelones');
SET IDENTITY_INSERT [dbo].[Usuarios] OFF;

-- =============================================================
-- 3. OBJETOS CELESTES
-- Tipo: 0 Planeta | 1 Galaxia | 2 Nebulosa | 3 Estrella
-- =============================================================
SET IDENTITY_INSERT [dbo].[ObjetosCelestes] ON;
INSERT INTO [dbo].[ObjetosCelestes] ([Id],[Nombre],[Tipo],[MagnitudAparente]) VALUES
(1,N'Luna',0,-12.70),(2,N'Júpiter',0,-2.20),(3,N'Saturno',0,0.50),(4,N'Marte',0,-1.50),(5,N'Venus',0,-4.30),
(6,N'Galaxia de Andrómeda (M31)',1,3.40),(7,N'Galaxia del Sombrero (M104)',1,8.00),(8,N'Galaxia del Remolino (M51)',1,8.40),(9,N'Galaxia del Triángulo (M33)',1,5.70),
(10,N'Nebulosa de Orión (M42)',2,4.00),(11,N'Nebulosa del Cangrejo (M1)',2,8.40),(12,N'Nebulosa del Águila (M16)',2,6.00),(13,N'Nebulosa de la Laguna (M8)',2,6.00),
(14,N'Sirio',3,-1.46),(15,N'Canopus',3,-0.74),(16,N'Alfa Centauri',3,-0.27),(17,N'Betelgeuse',3,0.50),(18,N'Rigel',3,0.18);
SET IDENTITY_INSERT [dbo].[ObjetosCelestes] OFF;

-- =============================================================
-- 4. EQUIPOS - TPH en tabla Equipos
-- =============================================================
SET IDENTITY_INSERT [dbo].[Equipos] ON;

-- Telescopios 1-6
INSERT INTO [dbo].[Equipos]
([Id],[Marca],[Modelo],[CantidadDisponible],[Discriminator],[TipoSensor],[Resolucion],[TamanoPixelMicras],[Tipo],[CargaUtilKg],[EsComputarizada],[DiametroMm],[AperturaMm],[RelacionFocal],[DistanciaFocalMm],[PesoKg],[CampoVisionGrados]) VALUES
(1,N'Sky-Watcher',N'Explorer 130P',3,N'Telescopio',NULL,NULL,NULL,NULL,NULL,NULL,NULL,130,5.00,650,4.0,NULL),
(2,N'Celestron',N'NexStar 6SE',2,N'Telescopio',NULL,NULL,NULL,NULL,NULL,NULL,NULL,150,10.00,1500,8.0,NULL),
(3,N'Orion',N'SkyQuest XT8',2,N'Telescopio',NULL,NULL,NULL,NULL,NULL,NULL,NULL,203,5.91,1200,9.0,NULL),
(4,N'Sky-Watcher',N'Heritage 150P',3,N'Telescopio',NULL,NULL,NULL,NULL,NULL,NULL,NULL,150,5.00,750,3.5,NULL),
(5,N'Celestron',N'AstroMaster 70AZ',4,N'Telescopio',NULL,NULL,NULL,NULL,NULL,NULL,NULL,70,12.86,900,3.2,NULL),
(6,N'Meade',N'Polaris 114EQ',3,N'Telescopio',NULL,NULL,NULL,NULL,NULL,NULL,NULL,114,8.77,1000,5.5,NULL);

-- Monturas 7-12 | Tipo 0 ECUATORIAL, 1 ALT_AZIMUTAL, 2 HIBRIDA
INSERT INTO [dbo].[Equipos]
([Id],[Marca],[Modelo],[CantidadDisponible],[Discriminator],[TipoSensor],[Resolucion],[TamanoPixelMicras],[Tipo],[CargaUtilKg],[EsComputarizada],[DiametroMm],[AperturaMm],[RelacionFocal],[DistanciaFocalMm],[PesoKg],[CampoVisionGrados]) VALUES
(7,N'Sky-Watcher',N'EQ3-2',3,N'Montura',NULL,NULL,NULL,0,7.0,0,NULL,NULL,NULL,NULL,5.5,NULL),
(8,N'Celestron',N'Advanced VX',2,N'Montura',NULL,NULL,NULL,0,13.6,1,NULL,NULL,NULL,NULL,7.7,NULL),
(9,N'iOptron',N'CEM26',2,N'Montura',NULL,NULL,NULL,0,12.0,1,NULL,NULL,NULL,NULL,4.5,NULL),
(10,N'Sky-Watcher',N'AZ-GTi',3,N'Montura',NULL,NULL,NULL,2,5.0,1,NULL,NULL,NULL,NULL,1.3,NULL),
(11,N'Celestron',N'CG-4',3,N'Montura',NULL,NULL,NULL,0,9.0,0,NULL,NULL,NULL,NULL,6.0,NULL),
(12,N'Sky-Watcher',N'Star Adventurer GTi',2,N'Montura',NULL,NULL,NULL,0,5.0,1,NULL,NULL,NULL,NULL,2.6,NULL);

-- Oculares 13-18
INSERT INTO [dbo].[Equipos]
([Id],[Marca],[Modelo],[CantidadDisponible],[Discriminator],[TipoSensor],[Resolucion],[TamanoPixelMicras],[Tipo],[CargaUtilKg],[EsComputarizada],[DiametroMm],[AperturaMm],[RelacionFocal],[DistanciaFocalMm],[PesoKg],[CampoVisionGrados]) VALUES
(13,N'Celestron',N'Omni 25mm',5,N'Ocular',NULL,NULL,NULL,NULL,NULL,NULL,25,NULL,NULL,NULL,NULL,50),
(14,N'Celestron',N'Omni 10mm',5,N'Ocular',NULL,NULL,NULL,NULL,NULL,NULL,10,NULL,NULL,NULL,NULL,50),
(15,N'Explore Scientific',N'82° 14mm',4,N'Ocular',NULL,NULL,NULL,NULL,NULL,NULL,14,NULL,NULL,NULL,NULL,82),
(16,N'Tele Vue',N'Plössl 32mm',4,N'Ocular',NULL,NULL,NULL,NULL,NULL,NULL,32,NULL,NULL,NULL,NULL,50),
(17,N'Baader',N'Hyperion 17mm',4,N'Ocular',NULL,NULL,NULL,NULL,NULL,NULL,17,NULL,NULL,NULL,NULL,68),
(18,N'Meade',N'Series 4000 26mm',4,N'Ocular',NULL,NULL,NULL,NULL,NULL,NULL,26,NULL,NULL,NULL,NULL,52);

-- Cámaras 19-24 | Sensor 0 CMOS, 1 CCD
INSERT INTO [dbo].[Equipos]
([Id],[Marca],[Modelo],[CantidadDisponible],[Discriminator],[TipoSensor],[Resolucion],[TamanoPixelMicras],[Tipo],[CargaUtilKg],[EsComputarizada],[DiametroMm],[AperturaMm],[RelacionFocal],[DistanciaFocalMm],[PesoKg],[CampoVisionGrados]) VALUES
(19,N'ZWO',N'ASI120MC-S',3,N'Camara',0,N'1280x960',3.75,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),
(20,N'ZWO',N'ASI224MC',3,N'Camara',0,N'1304x976',3.75,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),
(21,N'Canon',N'EOS 2000D',2,N'Camara',0,N'6000x4000',3.72,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),
(22,N'Nikon',N'D5600',2,N'Camara',0,N'6000x4000',3.89,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),
(23,N'QHY',N'QHY5III462C',2,N'Camara',0,N'1920x1080',2.90,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),
(24,N'Atik',N'Infinity Mono',2,N'Camara',1,N'1392x1040',6.45,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL);

SET IDENTITY_INSERT [dbo].[Equipos] OFF;

-- =============================================================
-- 5. PRÉSTAMOS
-- Estado: 0 EN_PRESTAMO | 1 DEVUELTO
-- Fechas cercanas a agosto 2026 para una demo actual.
-- =============================================================
SET IDENTITY_INSERT [dbo].[Prestamos] ON;
INSERT INTO [dbo].[Prestamos] ([Id],[FechaInicio],[FechaFin],[Estado],[UsuarioId]) VALUES
(1,'2026-08-08T00:00:00','2026-08-18T00:00:00',0,4),
(2,'2026-08-10T00:00:00','2026-08-17T00:00:00',0,5),
(3,'2026-08-05T00:00:00','2026-08-15T00:00:00',0,6),
(4,'2026-08-11T00:00:00','2026-08-21T00:00:00',0,7),
(5,'2026-08-01T00:00:00','2026-08-09T00:00:00',1,8),
(6,'2026-07-24T00:00:00','2026-08-03T00:00:00',1,9),
(7,'2026-07-18T00:00:00','2026-07-28T00:00:00',1,10),
(8,'2026-07-10T00:00:00','2026-07-20T00:00:00',1,11),
(9,'2026-07-02T00:00:00','2026-07-12T00:00:00',1,4),
(10,'2026-06-22T00:00:00','2026-07-02T00:00:00',1,5),
(11,'2026-06-10T00:00:00','2026-06-20T00:00:00',1,6),
(12,'2026-05-28T00:00:00','2026-06-08T00:00:00',1,7),
(13,'2026-05-15T00:00:00','2026-05-25T00:00:00',1,8),
(14,'2026-04-20T00:00:00','2026-04-30T00:00:00',1,9);
SET IDENTITY_INSERT [dbo].[Prestamos] OFF;

-- Asociación de equipos: siempre Telescopio + Montura + Cámara/Ocular
INSERT INTO [dbo].[EquipoPrestamo] ([EquiposId],[PrestamosId]) VALUES
(1,1),(7,1),(19,1),
(2,2),(8,2),(20,2),
(4,3),(10,3),(13,3),
(5,4),(11,4),(14,4),
(3,5),(9,5),(21,5),
(1,6),(7,6),(15,6),
(6,7),(9,7),(22,7),
(4,8),(10,8),(16,8),
(2,9),(8,9),(23,9),
(5,10),(11,10),(17,10),
(1,11),(12,11),(24,11),
(6,12),(7,12),(18,12),
(4,13),(9,13),(20,13),
(2,14),(8,14),(13,14);

-- =============================================================
-- 6. OBSERVACIONES
-- Indicador: 0 IDEAL | 1 ADECUADO | 2 NO_RECOMENDABLE
-- Se repiten objetos para que el ranking produzca resultados visibles.
-- =============================================================
SET IDENTITY_INSERT [dbo].[Observaciones] ON;
INSERT INTO [dbo].[Observaciones]
([Id],[FechaObservacion],[PrestamoId],[ObjetoCelesteId],[Indicador],[Detalle]) VALUES
(1,'2026-08-09T22:15:00',1,1,0,N'Excelente contraste lunar y gran nivel de detalle en cráteres.'),
(2,'2026-08-10T23:05:00',1,2,0,N'Júpiter presentó bandas atmosféricas definidas y cuatro lunas visibles.'),
(3,'2026-08-11T21:50:00',2,3,0,N'Saturno mostró el sistema de anillos con muy buena definición.'),
(4,'2026-08-11T23:10:00',2,10,1,N'La Nebulosa de Orión fue registrada correctamente con exposición moderada.'),
(5,'2026-08-07T22:40:00',3,1,0,N'Observación lunar cómoda, luminosa y estable.'),
(6,'2026-08-08T23:25:00',3,14,0,N'Sirio resultó muy sencillo de localizar y observar.'),
(7,'2026-08-12T00:05:00',4,4,1,N'Marte pudo observarse con detalle moderado dadas las condiciones.'),
(8,'2026-08-12T00:35:00',4,16,1,N'Alfa Centauri se observó con buena nitidez.'),
(9,'2026-08-05T22:20:00',5,6,1,N'Andrómeda fue capturada con buen campo y exposición prolongada.'),
(10,'2026-08-06T23:10:00',5,10,0,N'M42 ofreció una estructura muy definida en la captura.'),
(11,'2026-07-29T22:50:00',6,3,0,N'Los anillos de Saturno se distinguieron con facilidad.'),
(12,'2026-07-30T23:20:00',6,2,0,N'Júpiter mostró buen contraste aun con turbulencia atmosférica.'),
(13,'2026-07-22T22:10:00',7,9,1,N'La Galaxia del Triángulo requirió cielo oscuro pero fue detectable.'),
(14,'2026-07-23T23:40:00',7,7,2,N'La Galaxia del Sombrero resultó demasiado tenue para esta configuración.'),
(15,'2026-07-15T21:55:00',8,1,0,N'La Luna fue utilizada para una sesión de observación inicial.'),
(16,'2026-07-16T22:45:00',8,17,1,N'Betelgeuse mostró una observación clara y estable.'),
(17,'2026-07-06T23:15:00',9,11,1,N'La Nebulosa del Cangrejo requirió exposición prolongada.'),
(18,'2026-07-07T23:50:00',9,6,0,N'Andrómeda presentó un núcleo brillante y estructura apreciable.'),
(19,'2026-06-28T22:25:00',10,2,0,N'Júpiter fue el mejor objetivo de la sesión.'),
(20,'2026-06-29T23:00:00',10,3,0,N'Saturno se observó con excelente estabilidad.'),
(21,'2026-06-16T22:35:00',11,12,1,N'La Nebulosa del Águila fue detectable con dificultad media.'),
(22,'2026-06-17T23:10:00',11,10,0,N'La Nebulosa de Orión produjo una captura limpia y contrastada.'),
(23,'2026-06-03T21:50:00',12,1,0,N'La Luna ofreció excelentes condiciones para pruebas ópticas.'),
(24,'2026-05-21T22:30:00',13,6,1,N'Andrómeda fue visible como una extensa mancha difusa.'),
(25,'2026-04-26T23:15:00',14,8,2,N'M51 fue demasiado exigente para las condiciones de esa noche.'),
(26,'2026-04-27T22:40:00',14,2,0,N'Júpiter se observó con muy buen contraste.'),
(27,'2026-08-10T22:30:00',1,10,1,N'M42 fue visible aunque con menor detalle que en una configuración dedicada.'),
(28,'2026-08-11T22:40:00',2,6,1,N'Andrómeda fue capturada satisfactoriamente con esta combinación de equipos.');
SET IDENTITY_INSERT [dbo].[Observaciones] OFF;

-- =============================================================
-- 7. AUDITORÍAS DE PRÉSTAMOS
-- Acción: 0 ALTA_PRESTAMO | 1 DEVOLUCION_PRESTAMO
-- =============================================================
SET IDENTITY_INSERT [dbo].[Auditorias] ON;
INSERT INTO [dbo].[Auditorias] ([Id],[Fecha],[Accion],[PrestamoId],[UsuarioId]) VALUES
(1,'2026-08-08T09:15:00',0,1,2),(2,'2026-08-10T10:20:00',0,2,3),(3,'2026-08-05T11:05:00',0,3,2),(4,'2026-08-11T09:40:00',0,4,3),
(5,'2026-08-01T12:00:00',0,5,2),(6,'2026-08-09T17:45:00',1,5,2),
(7,'2026-07-24T10:10:00',0,6,3),(8,'2026-08-03T18:15:00',1,6,3),
(9,'2026-07-18T09:30:00',0,7,2),(10,'2026-07-28T16:50:00',1,7,2),
(11,'2026-07-10T14:20:00',0,8,3),(12,'2026-07-20T18:05:00',1,8,3),
(13,'2026-07-02T09:10:00',0,9,2),(14,'2026-07-12T17:30:00',1,9,2),
(15,'2026-06-22T11:40:00',0,10,3),(16,'2026-07-02T16:15:00',1,10,3),
(17,'2026-06-10T10:25:00',0,11,2),(18,'2026-06-20T18:40:00',1,11,2),
(19,'2026-05-28T13:15:00',0,12,3),(20,'2026-06-08T17:55:00',1,12,3),
(21,'2026-05-15T08:50:00',0,13,2),(22,'2026-05-25T17:10:00',1,13,2),
(23,'2026-04-20T10:05:00',0,14,3),(24,'2026-04-30T16:45:00',1,14,3);
SET IDENTITY_INSERT [dbo].[Auditorias] OFF;

COMMIT TRANSACTION;

PRINT 'Precarga StellarMinds completada correctamente.';
PRINT 'Login admin: admin / Stellar1!';
PRINT 'Login coordinador: coord / Stellar1!';
PRINT 'Login socio: joaquin / Stellar1!';
