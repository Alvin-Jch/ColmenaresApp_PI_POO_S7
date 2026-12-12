# ColmenaresApp_PI

Aplicación de escritorio (Windows Forms) del proyecto integrador **Colmenares La Perla**, un emprendimiento familiar de producción de miel.
El sistema inicia sesión con los usuarios de la base de datos y
**personaliza el menú principal según el rol** de cada usuario. Incluye el CRUD de dos tablas: **lotes_apiario** y **colmenas**.

## Tecnologías

- C# con Windows Forms (.NET 10)
- Entity Framework Core 9 con Pomelo
- MySQL 
- Visual Studio Community

## Funcionamiento

1. El usuario inicia sesión en `FrmLogin`. Las contraseñas se guardan con SHA2-256 en la tabla `usuarios`.
2. Al autenticarse, el usuario y su rol quedan guardados en memoria (`SesionActual`).
3. `FrmPrincipal` recorre los controles del panel de módulos y revisa la etiqueta (`Tag`) de cada uno, por ejemplo `"CAMPO,INVENTARIO"`.
4. Si el rol del usuario no está en la etiqueta, el módulo se deshabilita (`Enabled = false`) y se pinta en gris. El evento queda registrado como acceso denegado.
5. El botón **Cerrar sesión** borra la sesión y regresa al login.

## Arquitectura

El proyecto está separado en tres capas. El formulario nunca consulta la base de datos directamente.

| Capa | Carpeta | Responsabilidad |
|------|---------|-----------------|
| Datos | `Datos/` | Conexión a MySQL con Entity Framework. Entidades y repositorios (`LoteApiarioDatos`, `ColmenaDatos`). También guarda el registro de accesos denegados (`RegistroAccesos`). |
| Negocio | `Negocio/` | Reglas y validaciones (`LoteApiarioServicio`, `ColmenaServicio`), autenticación (`Autenticacion`), autorización (`IAutorizacion`, `Autorizacion`) y sesión activa (`SesionActual`). |
| Presentación | `Presentacion/` | Formularios: `FrmLogin`, `FrmPrincipal`, `FrmLotesApiario` y `FrmColmenas`. Solo muestran datos y llaman a los servicios. |

La autorización está centralizada en `Autorizacion.TieneAcceso`, para no repetir la lógica de roles en cada formulario.

## Roles y permisos

Los roles de la aplicación están en la tabla `roles`, con un código corto (`codigo_rol`) que se usa en las etiquetas de los controles. Los permisos salen de la sección *Seguridad, roles y usuarios* del script `PI_Colmenares_BD.sql`:

| Rol | `codigo_rol` | Usuarios de prueba | Lotes y Colmenas |
|-----|--------------|--------------------|------------------|
| Campo y Cosecha | `CAMPO` | cmendoza, vmendoza | Acceso (SELECT, INSERT, UPDATE) |
| Inventario y Costos | `INVENTARIO` | amendoza | Acceso (permisos sobre toda la base) |
| Elaboracion y Envasado | `ENVASADO` | mgomez, smendoza | **Sin acceso** |

### Por qué algunos usuarios no pueden entrar a Lotes y Colmenas

Los usuarios `mgomez` y `smendoza` pertenecen al rol *Elaboracion y Envasado*. y ese rol solo tiene permisos sobre las tablas `cosechas` (lectura), `presentaciones_miel` (lectura), `lotes_envasado`, `pedidos_ventas`,
`detalle_pedidos` y la vista `vw_inventario_lotes_activos`. **No tiene ningún permiso sobre `lotes_apiario` ni `colmenas`**, que son las tablas usadas en este proyecto.
Por eso, al iniciar sesión con esos usuarios, los botones **Lotes** y **Colmenas** aparecen deshabilitados.


## Registro de accesos denegados

Cada módulo bloqueado se guarda en dos lugares:

- Tabla `registro_accesos_denegados` de MySQL (fecha, usuario, rol, recurso, detalle y equipo).

Para consultarlo en la base:

```sql
SELECT * FROM registro_accesos_denegados ORDER BY id_registro DESC;
```

## Instalación

### 1. Base de datos

Ejecute los scripts en este orden desde MySQL Workbench o la consola:

1. `PI_Colmenares_BD_Nuevo.sql`.

### 2. Cadena de conexión

La cadena está en `Datos/ConexionBD.cs`. Cambie el usuario y la contraseña por los de su servidor local. Ese usuario necesita permisos `SELECT`, `INSERT`, `UPDATE` y `DELETE` sobre `db_colmenares_la_perla`.

### 3. Ejecución

1. Abra `ColmenaresApp_PI.slnx` en Visual Studio.
2. Restaure los paquetes NuGet y compile la solución.
3. Ejecute el proyecto.

## Usuarios de prueba de la aplicación

| Usuario | Contraseña | Rol |
|---------|------------|-----|
| cmendoza | Campo2026* | Campo y Cosecha |
| vmendoza | Abejas2026* | Campo y Cosecha |
| amendoza | Costos2026* | Inventario y Costos |
| mgomez | Envasado2026* | Elaboracion y Envasado |
| smendoza | Planta2026* | Elaboracion y Envasado |

## CRUD implementado

- **Lotes de apiario** (`lotes_apiario`): código de sector único, zona de referencia y cantidad de colmenas mayor que cero.
- **Colmenas** (`colmenas`): código único, tipo de floración predominante, estado operativo (ACTIVA, EN_TRATAMIENTO, ENJAMBRADA o INACTIVA) y lote al que pertenece.

Ambos formularios permiten buscar, registrar, editar y eliminar y no se puede eliminar un lote con colmenas asociadas.

Video de demostración: https://uniandeseduec-my.sharepoint.com/:v:/r/personal/alvinjc48_uniandes_edu_ec/_layouts/15/stream.aspx?id=%2Fpersonal%2Falvinjc48_uniandes_edu_ec%2FDocuments%2FPOO%20ll%2FDemostraci%C3%B3n%20de%20funcionamiento.mp4&nav=eyJyZWZlcnJhbEluZm8iOnsicmVmZXJyYWxBcHAiOiJPbmVEcml2ZUZvckJ1c2luZXNzIiwicmVmZXJyYWxBcHBQbGF0Zm9ybSI6IldlYiIsInJlZmVycmFsTW9kZSI6InZpZXciLCJyZWZlcnJhbFZpZXciOiJNeUZpbGVzTGlua0NvcHkifX0&share=cQqyq9r91zEdSbPa3AiCBoTfEgUDVBY0tiV7YhdRSE_J1odayQ