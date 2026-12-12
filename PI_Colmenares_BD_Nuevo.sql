-- ============================================================================
-- UNIVERSIDAD REGIONAL AUTÓNOMA DE LOS ANDES "UNIANDES"
-- PROYECTO INTEGRADOR - ADMINISTRACIÓN DE BASE DE DATOS
-- SISTEMA DE GESTIÓN Y TRAZABILIDAD APÍCOLA ("COLMENARES LA PERLA")
-- Enfoque: Producción y Envasado de Miel de Abeja
-- ============================================================================

DROP DATABASE IF EXISTS db_colmenares_la_perla;
CREATE DATABASE db_colmenares_la_perla CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE db_colmenares_la_perla;

-- ============================================================================
-- 1. CREACIÓN DE TABLAS (BASE DE DATOS FÍSICA Y RESTRICCIONES)
-- ============================================================================

-- Tabla de Roles (Basada en el levantamiento de 3 áreas internas)
CREATE TABLE roles (
    id_rol INT AUTO_INCREMENT PRIMARY KEY,
    nombre_rol VARCHAR(60) NOT NULL UNIQUE,
    descripcion VARCHAR(255) NOT NULL
);

-- Tabla de Usuarios (Con encriptación SHA2 para contraseñas y datos sensibles)
CREATE TABLE usuarios (
    id_usuario INT AUTO_INCREMENT PRIMARY KEY,
    nombres VARCHAR(100) NOT NULL,
    usuario_login VARCHAR(50) NOT NULL UNIQUE,
    clave_hash VARCHAR(64) NOT NULL, -- Almacena SHA2(clave, 256)
    telefono_encriptado VARBINARY(255), -- Almacena AES_ENCRYPT
    id_rol INT NOT NULL,
    estado ENUM('ACTIVO', 'INACTIVO') DEFAULT 'ACTIVO',
    CONSTRAINT fk_usuario_rol FOREIGN KEY (id_rol) REFERENCES roles(id_rol)
        ON UPDATE CASCADE ON DELETE RESTRICT
);

-- Tabla de Lotes de Apiario (Agrupaciones de ~35-40 colmenas)
CREATE TABLE lotes_apiario (
    id_lote_apiario INT AUTO_INCREMENT PRIMARY KEY,
    codigo_sector VARCHAR(20) NOT NULL UNIQUE,
    zona_referencia VARCHAR(100) NOT NULL DEFAULT 'Santo Domingo',
    cantidad_colmenas INT NOT NULL CHECK (cantidad_colmenas > 0)
);

-- Tabla de Colmenas (Identificadas por número o color)
CREATE TABLE colmenas (
    id_colmena INT AUTO_INCREMENT PRIMARY KEY,
    codigo_colmena VARCHAR(20) NOT NULL UNIQUE,
    tipo_floracion_predominante VARCHAR(60) NOT NULL, -- Cítricos, Aguacate, Maracuyá, etc.
    estado_operativo ENUM('ACTIVA', 'EN_TRATAMIENTO', 'ENJAMBRADA', 'INACTIVA') DEFAULT 'ACTIVA',
    id_lote_apiario INT NOT NULL,
    CONSTRAINT fk_colmena_lote FOREIGN KEY (id_lote_apiario) REFERENCES lotes_apiario(id_lote_apiario)
        ON UPDATE CASCADE ON DELETE RESTRICT
);

-- Tabla de Historial de Abejas Reinas (Vida útil productiva de 1 a 2 años)
CREATE TABLE historial_reinas (
    id_reina INT AUTO_INCREMENT PRIMARY KEY,
    id_colmena INT NOT NULL,
    codigo_reina VARCHAR(25) NOT NULL UNIQUE,
    fecha_nacimiento DATE NOT NULL,
    fecha_introduccion DATE NOT NULL,
    fecha_reemplazo DATE NULL,
    estado_reina ENUM('ACTIVA', 'REEMPLAZADA', 'SACRIFICADA') DEFAULT 'ACTIVA',
    observaciones VARCHAR(255),
    CONSTRAINT fk_reina_colmena FOREIGN KEY (id_colmena) REFERENCES colmenas(id_colmena)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT chk_fechas_reina CHECK (fecha_introduccion >= fecha_nacimiento)
);

-- Tabla de Mantenimiento y Sanidad de Colmenas (Control de Varroa, láminas, etc.)
CREATE TABLE mantenimientos_colmena (
    id_mantenimiento INT AUTO_INCREMENT PRIMARY KEY,
    id_colmena INT NOT NULL,
    id_usuario INT NOT NULL,
    fecha_actividad DATE NOT NULL,
    tipo_actividad ENUM('CONTROL_VARROA', 'CAMBIO_LAMINAS_CERA', 'CAMBIO_CAJON_SHALOM', 'CONTROL_ENJAMBRAZON') NOT NULL,
    tratamiento_aplicado VARCHAR(150) NOT NULL,
    observaciones VARCHAR(255),
    CONSTRAINT fk_mant_colmena FOREIGN KEY (id_colmena) REFERENCES colmenas(id_colmena),
    CONSTRAINT fk_mant_usuario FOREIGN KEY (id_usuario) REFERENCES usuarios(id_usuario)
);

-- Tabla de Cosechas de Miel Cruda (Pesada en Kilogramos y almacenada en tachos de 20L)
CREATE TABLE cosechas (
    id_cosecha INT AUTO_INCREMENT PRIMARY KEY,
    codigo_cosecha VARCHAR(25) NOT NULL UNIQUE,
    id_lote_apiario INT NOT NULL,
    id_usuario_campo INT NOT NULL,
    fecha_cosecha DATE NOT NULL,
    peso_kilos_bruto DECIMAL(10,2) NOT NULL CHECK (peso_kilos_bruto > 0),
    litros_disponibles DECIMAL(10,2) NOT NULL CHECK (litros_disponibles >= 0), -- Conversión aprox: 1 kg miel ≈ 0.71 L
    tachos_20l_usados INT NOT NULL CHECK (tachos_20l_usados >= 1),
    tipo_floracion VARCHAR(60) NOT NULL,
    estado_filtrado ENUM('PENDIENTE', 'FILTRADA_Y_CERNIDA') DEFAULT 'FILTRADA_Y_CERNIDA',
    CONSTRAINT fk_cosecha_apiario FOREIGN KEY (id_lote_apiario) REFERENCES lotes_apiario(id_lote_apiario),
    CONSTRAINT fk_cosecha_usuario FOREIGN KEY (id_usuario_campo) REFERENCES usuarios(id_usuario)
);

-- Tabla de Presentaciones Comerciales de Miel (132ml, 250ml, 500ml, 1000ml)
CREATE TABLE presentaciones_miel (
    id_presentacion INT AUTO_INCREMENT PRIMARY KEY,
    nombre_presentacion VARCHAR(80) NOT NULL UNIQUE,
    capacidad_ml INT NOT NULL CHECK (capacidad_ml > 0),
    tipo_envase ENUM('VIDRIO', 'PLASTICO') NOT NULL,
    costo_produccion DECIMAL(10,2) NOT NULL CHECK (costo_produccion > 0),
    precio_minorista DECIMAL(10,2) NOT NULL CHECK (precio_minorista > 0),
    precio_mayorista DECIMAL(10,2) NOT NULL CHECK (precio_mayorista > 0),
    CONSTRAINT chk_precios_validos CHECK (precio_minorista >= precio_mayorista AND precio_mayorista > costo_produccion)
);

-- Tabla de Lotes de Envasado (Trazabilidad + Regla Sanitaria de 3 años de caducidad)
CREATE TABLE lotes_envasado (
    id_lote_envasado INT AUTO_INCREMENT PRIMARY KEY,
    codigo_lote_sanitario VARCHAR(30) NOT NULL UNIQUE,
    id_cosecha INT NOT NULL,
    id_presentacion INT NOT NULL,
    id_usuario_envasado INT NOT NULL,
    fecha_envasado DATE NOT NULL,
    fecha_caducidad DATE NOT NULL, -- Se calculará automáticamente a +3 años por Trigger
    envases_desinfectados BOOLEAN NOT NULL DEFAULT TRUE,
    cantidad_envasada INT NOT NULL CHECK (cantidad_envasada > 0),
    stock_actual INT NOT NULL CHECK (stock_actual >= 0),
    CONSTRAINT fk_lote_cosecha FOREIGN KEY (id_cosecha) REFERENCES cosechas(id_cosecha),
    CONSTRAINT fk_lote_presentacion FOREIGN KEY (id_presentacion) REFERENCES presentaciones_miel(id_presentacion),
    CONSTRAINT fk_lote_usuario FOREIGN KEY (id_usuario_envasado) REFERENCES usuarios(id_usuario),
    CONSTRAINT chk_stock_lote CHECK (stock_actual <= cantidad_envasada)
);

-- Tabla de Clientes (Actores Externos: Mayoristas Supermercados y Minoristas Local)
CREATE TABLE clientes (
    id_cliente INT AUTO_INCREMENT PRIMARY KEY,
    identificacion VARCHAR(20) NOT NULL UNIQUE,
    nombre_razon_social VARCHAR(120) NOT NULL,
    tipo_cliente ENUM('MAYORISTA_SUPERMERCADO', 'MINORISTA_LOCAL') NOT NULL,
    telefono VARCHAR(20),
    direccion VARCHAR(150)
);

-- Tabla de Pedidos / Ventas
CREATE TABLE pedidos_ventas (
    id_pedido INT AUTO_INCREMENT PRIMARY KEY,
    numero_factura VARCHAR(25) NOT NULL UNIQUE,
    id_cliente INT NOT NULL,
    id_usuario_despacho INT NOT NULL,
    fecha_pedido DATETIME DEFAULT CURRENT_TIMESTAMP,
    canal_despacho ENUM('LOCAL_PARQUE_CENTRAL', 'ENTREGA_SUPERMERCADO') NOT NULL,
    estado_pedido ENUM('PENDIENTE', 'DESPACHADO', 'ENTREGADO') DEFAULT 'ENTREGADO',
    total_venta DECIMAL(10,2) DEFAULT 0.00 CHECK (total_venta >= 0),
    CONSTRAINT fk_pedido_cliente FOREIGN KEY (id_cliente) REFERENCES clientes(id_cliente),
    CONSTRAINT fk_pedido_usuario FOREIGN KEY (id_usuario_despacho) REFERENCES usuarios(id_usuario)
);

-- Tabla Detalle de Pedidos (Conecta el pedido con el Lote específico para Trazabilidad)
CREATE TABLE detalle_pedidos (
    id_detalle INT AUTO_INCREMENT PRIMARY KEY,
    id_pedido INT NOT NULL,
    id_lote_envasado INT NOT NULL,
    cantidad_unidades INT NOT NULL CHECK (cantidad_unidades > 0),
    precio_unitario_aplicado DECIMAL(10,2) NOT NULL CHECK (precio_unitario_aplicado > 0),
    subtotal DECIMAL(10,2) NOT NULL CHECK (subtotal > 0),
    CONSTRAINT fk_detalle_pedido FOREIGN KEY (id_pedido) REFERENCES pedidos_ventas(id_pedido) ON DELETE CASCADE,
    CONSTRAINT fk_detalle_lote FOREIGN KEY (id_lote_envasado) REFERENCES lotes_envasado(id_lote_envasado)
);

-- ============================================================================
-- 2. FUNCIONES ALMACENADAS
-- ============================================================================

DELIMITER //

-- Función 1: Convertir Kilogramos de miel cruda cosechada a Litros (Densidad miel ≈ 1.41 kg/L)
CREATE FUNCTION fn_kilos_a_litros(p_kilos DECIMAL(10,2)) 
RETURNS DECIMAL(10,2)
DETERMINISTIC
BEGIN
    RETURN ROUND(p_kilos / 1.41, 2);
END //

-- Función 2: Calcular meses restantes de vida útil productiva de una abeja reina (Máximo 24 meses/2 años)
CREATE FUNCTION fn_meses_vida_util_reina(p_fecha_nacimiento DATE) 
RETURNS INT
DETERMINISTIC
BEGIN
    DECLARE v_meses_transcurridos INT;
    SET v_meses_transcurridos = TIMESTAMPDIFF(MONTH, p_fecha_nacimiento, CURDATE());
    IF (24 - v_meses_transcurridos) < 0 THEN
        RETURN 0;
    ELSE
        RETURN (24 - v_meses_transcurridos);
    END IF;
END //

DELIMITER ;

-- ============================================================================
-- 3. DISPARADORES (TRIGGERS) - AUTOMATIZACIÓN Y REGLAS DE NEGOCIO
-- ============================================================================

DELIMITER //

-- Trigger 1: Aplicar automáticamente la regla sanitaria de 3 AÑOS de caducidad al envasar
CREATE TRIGGER trg_calcular_caducidad_sanitaria
BEFORE INSERT ON lotes_envasado
FOR EACH ROW
BEGIN
    SET NEW.fecha_caducidad = DATE_ADD(NEW.fecha_envasado, INTERVAL 3 YEAR);
    SET NEW.stock_actual = NEW.cantidad_envasada;
END //

-- Trigger 2: Descontar litros de la cosecha cuando se envasa un nuevo lote
CREATE TRIGGER trg_descontar_miel_cosecha
AFTER INSERT ON lotes_envasado
FOR EACH ROW
BEGIN
    DECLARE v_capacidad_ml INT;
    DECLARE v_litros_requeridos DECIMAL(10,2);
    
    SELECT capacidad_ml INTO v_capacidad_ml 
    FROM presentaciones_miel 
    WHERE id_presentacion = NEW.id_presentacion;
    
    SET v_litros_requeridos = (v_capacidad_ml * NEW.cantidad_envasada) / 1000.0;
    
    UPDATE cosechas 
    SET litros_disponibles = litros_disponibles - v_litros_requeridos
    WHERE id_cosecha = NEW.id_cosecha;
END //

-- Trigger 3: Validar stock antes de vender y descontar automáticamente tras la venta
CREATE TRIGGER trg_validar_stock_antes_venta
BEFORE INSERT ON detalle_pedidos
FOR EACH ROW
BEGIN
    DECLARE v_stock_disponible INT;
    SELECT stock_actual INTO v_stock_disponible 
    FROM lotes_envasado 
    WHERE id_lote_envasado = NEW.id_lote_envasado;
    
    IF v_stock_disponible < NEW.cantidad_unidades THEN
        SIGNAL SQLSTATE '45000' 
        SET MESSAGE_TEXT = 'ERROR DE INVENTARIO: Stock insuficiente en el lote seleccionado.';
    END IF;
    
    SET NEW.subtotal = NEW.cantidad_unidades * NEW.precio_unitario_aplicado;
END //

CREATE TRIGGER trg_actualizar_stock_y_total_venta
AFTER INSERT ON detalle_pedidos
FOR EACH ROW
BEGIN
    -- Descuenta el inventario del lote
    UPDATE lotes_envasado 
    SET stock_actual = stock_actual - NEW.cantidad_unidades
    WHERE id_lote_envasado = NEW.id_lote_envasado;
    
    -- Actualiza el total de la factura
    UPDATE pedidos_ventas 
    SET total_venta = total_venta + NEW.subtotal
    WHERE id_pedido = NEW.id_pedido;
END //

DELIMITER ;

-- ============================================================================
-- 4. PROCEDIMIENTOS ALMACENADOS 
-- ============================================================================

DELIMITER //

-- Procedimiento 1: Registrar usuario con encriptación SHA2 y AES_ENCRYPT
CREATE PROCEDURE sp_registrar_usuario_seguro(
    IN p_nombres VARCHAR(100),
    IN p_login VARCHAR(50),
    IN p_clave_plana VARCHAR(50),
    IN p_telefono VARCHAR(20),
    IN p_id_rol INT
)
BEGIN
    INSERT INTO usuarios (nombres, usuario_login, clave_hash, telefono_encriptado, id_rol)
    VALUES (
        p_nombres,
        p_login,
        SHA2(p_clave_plana, 256),
        AES_ENCRYPT(p_telefono, 'ClaveSecretaLaPerla2026'),
        p_id_rol
    );
END //

-- Procedimiento 2: Registrar Cosecha calculando automáticamente litros disponibles
CREATE PROCEDURE sp_registrar_cosecha(
    IN p_codigo VARCHAR(25),
    IN p_id_apiario INT,
    IN p_id_usuario INT,
    IN p_fecha DATE,
    IN p_kilos DECIMAL(10,2),
    IN p_tachos INT,
    IN p_floracion VARCHAR(60)
)
BEGIN
    DECLARE v_litros DECIMAL(10,2);
    SET v_litros = fn_kilos_a_litros(p_kilos);
    
    INSERT INTO cosechas (codigo_cosecha, id_lote_apiario, id_usuario_campo, fecha_cosecha, peso_kilos_bruto, litros_disponibles, tachos_20l_usados, tipo_floracion)
    VALUES (p_codigo, p_id_apiario, p_id_usuario, p_fecha, p_kilos, v_litros, p_tachos, p_floracion);
END //

-- Procedimiento 3: Consultar Trazabilidad Completa de un Lote de Miel
CREATE PROCEDURE sp_consultar_trazabilidad_lote(IN p_codigo_lote VARCHAR(30))
BEGIN
    SELECT 
        le.codigo_lote_sanitario AS 'Lote_Sanitario',
        pm.nombre_presentacion AS 'Presentacion',
        le.fecha_envasado AS 'Fecha_Envasado',
        le.fecha_caducidad AS 'Caducidad_Legal_3_Anios',
        le.stock_actual AS 'Frascos_Disponibles',
        c.codigo_cosecha AS 'Cosecha_Origen',
        c.fecha_cosecha AS 'Fecha_Extraccion',
        c.tipo_floracion AS 'Floracion',
        la.codigo_sector AS 'Sector_Apiario',
        u.nombres AS 'Responsable_Envasado'
    FROM lotes_envasado le
    INNER JOIN presentaciones_miel pm ON le.id_presentacion = pm.id_presentacion
    INNER JOIN cosechas c ON le.id_cosecha = c.id_cosecha
    INNER JOIN lotes_apiario la ON c.id_lote_apiario = la.id_lote_apiario
    INNER JOIN usuarios u ON le.id_usuario_envasado = u.id_usuario
    WHERE le.codigo_lote_sanitario = p_codigo_lote;
END //

DELIMITER ;

-- ============================================================================
-- 5. INSERCIÓN DE DATOS REALES (BASADOS EN LA ENCUESTA A COLMENARES LA PERLA)
-- ============================================================================

-- Roles basados en el levantamiento de actores (5 integrantes, 3 áreas)
INSERT INTO roles (nombre_rol, descripcion) VALUES
('Campo y Cosecha', 'Manejo de apiarios, revisión de colmenas, reinas y extracción de miel (2 personas)'),
('Inventario y Costos', 'Control de existencias, formulación y costos de producción (1 persona - Ing. Alimentos)'),
('Elaboracion y Envasado', 'Filtrado, desinfección de envases y envasado comercial (2 personas)');

-- Usuarios reales del emprendimiento familiar (con contraseñas encriptadas)
CALL sp_registrar_usuario_seguro('Carlos Mendoza (Padre)', 'cmendoza', 'Campo2026*', '0991234561', 1);
CALL sp_registrar_usuario_seguro('Valeria Mendoza (Hija Campo)', 'vmendoza', 'Abejas2026*', '0991234562', 1);
CALL sp_registrar_usuario_seguro('Ing. Andrea Mendoza (Costos)', 'amendoza', 'Costos2026*', '0991234563', 2);
CALL sp_registrar_usuario_seguro('Martha Gómez (Madre)', 'mgomez', 'Envasado2026*', '0991234564', 3);
CALL sp_registrar_usuario_seguro('Sofía Mendoza (Envasado)', 'smendoza', 'Planta2026*', '0991234565', 3);

-- Lotes de Apiario (~220 colmenas distribuidas en lotes de 35-40)
INSERT INTO lotes_apiario (codigo_sector, zona_referencia, cantidad_colmenas) VALUES
('API-SD-01', 'Sector Rural Santo Domingo Norte', 40),
('API-SD-02', 'Sector Rural Santo Domingo Sur', 38),
('API-PD-03', 'Zona Costa - Santo Domingo Este', 40),
('API-ES-04', 'Zona Costa - Santo Domingo Oeste', 35);

-- Colmenas identificadas por código y color
INSERT INTO colmenas (codigo_colmena, tipo_floracion_predominante, estado_operativo, id_lote_apiario) VALUES
('COL-001', 'Cítricos y Maracuyá', 'ACTIVA', 1),
('COL-002', 'Aguacate y Maderables', 'ACTIVA', 1),
('COL-003', 'Pitahaya y Cítricos', 'EN_TRATAMIENTO', 2),
('COL-004', 'Multifloral Costa', 'ACTIVA', 3);

-- Historial de Abejas Reinas (Vida útil 1-2 años)
INSERT INTO historial_reinas (id_colmena, codigo_reina, fecha_nacimiento, fecha_introduccion, estado_reina, observaciones) VALUES
(1, 'REINA-2025-A1', '2025-03-10', '2025-03-25', 'ACTIVA', 'Reina joven con excelente postura en cámara de cría'),
(2, 'REINA-2024-B2', '2024-11-15', '2024-12-01', 'ACTIVA', 'Próxima a cumplir 2 años, evaluar reemplazo en próximo corte'),
(3, 'REINA-2026-C3', '2026-01-20', '2026-02-05', 'ACTIVA', 'Reina nueva tras división de colmena');

-- Mantenimientos y Sanidad (Control de Varroa y cajones Shalom)
INSERT INTO mantenimientos_colmena (id_colmena, id_usuario, fecha_actividad, tipo_actividad, tratamiento_aplicado, observaciones) VALUES
(3, 2, '2026-10-15', 'CONTROL_VARROA', 'Ácido Oxálico Orgánico (2 dosis)', 'Control preventivo de ácaro varroa sin contaminar alzas'),
(1, 1, '2026-10-20', 'CAMBIO_LAMINAS_CERA', '6 Láminas estampadas nuevas en alza Shalom', 'Preparación para temporada alta de floración');

-- Cosechas de Miel Cruda (Pesadas en Kilos, almacenadas en tachos de 20L)
CALL sp_registrar_cosecha('COS-2026-001', 1, 2, '2026-11-05', 141.00, 5, 'Cítricos y Maracuyá'); -- 141 kg = 100.00 Litros
CALL sp_registrar_cosecha('COS-2026-002', 2, 1, '2026-11-12', 211.50, 8, 'Aguacate y Maderables'); -- 211.5 kg = 150.00 Litros

-- Presentaciones Comerciales de Miel (132ml, 250ml, 500ml, 1000ml)
INSERT INTO presentaciones_miel (nombre_presentacion, capacidad_ml, tipo_envase, costo_produccion, precio_minorista, precio_mayorista) VALUES
('Miel Pura Frasco 132 ml', 132, 'VIDRIO', 1.80, 3.50, 2.75),
('Miel Pura Frasco 250 ml', 250, 'VIDRIO', 3.10, 6.00, 4.80),
('Miel Pura Frasco 500 ml', 500, 'VIDRIO', 5.50, 10.50, 8.50),
('Miel Pura Envase 1 Litro (1000 ml)', 1000, 'PLASTICO', 9.80, 18.00, 15.00);

-- Lotes de Envasado (El trigger calcula caducidad +3 años y descuenta litros de cosecha)
INSERT INTO lotes_envasado (codigo_lote_sanitario, id_cosecha, id_presentacion, id_usuario_envasado, fecha_envasado, envases_desinfectados, cantidad_envasada, stock_actual) VALUES
('LOT-LP-261101', 1, 3, 4, '2026-11-08', TRUE, 80, 80),  -- 80 frascos de 500ml = 40 Litros descontados de COS-2026-001
('LOT-LP-261102', 1, 2, 5, '2026-11-09', TRUE, 100, 100), -- 100 frascos de 250ml = 25 Litros descontados de COS-2026-001
('LOT-LP-261103', 2, 4, 4, '2026-11-15', TRUE, 60, 60);  -- 60 envases de 1000ml = 60 Litros descontados de COS-2026-002

-- Clientes (Mayoristas Supermercados y Minoristas Local)
INSERT INTO clientes (identificacion, nombre_razon_social, tipo_cliente, telefono, direccion) VALUES
('1790016919001', 'Supermercados Akí - Sucursal Santo Domingo', 'MAYORISTA_SUPERMERCADO', '022750400', 'Av. Quito y Tsáchila, Santo Domingo'),
('2300458912001', 'Comisariato El Ahorro Santo Domingo', 'MAYORISTA_SUPERMERCADO', '022741122', 'Av. Chone Km 2'),
('2300894512', 'Juan Carlos Pérez (Cliente Local)', 'MINORISTA_LOCAL', '0987451230', 'Parque Central Santo Domingo');

-- Pedidos y Ventas (El trigger descuenta stock del lote y suma el total de factura)
INSERT INTO pedidos_ventas (numero_factura, id_cliente, id_usuario_despacho, canal_despacho, estado_pedido) VALUES
('FAC-001-000145', 1, 3, 'ENTREGA_SUPERMERCADO', 'ENTREGADO'),
('FAC-001-000146', 3, 4, 'LOCAL_PARQUE_CENTRAL', 'ENTREGADO');

INSERT INTO detalle_pedidos (id_pedido, id_lote_envasado, cantidad_unidades, precio_unitario_aplicado, subtotal) VALUES
(1, 1, 30, 8.50, 0), -- 30 frascos de 500ml a precio mayorista ($8.50) para Supermercado
(1, 2, 40, 4.80, 0), -- 40 frascos de 250ml a precio mayorista ($4.80) para Supermercado
(2, 3, 2, 18.00, 0); -- 2 envases de 1 Litro a precio minorista ($18.00) en Local Parque Central

-- ============================================================================
-- 6. VISTAS IMPORTANTES DEL PROYECTO INTEGRADOR 
-- ============================================================================

-- Vista 1: Inventario Actualizado con Alerta de Caducidad Sanitaria (3 años)
CREATE VIEW vw_inventario_lotes_activos AS
SELECT 
    le.codigo_lote_sanitario AS Lote_Sanitario,
    pm.nombre_presentacion AS Producto,
    pm.tipo_envase AS Envase,
    c.tipo_floracion AS Floracion_Origen,
    le.fecha_envasado AS Fecha_Envasado,
    le.fecha_caducidad AS Fecha_Caducidad,
    DATEDIFF(le.fecha_caducidad, CURDATE()) AS Dias_Para_Vencer,
    le.stock_actual AS Unidades_Disponibles,
    (le.stock_actual * pm.precio_mayorista) AS Valoracion_Mayorista_USD
FROM lotes_envasado le
INNER JOIN presentaciones_miel pm ON le.id_presentacion = pm.id_presentacion
INNER JOIN cosechas c ON le.id_cosecha = c.id_cosecha
WHERE le.stock_actual > 0;

-- Vista 2: Control de Rendimiento y Vida Útil de Abejas Reinas por Colmena
CREATE VIEW vw_estado_abejas_reinas AS
SELECT 
    la.codigo_sector AS Sector_Apiario,
    col.codigo_colmena AS Colmena,
    hr.codigo_reina AS Codigo_Reina,
    hr.fecha_nacimiento AS Nacimiento_Reina,
    fn_meses_vida_util_reina(hr.fecha_nacimiento) AS Meses_Productivos_Restantes,
    CASE 
        WHEN fn_meses_vida_util_reina(hr.fecha_nacimiento) <= 4 THEN 'URGENTE: PROGRAMAR REEMPLAZO'
        WHEN fn_meses_vida_util_reina(hr.fecha_nacimiento) <= 10 THEN 'EN OBSERVACIÓN'
        ELSE 'ÓPTIMO RENDIMIENTO'
    END AS Alerta_Reina
FROM historial_reinas hr
INNER JOIN colmenas col ON hr.id_colmena = col.id_colmena
INNER JOIN lotes_apiario la ON col.id_lote_apiario = la.id_lote_apiario
WHERE hr.estado_reina = 'ACTIVA';

-- Vista 3: Balance de Materia Prima (Miel Cruda en Kilos vs Litros Disponibles en Tachos)
CREATE VIEW vw_balance_cosechas_materia_prima AS
SELECT 
    c.codigo_cosecha AS Codigo_Cosecha,
    la.codigo_sector AS Apiario,
    c.fecha_cosecha AS Fecha_Corte,
    c.peso_kilos_bruto AS Kilos_Cosechados,
    fn_kilos_a_litros(c.peso_kilos_bruto) AS Litros_Iniciales,
    c.litros_disponibles AS Litros_Sin_Envasar,
    (fn_kilos_a_litros(c.peso_kilos_bruto) - c.litros_disponibles) AS Litros_Ya_Envasados,
    c.tachos_20l_usados AS Tachos_Almacenamiento
FROM cosechas c
INNER JOIN lotes_apiario la ON c.id_lote_apiario = la.id_lote_apiario;

-- Vista 4: Reporte de Ventas por Canal (Mayorista Supermercados vs Minorista Local)
CREATE VIEW vw_reporte_ventas_canales AS
SELECT 
    pv.numero_factura AS Factura,
    pv.fecha_pedido AS Fecha,
    cl.nombre_razon_social AS Cliente,
    cl.tipo_cliente AS Tipo_Cliente,
    pv.canal_despacho AS Canal_Despacho,
    pm.nombre_presentacion AS Producto,
    le.codigo_lote_sanitario AS Lote_Entregado,
    dp.cantidad_unidades AS Cantidad,
    dp.precio_unitario_aplicado AS Precio_Unitario,
    dp.subtotal AS Subtotal_USD
FROM pedidos_ventas pv
INNER JOIN clientes cl ON pv.id_cliente = cl.id_cliente
INNER JOIN detalle_pedidos dp ON pv.id_pedido = dp.id_pedido
INNER JOIN lotes_envasado le ON dp.id_lote_envasado = le.id_lote_envasado
INNER JOIN presentaciones_miel pm ON le.id_presentacion = pm.id_presentacion;

-- ============================================================================
-- 7. SEGURIDAD, ROLES Y USUARIOS DE BASE DE DATOS (DCL - GRANT / REVOKE)
-- ============================================================================

-- Creación de Roles en el Servidor MySQL
CREATE ROLE IF NOT EXISTS 'rol_campo_cosecha', 'rol_inventario_costos', 'rol_elaboracion_envasado';

-- Permisos Rol 1: Campo y Cosecha (Colmenas, reinas, mantenimientos y cosechas)
GRANT SELECT, INSERT, UPDATE ON db_colmenares_la_perla.lotes_apiario TO 'rol_campo_cosecha';
GRANT SELECT, INSERT, UPDATE ON db_colmenares_la_perla.colmenas TO 'rol_campo_cosecha';
GRANT SELECT, INSERT, UPDATE ON db_colmenares_la_perla.historial_reinas TO 'rol_campo_cosecha';
GRANT SELECT, INSERT, UPDATE ON db_colmenares_la_perla.mantenimientos_colmena TO 'rol_campo_cosecha';
GRANT SELECT, INSERT ON db_colmenares_la_perla.cosechas TO 'rol_campo_cosecha';
GRANT EXECUTE ON PROCEDURE db_colmenares_la_perla.sp_registrar_cosecha TO 'rol_campo_cosecha';
GRANT SELECT ON db_colmenares_la_perla.vw_estado_abejas_reinas TO 'rol_campo_cosecha';

-- Permisos Rol 2: Inventario y Costos (Acceso total a costos, inventario, ventas y auditoría)
GRANT SELECT, INSERT, UPDATE ON db_colmenares_la_perla.* TO 'rol_inventario_costos';
GRANT EXECUTE ON db_colmenares_la_perla.* TO 'rol_inventario_costos';

-- Permisos Rol 3: Elaboración y Envasado (Lectura de cosechas, gestión de lotes envasados y despachos)
GRANT SELECT ON db_colmenares_la_perla.cosechas TO 'rol_elaboracion_envasado';
GRANT SELECT ON db_colmenares_la_perla.presentaciones_miel TO 'rol_elaboracion_envasado';
GRANT SELECT, INSERT, UPDATE ON db_colmenares_la_perla.lotes_envasado TO 'rol_elaboracion_envasado';
GRANT SELECT, INSERT ON db_colmenares_la_perla.pedidos_ventas TO 'rol_elaboracion_envasado';
GRANT SELECT, INSERT ON db_colmenares_la_perla.detalle_pedidos TO 'rol_elaboracion_envasado';
GRANT SELECT ON db_colmenares_la_perla.vw_inventario_lotes_activos TO 'rol_elaboracion_envasado';

-- Creación de usuarios físicos de conexión para la app C# y asignación de roles
CREATE USER IF NOT EXISTS 'usr_campo'@'localhost' IDENTIFIED BY 'CampoSecure#2026';
CREATE USER IF NOT EXISTS 'usr_inventario'@'localhost' IDENTIFIED BY 'InvCostos#2026';
CREATE USER IF NOT EXISTS 'usr_envasado'@'localhost' IDENTIFIED BY 'Envasado#2026';

GRANT 'rol_campo_cosecha' TO 'usr_campo'@'localhost';
GRANT 'rol_inventario_costos' TO 'usr_inventario'@'localhost';
GRANT 'rol_elaboracion_envasado' TO 'usr_envasado'@'localhost';

SET DEFAULT ROLE ALL TO 'usr_campo'@'localhost', 'usr_inventario'@'localhost', 'usr_envasado'@'localhost';
FLUSH PRIVILEGES;

-- ----------------------------------------------------------------------------
-- 1. Código corto de rol (se usa en el Tag de los controles: "CAMPO,INVENTARIO")
-- ----------------------------------------------------------------------------
SET @existe_columna := (
    SELECT COUNT(*) FROM information_schema.COLUMNS
    WHERE TABLE_SCHEMA = 'db_colmenares_la_perla'
      AND TABLE_NAME = 'roles'
      AND COLUMN_NAME = 'codigo_rol');

SET @sentencia := IF(@existe_columna = 0,
    'ALTER TABLE roles ADD COLUMN codigo_rol VARCHAR(20) NULL UNIQUE AFTER nombre_rol',
    'SELECT ''La columna codigo_rol ya existe'' AS aviso');
PREPARE ejecutar FROM @sentencia;
EXECUTE ejecutar;
DEALLOCATE PREPARE ejecutar;

UPDATE roles SET codigo_rol = 'CAMPO'      WHERE nombre_rol = 'Campo y Cosecha';
UPDATE roles SET codigo_rol = 'INVENTARIO' WHERE nombre_rol = 'Inventario y Costos';
UPDATE roles SET codigo_rol = 'ENVASADO'   WHERE nombre_rol = 'Elaboracion y Envasado';

-- ----------------------------------------------------------------------------
-- 2. Registro de accesos denegados (el archivo Logs/accesos_denegados.log
--    guarda lo mismo en el equipo donde corre la aplicación)
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS registro_accesos_denegados (
    id_registro   INT AUTO_INCREMENT PRIMARY KEY,
    fecha_evento  DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    usuario_login VARCHAR(50)  NULL,
    codigo_rol    VARCHAR(20)  NULL,
    recurso       VARCHAR(120) NOT NULL,
    detalle       VARCHAR(255) NULL,
    equipo        VARCHAR(60)  NULL,
    INDEX idx_registro_fecha (fecha_evento)
);

-- ----------------------------------------------------------------------------
-- 3. Evidencia: usuarios y roles de prueba (ya cargados por PI_Colmenares_BD.sql)
--    Claves de prueba: cmendoza/Campo2026*, vmendoza/Abejas2026*,
--    amendoza/Costos2026*, mgomez/Envasado2026*, smendoza/Planta2026*
-- ----------------------------------------------------------------------------
SELECT u.usuario_login, u.nombres, r.nombre_rol, r.codigo_rol, u.estado
FROM usuarios u
INNER JOIN roles r ON r.id_rol = u.id_rol
ORDER BY r.id_rol, u.usuario_login;

-- Para revisar los intentos denegados después de probar la aplicación:
-- SELECT * FROM registro_accesos_denegados ORDER BY id_registro DESC;

-- ============================================================================
-- 8. CONSULTAS DE VERIFICACIÓN (EJECUTAR PARA DEMOSTRAR FUNCIONAMIENTO)
-- ============================================================================
SELECT * FROM vw_inventario_lotes_activos;
SELECT * FROM vw_estado_abejas_reinas;
SELECT * FROM vw_balance_cosechas_materia_prima;
SELECT * FROM vw_reporte_ventas_canales;
CALL sp_consultar_trazabilidad_lote('LOT-LP-261101');