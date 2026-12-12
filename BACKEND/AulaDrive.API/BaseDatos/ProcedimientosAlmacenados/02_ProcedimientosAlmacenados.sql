USE AulaDriveBD;
GO

-- =============================================
-- MODULO: ACTIVIDADES
-- =============================================

-- 1. Registrar actividad ~ POST /api/Actividades
CREATE OR ALTER PROCEDURE sp_RegistrarActividad
    @CursoId INT,
    @MaestroId INT,
    @Titulo VARCHAR(150),
    @Instrucciones VARCHAR(MAX),
    @FechaLimite DATETIME2
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM Cursos C
        INNER JOIN Usuarios U ON C.MaestroResponsableId = U.UsuarioId
        INNER JOIN Roles R ON U.RolId = R.RolId
        WHERE C.CursoId = @CursoId
          AND C.Activo = 1
          AND C.MaestroResponsableId = @MaestroId
          AND U.Activo = 1
          AND R.Nombre = 'Maestro'
    )
        THROW 50030, 'El maestro no tiene acceso a este curso.', 1;

    IF @FechaLimite <= SYSDATETIME()
        THROW 50031, 'La fecha límite debe ser futura.', 1;

    INSERT INTO Actividades
        (CursoId, Titulo, Instrucciones, FechaLimite)
    VALUES
        (@CursoId, @Titulo, @Instrucciones, @FechaLimite);

    SELECT
        CAST(SCOPE_IDENTITY() AS INT) AS ActividadId,
        'Actividad registrada correctamente.' AS Mensaje;
END;
GO

-- 2. Consultar actividades por curso (MAESTRO) ~ GET /api/Actividades/curso/{cursoId}/maestro
CREATE OR ALTER PROCEDURE sp_ConsultarActividadesPorCurso
    @CursoId INT,
    @MaestroId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM Cursos C
        INNER JOIN Usuarios U ON C.MaestroResponsableId = U.UsuarioId
        INNER JOIN Roles R ON U.RolId = R.RolId
        WHERE C.CursoId = @CursoId
          AND C.MaestroResponsableId = @MaestroId
          AND U.Activo = 1
          AND R.Nombre = 'Maestro'
    )
        THROW 50032, 'El maestro no tiene acceso a este curso.', 1;

    SELECT
        ActividadId,
        CursoId,
        Titulo,
        Instrucciones,
        FechaPublicacion,
        FechaLimite,
        CASE
            WHEN Estado = 'Activa' AND FechaLimite <= SYSDATETIME() THEN 'Cerrada'
            ELSE Estado
        END AS EstadoEfectivo,
        Estado AS EstadoBD,
        FechaCreacion,
        FechaActualizacion
    FROM Actividades
    WHERE CursoId = @CursoId
    ORDER BY FechaPublicacion DESC;
END;
GO

-- 3. Consultar actividades por curso (ALUMNO) ~ GET /api/Actividades/curso/{cursoId}/alumno
CREATE OR ALTER PROCEDURE sp_ConsultarActividadesAlumnoPorCurso
    @CursoId INT,
    @AlumnoId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM Inscripciones I
        INNER JOIN Cursos C ON I.CursoId = C.CursoId
        INNER JOIN Usuarios U ON I.AlumnoId = U.UsuarioId
        INNER JOIN Roles R ON U.RolId = R.RolId
        WHERE I.CursoId = @CursoId
          AND I.AlumnoId = @AlumnoId
          AND I.Activa = 1
          AND C.Activo = 1
          AND U.Activo = 1
          AND R.Nombre = 'Alumno'
    )
        THROW 50036, 'El alumno no tiene inscripción activa en este curso.', 1;

    SELECT
        A.ActividadId,
        A.CursoId,
        A.Titulo,
        A.Instrucciones,
        A.FechaPublicacion,
        A.FechaLimite,
        CASE
            WHEN A.Estado = 'Activa' AND A.FechaLimite <= SYSDATETIME() THEN 'Cerrada'
            ELSE A.Estado
        END AS EstadoEfectivo,
        A.Estado AS EstadoBD,
        E.EntregaId,
        E.FechaEntrega,
        CAL.Calificacion
    FROM Actividades A
    LEFT JOIN Entregas E
        ON E.ActividadId = A.ActividadId
       AND E.AlumnoId = @AlumnoId
    LEFT JOIN Calificaciones CAL
        ON CAL.EntregaId = E.EntregaId
    WHERE A.CursoId = @CursoId
    ORDER BY A.FechaLimite ASC, A.FechaPublicacion DESC;
END;
GO

-- 4. Consultar actividad por ID (MAESTRO) ~ GET /api/Actividades/{actividadId}/maestro
CREATE OR ALTER PROCEDURE sp_ConsultarActividadPorId
    @ActividadId INT,
    @MaestroId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        A.ActividadId,
        A.CursoId,
        A.Titulo,
        A.Instrucciones,
        A.FechaPublicacion,
        A.FechaLimite,
        CASE
            WHEN A.Estado = 'Activa' AND A.FechaLimite <= SYSDATETIME() THEN 'Cerrada'
            ELSE A.Estado
        END AS EstadoEfectivo,
        A.Estado AS EstadoBD,
        A.FechaCreacion,
        A.FechaActualizacion
    FROM Actividades A
    INNER JOIN Cursos C ON A.CursoId = C.CursoId
    INNER JOIN Usuarios U ON C.MaestroResponsableId = U.UsuarioId
    INNER JOIN Roles R ON U.RolId = R.RolId
    WHERE A.ActividadId = @ActividadId
      AND C.MaestroResponsableId = @MaestroId
      AND U.Activo = 1
      AND R.Nombre = 'Maestro';
END;
GO

-- 5. Consultar actividad por ID (ALUMNO) ~ GET /api/Actividades/{actividadId}/alumno
CREATE OR ALTER PROCEDURE sp_ConsultarActividadAlumnoPorId
    @ActividadId INT,
    @AlumnoId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        A.ActividadId,
        A.CursoId,
        C.Nombre AS NombreCurso,
        A.Titulo,
        A.Instrucciones,
        A.FechaPublicacion,
        A.FechaLimite,
        CASE
            WHEN A.Estado = 'Activa' AND A.FechaLimite <= SYSDATETIME() THEN 'Cerrada'
            ELSE A.Estado
        END AS EstadoEfectivo,
        A.Estado AS EstadoBD
    FROM Actividades A
    INNER JOIN Cursos C ON A.CursoId = C.CursoId
    INNER JOIN Inscripciones I ON I.CursoId = C.CursoId
    INNER JOIN Usuarios U ON I.AlumnoId = U.UsuarioId
    INNER JOIN Roles R ON U.RolId = R.RolId
    WHERE A.ActividadId = @ActividadId
      AND I.AlumnoId = @AlumnoId
      AND I.Activa = 1
      AND C.Activo = 1
      AND U.Activo = 1
      AND R.Nombre = 'Alumno';
END;
GO

-- 6. Actualizar actividad (ACTIVA Y NO VENCIDA) ~ PUT /api/Actividades/{actividadId}
CREATE OR ALTER PROCEDURE sp_ActualizarActividad
    @ActividadId INT,
    @MaestroId INT,
    @Titulo VARCHAR(150),
    @Instrucciones VARCHAR(MAX),
    @FechaLimite DATETIME2
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM Actividades A
        INNER JOIN Cursos C ON A.CursoId = C.CursoId
        INNER JOIN Usuarios U ON C.MaestroResponsableId = U.UsuarioId
        INNER JOIN Roles R ON U.RolId = R.RolId
        WHERE A.ActividadId = @ActividadId
          AND C.MaestroResponsableId = @MaestroId
          AND C.Activo = 1
          AND U.Activo = 1
          AND R.Nombre = 'Maestro'
          AND A.Estado = 'Activa'
          AND A.FechaLimite > SYSDATETIME()
    )
        THROW 50033, 'La actividad no existe, está cerrada, el curso está inactivo o no pertenece al maestro.', 1;

    IF @FechaLimite <= SYSDATETIME()
        THROW 50034, 'La fecha límite debe ser futura.', 1;

    UPDATE Actividades
    SET
        Titulo = @Titulo,
        Instrucciones = @Instrucciones,
        FechaLimite = @FechaLimite,
        FechaActualizacion = SYSDATETIME()
    WHERE ActividadId = @ActividadId;

    SELECT 'Actividad actualizada correctamente.' AS Mensaje;
END;
GO

-- 7. Reabrir actividad (EDICIÓN COMPLETA + NUEVA FECHA LÍMITE) ~ PUT /api/Actividades/{actividadId}/reabrir
CREATE OR ALTER PROCEDURE sp_ReabrirActividad
    @ActividadId INT,
    @MaestroId INT,
    @Titulo VARCHAR(150),
    @Instrucciones VARCHAR(MAX),
    @FechaLimiteNueva DATETIME2
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM Actividades A
        INNER JOIN Cursos C ON A.CursoId = C.CursoId
        INNER JOIN Usuarios U ON C.MaestroResponsableId = U.UsuarioId
        INNER JOIN Roles R ON U.RolId = R.RolId
        WHERE A.ActividadId = @ActividadId
          AND C.MaestroResponsableId = @MaestroId
          AND C.Activo = 1
          AND U.Activo = 1
          AND R.Nombre = 'Maestro'
    )
        THROW 50070, 'La actividad no existe, el curso está inactivo o no pertenece al maestro.', 1;

    IF NOT EXISTS (
        SELECT 1
        FROM Actividades
        WHERE ActividadId = @ActividadId
          AND Estado = 'Cerrada'
    )
        THROW 50071, 'Solo se pueden reabrir actividades que estén cerradas.', 1;

    IF @FechaLimiteNueva <= SYSDATETIME()
        THROW 50072, 'La nueva fecha límite debe ser futura.', 1;

    UPDATE Actividades
    SET
        Titulo = @Titulo,
        Instrucciones = @Instrucciones,
        FechaLimite = @FechaLimiteNueva,
        Estado = 'Activa',
        FechaActualizacion = SYSDATETIME()
    WHERE ActividadId = @ActividadId;

    SELECT 'Actividad reabierta y actualizada correctamente.' AS Mensaje;
END;
GO

-- 8. Cerrar actividad ~ PATCH /api/Actividades/{actividadId}/cerrar
CREATE OR ALTER PROCEDURE sp_CerrarActividad
    @ActividadId INT,
    @MaestroId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM Actividades A
        INNER JOIN Cursos C ON A.CursoId = C.CursoId
        WHERE A.ActividadId = @ActividadId
          AND C.MaestroResponsableId = @MaestroId
          AND A.Estado = 'Activa'
    )
        THROW 50035, 'La actividad no existe, ya está cerrada o no pertenece al maestro.', 1;

    UPDATE Actividades
    SET
        Estado = 'Cerrada',
        FechaActualizacion = SYSDATETIME()
    WHERE ActividadId = @ActividadId;

    SELECT 'Actividad cerrada correctamente.' AS Mensaje;
END;
GO

-- 9. Cerrar actividades vencidas ~ POST /api/Actividades/cerrar-vencidas
CREATE OR ALTER PROCEDURE sp_CerrarActividadesVencidas
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Ahora DATETIME2 = SYSDATETIME();

    UPDATE Actividades
    SET
        Estado = 'Cerrada',
        FechaActualizacion = @Ahora
    WHERE Estado = 'Activa'
      AND FechaLimite <= @Ahora;

    SELECT CAST(@@ROWCOUNT AS INT) AS ActividadesCerradas;
END;
GO

-- =============================================
-- MODULO: AUTH (INICIO DE SESION)
-- =============================================

-- 10. Obtener usuario para login ~ POST /api/Auth/login
CREATE OR ALTER PROCEDURE sp_ObtenerUsuarioParaLogin
    @Usuario VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        U.UsuarioId,
        U.Usuario,
        U.Nombre,
        U.ApellidoPaterno,
        U.ApellidoMaterno,
        U.ContrasenaHash,
        U.RolId,
        R.Nombre AS NombreRol,
        U.Activo
    FROM Usuarios U
    INNER JOIN Roles R ON U.RolId = R.RolId
    WHERE U.Usuario = @Usuario;
END;
GO

-- =============================================
-- MODULO: CALIFICACIONES
-- =============================================

-- 11. Registrar calificación ~ POST /api/Calificaciones
CREATE OR ALTER PROCEDURE sp_RegistrarCalificacion
    @EntregaId INT,
    @MaestroId INT,
    @Calificacion INT,
    @Observaciones VARCHAR(1000) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Calificacion < 0 OR @Calificacion > 100
        THROW 50050, 'La calificación debe ser un entero entre 0 y 100.', 1;

    IF NOT EXISTS (
        SELECT 1
        FROM Usuarios U
        INNER JOIN Roles R ON U.RolId = R.RolId
        WHERE U.UsuarioId = @MaestroId
          AND R.Nombre = 'Maestro'
          AND U.Activo = 1
    )
        THROW 50051, 'El maestro no existe o no está activo.', 1;

    IF NOT EXISTS (
        SELECT 1
        FROM Entregas E
        INNER JOIN Actividades A ON A.ActividadId = E.ActividadId
        INNER JOIN Cursos C ON C.CursoId = A.CursoId
        WHERE E.EntregaId = @EntregaId
          AND C.MaestroResponsableId = @MaestroId
    )
        THROW 50052, 'La entrega no existe o no pertenece a uno de tus cursos.', 1;

    IF EXISTS (
        SELECT 1
        FROM Calificaciones
        WHERE EntregaId = @EntregaId
    )
        THROW 50053, 'Esta entrega ya tiene una calificación registrada.', 1;

    INSERT INTO Calificaciones (
        EntregaId,
        MaestroId,
        Calificacion,
        Observaciones
    )
    VALUES (
        @EntregaId,
        @MaestroId,
        @Calificacion,
        @Observaciones
    );

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS CalificacionId;
END;
GO

-- 12. Consultar calificaciones de un curso (MAESTRO) ~ GET /api/Calificaciones/curso/{cursoId}
CREATE OR ALTER PROCEDURE sp_ConsultarCalificacionesPorCurso
    @CursoId INT,
    @MaestroId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM Cursos C
        INNER JOIN Usuarios U ON C.MaestroResponsableId = U.UsuarioId
        INNER JOIN Roles R ON U.RolId = R.RolId
        WHERE C.CursoId = @CursoId
          AND C.MaestroResponsableId = @MaestroId
          AND U.Activo = 1
          AND R.Nombre = 'Maestro'
    )
        THROW 50054, 'No tienes acceso a las calificaciones de este curso.', 1;

    SELECT
        CAL.CalificacionId,
        CAL.EntregaId,
        E.ActividadId,
        A.Titulo AS TituloActividad,
        E.AlumnoId,
        U.Usuario AS CodigoAlumno,
        U.Nombre,
        U.ApellidoPaterno,
        U.ApellidoMaterno,
        CAL.Calificacion,
        CAL.Observaciones,
        CAL.FechaCalificacion,
        CAL.FechaActualizacion
    FROM Calificaciones CAL
    INNER JOIN Entregas E ON E.EntregaId = CAL.EntregaId
    INNER JOIN Actividades A ON A.ActividadId = E.ActividadId
    INNER JOIN Usuarios U ON U.UsuarioId = E.AlumnoId
    WHERE A.CursoId = @CursoId
    ORDER BY CAL.FechaCalificacion DESC;
END;
GO

-- 13. Consultar calificación por ID (MAESTRO) ~ GET /api/Calificaciones/{calificacionId}
CREATE OR ALTER PROCEDURE sp_ConsultarCalificacionPorId
    @CalificacionId INT,
    @MaestroId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM Calificaciones CAL
        INNER JOIN Entregas E ON E.EntregaId = CAL.EntregaId
        INNER JOIN Actividades A ON A.ActividadId = E.ActividadId
        INNER JOIN Cursos C ON C.CursoId = A.CursoId
        INNER JOIN Usuarios U ON C.MaestroResponsableId = U.UsuarioId
        INNER JOIN Roles R ON U.RolId = R.RolId
        WHERE CAL.CalificacionId = @CalificacionId
          AND C.MaestroResponsableId = @MaestroId
          AND U.Activo = 1
          AND R.Nombre = 'Maestro'
    )
        THROW 50055, 'La calificación no existe o no tienes permiso para consultarla.', 1;

    SELECT
        CAL.CalificacionId,
        CAL.EntregaId,
        E.ActividadId,
        A.Titulo AS TituloActividad,
        E.AlumnoId,
        U.Usuario AS CodigoAlumno,
        U.Nombre,
        U.ApellidoPaterno,
        U.ApellidoMaterno,
        CAL.Calificacion,
        CAL.Observaciones,
        CAL.FechaCalificacion,
        CAL.FechaActualizacion
    FROM Calificaciones CAL
    INNER JOIN Entregas E ON E.EntregaId = CAL.EntregaId
    INNER JOIN Actividades A ON A.ActividadId = E.ActividadId
    INNER JOIN Usuarios U ON U.UsuarioId = E.AlumnoId
    WHERE CAL.CalificacionId = @CalificacionId;
END;
GO

-- 14. Actualizar calificación y guardar historial (MAESTRO) ~ PUT /api/Calificaciones/{calificacionId}
CREATE OR ALTER PROCEDURE sp_ActualizarCalificacion
    @CalificacionId INT,
    @MaestroId INT,
    @Calificacion INT,
    @Observaciones VARCHAR(1000) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @Calificacion < 0 OR @Calificacion > 100
        THROW 50056, 'La calificación debe ser un entero entre 0 y 100.', 1;

    IF NOT EXISTS (
        SELECT 1
        FROM Usuarios U
        INNER JOIN Roles R ON U.RolId = R.RolId
        WHERE U.UsuarioId = @MaestroId
          AND R.Nombre = 'Maestro'
          AND U.Activo = 1
    )
        THROW 50057, 'El maestro no existe o no está activo.', 1;

    IF NOT EXISTS (
        SELECT 1
        FROM Calificaciones CAL
        INNER JOIN Entregas E ON E.EntregaId = CAL.EntregaId
        INNER JOIN Actividades A ON A.ActividadId = E.ActividadId
        INNER JOIN Cursos C ON C.CursoId = A.CursoId
        WHERE CAL.CalificacionId = @CalificacionId
          AND C.MaestroResponsableId = @MaestroId
    )
        THROW 50058, 'La calificación no existe o no pertenece a uno de tus cursos.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO HistorialCalificaciones (
            CalificacionId,
            CalificacionAnterior,
            CalificacionNueva,
            ObservacionesAnteriores,
            ObservacionesNuevas,
            UsuarioModificacionId
        )
        SELECT
            CalificacionId,
            Calificacion,
            @Calificacion,
            Observaciones,
            @Observaciones,
            @MaestroId
        FROM Calificaciones
        WHERE CalificacionId = @CalificacionId;

        UPDATE Calificaciones
        SET
            Calificacion = @Calificacion,
            Observaciones = @Observaciones,
            FechaActualizacion = SYSDATETIME()
        WHERE CalificacionId = @CalificacionId;

        COMMIT TRANSACTION;

        SELECT 'Calificación actualizada e historial registrado correctamente.' AS Mensaje;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH;
END;
GO

-- 15. Consultar calificaciones de un alumno ~ GET /api/Calificaciones/alumno/{alumnoId}
CREATE OR ALTER PROCEDURE sp_ConsultarCalificacionesPorAlumno
    @AlumnoId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM Usuarios U
        INNER JOIN Roles R ON U.RolId = R.RolId
        WHERE U.UsuarioId = @AlumnoId
          AND R.Nombre = 'Alumno'
          AND U.Activo = 1
    )
        THROW 50059, 'El alumno no existe o no está activo.', 1;

    SELECT
        CAL.CalificacionId,
        E.EntregaId,
        A.ActividadId,
        A.Titulo AS TituloActividad,
        C.CursoId,
        C.Nombre AS NombreCurso,
        CAL.Calificacion,
        CAL.Observaciones,
        CAL.FechaCalificacion,
        CAL.FechaActualizacion
    FROM Calificaciones CAL
    INNER JOIN Entregas E ON E.EntregaId = CAL.EntregaId
    INNER JOIN Actividades A ON A.ActividadId = E.ActividadId
    INNER JOIN Cursos C ON C.CursoId = A.CursoId
    WHERE E.AlumnoId = @AlumnoId
    ORDER BY CAL.FechaCalificacion DESC;
END;
GO

-- 16. Consultar historial de calificaciones por entrega ~ GET /api/Calificaciones/entrega/{entregaId}/historial
CREATE OR ALTER PROCEDURE sp_ConsultarHistorialCalificacionesPorEntrega
    @EntregaId INT,
    @UsuarioId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM Entregas E
        INNER JOIN Actividades A ON A.ActividadId = E.ActividadId
        INNER JOIN Cursos C ON C.CursoId = A.CursoId
        WHERE E.EntregaId = @EntregaId
          AND (E.AlumnoId = @UsuarioId OR C.MaestroResponsableId = @UsuarioId)
    )
        THROW 50068, 'No tienes permiso para consultar el historial de esta entrega.', 1;

    SELECT
        HC.HistorialCalificacionId,
        HC.CalificacionId,
        E.EntregaId,
        A.ActividadId,
        A.Titulo AS TituloActividad,
        C.CursoId,
        C.Nombre AS NombreCurso,
        E.AlumnoId,
        HC.CalificacionAnterior,
        HC.CalificacionNueva,
        HC.ObservacionesAnteriores,
        HC.ObservacionesNuevas,
        HC.UsuarioModificacionId,
        U.Usuario AS CodigoUsuarioModificacion,
        U.Nombre AS NombreUsuarioModificacion,
        HC.FechaModificacion
    FROM HistorialCalificaciones HC
    INNER JOIN Calificaciones CAL ON HC.CalificacionId = CAL.CalificacionId
    INNER JOIN Entregas E ON CAL.EntregaId = E.EntregaId
    INNER JOIN Actividades A ON E.ActividadId = A.ActividadId
    INNER JOIN Cursos C ON A.CursoId = C.CursoId
    INNER JOIN Usuarios U ON HC.UsuarioModificacionId = U.UsuarioId
    WHERE E.EntregaId = @EntregaId
    ORDER BY HC.FechaModificacion DESC, HC.HistorialCalificacionId DESC;
END;
GO

-- 17. Consultar historial de calificaciones de un alumno ~ GET /api/Calificaciones/alumno/{alumnoId}/historial
CREATE OR ALTER PROCEDURE sp_ConsultarHistorialCalificacionesPorAlumno
    @AlumnoId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM Usuarios U
        INNER JOIN Roles R ON U.RolId = R.RolId
        WHERE U.UsuarioId = @AlumnoId
          AND R.Nombre = 'Alumno'
          AND U.Activo = 1
    )
        THROW 50069, 'El alumno no existe o no está activo.', 1;

    SELECT
        HC.HistorialCalificacionId,
        HC.CalificacionId,
        E.EntregaId,
        A.ActividadId,
        A.Titulo AS TituloActividad,
        C.CursoId,
        C.Nombre AS NombreCurso,
        HC.CalificacionAnterior,
        HC.CalificacionNueva,
        HC.ObservacionesAnteriores,
        HC.ObservacionesNuevas,
        HC.UsuarioModificacionId,
        U.Usuario AS CodigoUsuarioModificacion,
        U.Nombre AS NombreUsuarioModificacion,
        HC.FechaModificacion
    FROM HistorialCalificaciones HC
    INNER JOIN Calificaciones CAL ON HC.CalificacionId = CAL.CalificacionId
    INNER JOIN Entregas E ON CAL.EntregaId = E.EntregaId
    INNER JOIN Actividades A ON E.ActividadId = A.ActividadId
    INNER JOIN Cursos C ON A.CursoId = C.CursoId
    INNER JOIN Usuarios U ON HC.UsuarioModificacionId = U.UsuarioId
    WHERE E.AlumnoId = @AlumnoId
    ORDER BY HC.FechaModificacion DESC, HC.HistorialCalificacionId DESC;
END;
GO

-- =============================================
-- MODULO: CURSOS
-- =============================================

-- 18. Registrar curso ~ POST /api/Cursos
CREATE OR ALTER PROCEDURE sp_RegistrarCurso
    @Nombre VARCHAR(120),
    @Descripcion VARCHAR(500) = NULL,
    @MaestroResponsableId INT,
    @AdministradorId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1 FROM Usuarios U
        INNER JOIN Roles R ON U.RolId = R.RolId
        WHERE U.UsuarioId = @AdministradorId
          AND R.Nombre = 'Administrador'
          AND U.Activo = 1
    )
        THROW 50010, 'El administrador no es válido.', 1;

    IF NOT EXISTS (
        SELECT 1 FROM Usuarios U
        INNER JOIN Roles R ON U.RolId = R.RolId
        WHERE U.UsuarioId = @MaestroResponsableId
          AND R.Nombre = 'Maestro'
          AND U.Activo = 1
    )
        THROW 50011, 'El maestro no es válido.', 1;

    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO Cursos
            (Nombre, Descripcion, MaestroResponsableId)
        VALUES
            (@Nombre, @Descripcion, @MaestroResponsableId);

        DECLARE @CursoId INT = CAST(SCOPE_IDENTITY() AS INT);

        INSERT INTO HistorialMaestrosCurso
            (CursoId, MaestroAnteriorId, MaestroNuevoId, AdministradorId)
        VALUES
            (@CursoId, NULL, @MaestroResponsableId, @AdministradorId);

        COMMIT TRANSACTION;

        SELECT @CursoId AS CursoId,
               'Curso registrado correctamente.' AS Mensaje;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH;
END;
GO

-- 19. Consultar todos los cursos ~ GET /api/Cursos
CREATE OR ALTER PROCEDURE sp_ConsultarCursos
    @SoloActivos BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        C.CursoId,
        C.Nombre,
        C.Descripcion,
        C.MaestroResponsableId,
        U.Usuario AS CodigoMaestro,
        U.Nombre AS NombreMaestro,
        U.ApellidoPaterno AS ApellidoPaternoMaestro,
        U.ApellidoMaterno AS ApellidoMaternoMaestro,
        C.Activo,
        C.FechaCreacion,
        C.FechaActualizacion
    FROM Cursos C
    INNER JOIN Usuarios U
        ON C.MaestroResponsableId = U.UsuarioId
    WHERE (@SoloActivos IS NULL OR C.Activo = @SoloActivos)
    ORDER BY C.Nombre;
END;
GO

-- 20. Consultar curso por ID ~ GET /api/Cursos/{cursoId}
CREATE OR ALTER PROCEDURE sp_ConsultarCursoPorId
    @CursoId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        C.CursoId,
        C.Nombre,
        C.Descripcion,
        C.MaestroResponsableId,
        U.Usuario AS CodigoMaestro,
        U.Nombre AS NombreMaestro,
        U.ApellidoPaterno AS ApellidoPaternoMaestro,
        U.ApellidoMaterno AS ApellidoMaternoMaestro,
        C.Activo,
        C.FechaCreacion,
        C.FechaActualizacion
    FROM Cursos C
    INNER JOIN Usuarios U
        ON C.MaestroResponsableId = U.UsuarioId
    WHERE C.CursoId = @CursoId;
END;
GO

-- 21. Consultar cursos por maestro ~ GET /api/Cursos/maestro/{maestroId}
CREATE OR ALTER PROCEDURE sp_ConsultarCursosPorMaestro
    @MaestroId INT,
    @SoloActivos BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        C.CursoId,
        C.Nombre,
        C.Descripcion,
        C.MaestroResponsableId,
        U.Usuario AS CodigoMaestro,
        U.Nombre AS NombreMaestro,
        U.ApellidoPaterno AS ApellidoPaternoMaestro,
        U.ApellidoMaterno AS ApellidoMaternoMaestro,
        C.Activo,
        C.FechaCreacion,
        C.FechaActualizacion
    FROM Cursos C
    INNER JOIN Usuarios U
        ON C.MaestroResponsableId = U.UsuarioId
    WHERE C.MaestroResponsableId = @MaestroId
      AND (@SoloActivos IS NULL OR C.Activo = @SoloActivos)
    ORDER BY C.Nombre;
END;
GO

-- 22. Consultar cursos por alumno ~ GET /api/Cursos/alumno/{alumnoId}
CREATE OR ALTER PROCEDURE sp_ConsultarCursosPorAlumno
    @AlumnoId INT,
    @SoloActivos BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        C.CursoId,
        C.Nombre,
        C.Descripcion,
        C.MaestroResponsableId,
        U.Usuario AS CodigoMaestro,
        U.Nombre AS NombreMaestro,
        U.ApellidoPaterno AS ApellidoPaternoMaestro,
        U.ApellidoMaterno AS ApellidoMaternoMaestro,
        C.Activo,
        C.FechaCreacion,
        C.FechaActualizacion
    FROM Inscripciones I
    INNER JOIN Cursos C
        ON I.CursoId = C.CursoId
    INNER JOIN Usuarios U
        ON C.MaestroResponsableId = U.UsuarioId
    WHERE I.AlumnoId = @AlumnoId
      AND I.Activa = 1
      AND (@SoloActivos IS NULL OR C.Activo = @SoloActivos)
    ORDER BY C.Nombre;
END;
GO

-- 23. Actualizar información del curso ~ PUT /api/Cursos/{cursoId}
CREATE OR ALTER PROCEDURE sp_ActualizarCurso
    @CursoId INT,
    @Nombre VARCHAR(120),
    @Descripcion VARCHAR(500) = NULL,
    @AdministradorId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1 FROM Usuarios U
        INNER JOIN Roles R ON U.RolId = R.RolId
        WHERE U.UsuarioId = @AdministradorId
          AND R.Nombre = 'Administrador'
          AND U.Activo = 1
    )
        THROW 50012, 'El administrador no es válido.', 1;

    IF NOT EXISTS (SELECT 1 FROM Cursos WHERE CursoId = @CursoId)
        THROW 50013, 'El curso no existe.', 1;

    UPDATE Cursos
    SET
        Nombre = @Nombre,
        Descripcion = @Descripcion,
        FechaActualizacion = SYSDATETIME()
    WHERE CursoId = @CursoId;

    SELECT 'Curso actualizado correctamente.' AS Mensaje;
END;
GO

-- 24. Desactivar curso (baja masiva de inscripciones y cierre de actividades) ~ PATCH /api/Cursos/{cursoId}/desactivar
CREATE OR ALTER PROCEDURE sp_DesactivarCurso
    @CursoId INT,
    @AdministradorId INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (
        SELECT 1 FROM Usuarios U
        INNER JOIN Roles R ON U.RolId = R.RolId
        WHERE U.UsuarioId = @AdministradorId
          AND R.Nombre = 'Administrador'
          AND U.Activo = 1
    )
        THROW 50073, 'El administrador no es válido.', 1;

    IF NOT EXISTS (SELECT 1 FROM Cursos WHERE CursoId = @CursoId)
        THROW 50074, 'El curso no existe.', 1;

    DECLARE @Ahora DATETIME2 = SYSDATETIME();

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE Cursos
        SET
            Activo = 0,
            FechaActualizacion = @Ahora
        WHERE CursoId = @CursoId;

        UPDATE Inscripciones
        SET
            Activa = 0,
            FechaDesinscripcion = @Ahora
        WHERE CursoId = @CursoId
          AND Activa = 1;

        DECLARE @InscripcionesDesactivadas INT = CAST(@@ROWCOUNT AS INT);

        UPDATE Actividades
        SET
            Estado = 'Cerrada',
            FechaActualizacion = @Ahora
        WHERE CursoId = @CursoId
          AND Estado <> 'Cerrada';

        DECLARE @ActividadesCerradas INT = CAST(@@ROWCOUNT AS INT);

        COMMIT TRANSACTION;

        SELECT
            @CursoId AS CursoId,
            @InscripcionesDesactivadas AS InscripcionesDesactivadas,
            @ActividadesCerradas AS ActividadesCerradas,
            'Curso desactivado, inscripciones dadas de baja y actividades cerradas correctamente.' AS Mensaje;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH;
END;
GO

-- 25. Cambiar maestro responsable ~ PUT /api/Cursos/{cursoId}/maestro
CREATE OR ALTER PROCEDURE sp_CambiarMaestroCurso
    @CursoId INT,
    @MaestroNuevoId INT,
    @AdministradorId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1 FROM Usuarios U
        INNER JOIN Roles R ON U.RolId = R.RolId
        WHERE U.UsuarioId = @AdministradorId
          AND R.Nombre = 'Administrador'
          AND U.Activo = 1
    )
        THROW 50014, 'El administrador no es válido.', 1;

    IF NOT EXISTS (SELECT 1 FROM Cursos WHERE CursoId = @CursoId)
        THROW 50015, 'El curso no existe.', 1;

    IF NOT EXISTS (
        SELECT 1 FROM Usuarios U
        INNER JOIN Roles R ON U.RolId = R.RolId
        WHERE U.UsuarioId = @MaestroNuevoId
          AND R.Nombre = 'Maestro'
          AND U.Activo = 1
    )
        THROW 50016, 'El nuevo maestro no es válido.', 1;

    DECLARE @MaestroAnteriorId INT;

    SELECT @MaestroAnteriorId = MaestroResponsableId
    FROM Cursos
    WHERE CursoId = @CursoId;

    IF @MaestroAnteriorId = @MaestroNuevoId
        THROW 50017, 'El maestro ya está asignado a este curso.', 1;

    IF EXISTS (
        SELECT 1
        FROM Actividades
        WHERE CursoId = @CursoId
          AND Estado <> 'Cerrada'
    )
        THROW 50018, 'No se puede cambiar el maestro: hay actividades abiertas.', 1;

    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE Cursos
        SET
            MaestroResponsableId = @MaestroNuevoId,
            FechaActualizacion = SYSDATETIME()
        WHERE CursoId = @CursoId;

        INSERT INTO HistorialMaestrosCurso
            (CursoId, MaestroAnteriorId, MaestroNuevoId, AdministradorId)
        VALUES
            (@CursoId, @MaestroAnteriorId, @MaestroNuevoId, @AdministradorId);

        COMMIT TRANSACTION;

        SELECT 'Maestro cambiado correctamente.' AS Mensaje;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH;
END;
GO

-- 26. Consultar historial de maestros por curso ~ GET /api/Cursos/{cursoId}/historial-maestros
CREATE OR ALTER PROCEDURE sp_ConsultarHistorialMaestrosPorCurso
    @CursoId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Cursos WHERE CursoId = @CursoId)
        THROW 50019, 'El curso no existe.', 1;

    SELECT
        H.HistorialMaestroId AS HistorialId,
        H.CursoId,
        C.Nombre AS NombreCurso,
        H.MaestroAnteriorId,
        MA.Usuario AS CodigoMaestroAnterior,
        MA.Nombre AS NombreMaestroAnterior,
        MA.ApellidoPaterno AS ApellidoPaternoAnterior,
        H.MaestroNuevoId,
        MN.Usuario AS CodigoMaestroNuevo,
        MN.Nombre AS NombreMaestroNuevo,
        MN.ApellidoPaterno AS ApellidoPaternoNuevo,
        H.AdministradorId,
        ADM.Usuario AS CodigoAdministrador,
        ADM.Nombre AS NombreAdministrador,
        H.FechaCambio,
        H.AdministradorId AS UsuarioCambioId
    FROM HistorialMaestrosCurso H
    INNER JOIN Cursos C ON H.CursoId = C.CursoId
    LEFT JOIN Usuarios MA ON H.MaestroAnteriorId = MA.UsuarioId
    INNER JOIN Usuarios MN ON H.MaestroNuevoId = MN.UsuarioId
    INNER JOIN Usuarios ADM ON H.AdministradorId = ADM.UsuarioId
    WHERE H.CursoId = @CursoId
    ORDER BY H.FechaCambio DESC, H.HistorialMaestroId DESC;
END;
GO

-- =============================================
-- MODULO: ENTREGAS
-- =============================================

-- 27. Registrar entrega ~ POST /api/Entregas
CREATE OR ALTER PROCEDURE sp_RegistrarEntrega
    @ActividadId INT,
    @AlumnoId INT,
    @TextoEntrega VARCHAR(MAX) = NULL,
    @EnlaceDrive VARCHAR(1000) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Ahora DATETIME2 = SYSDATETIME();

    IF NOT EXISTS (
        SELECT 1
        FROM Usuarios U
        INNER JOIN Roles R ON U.RolId = R.RolId
        WHERE U.UsuarioId = @AlumnoId
          AND R.Nombre = 'Alumno'
          AND U.Activo = 1
    )
        THROW 50040, 'El alumno no existe o no está activo.', 1;

    IF NOT EXISTS (
        SELECT 1
        FROM Actividades A
        INNER JOIN Cursos C ON C.CursoId = A.CursoId
        INNER JOIN Inscripciones I ON I.CursoId = C.CursoId
        WHERE A.ActividadId = @ActividadId
          AND A.Estado = 'Activa'
          AND C.Activo = 1
          AND I.AlumnoId = @AlumnoId
          AND I.Activa = 1
    )
        THROW 50041, 'La actividad no existe, está cerrada o el alumno no está inscrito.', 1;

    IF EXISTS (
        SELECT 1
        FROM Actividades
        WHERE ActividadId = @ActividadId
          AND FechaLimite <= @Ahora
    )
        THROW 50066, 'La fecha límite de la actividad ya venció; la entrega está cerrada.', 1;

    IF EXISTS (
        SELECT 1
        FROM Entregas
        WHERE ActividadId = @ActividadId
          AND AlumnoId = @AlumnoId
    )
        THROW 50042, 'El alumno ya tiene una entrega registrada para esta actividad.', 1;

    IF NULLIF(LTRIM(RTRIM(@TextoEntrega)), '') IS NULL
       AND NULLIF(LTRIM(RTRIM(@EnlaceDrive)), '') IS NULL
        THROW 50043, 'Debes proporcionar texto o un enlace de entrega.', 1;

    INSERT INTO Entregas (
        ActividadId,
        AlumnoId,
        TextoEntrega,
        EnlaceDrive,
        FechaEntrega,
        EsTardia
    )
    VALUES (
        @ActividadId,
        @AlumnoId,
        @TextoEntrega,
        @EnlaceDrive,
        @Ahora,
        0
    );

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS EntregaId;
END;
GO

-- 28. Consultar entregas de una actividad (MAESTRO) ~ GET /api/Entregas/actividad/{actividadId}
CREATE OR ALTER PROCEDURE sp_ConsultarEntregasPorActividad
    @ActividadId INT,
    @MaestroId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM Actividades A
        INNER JOIN Cursos C ON C.CursoId = A.CursoId
        INNER JOIN Usuarios U ON C.MaestroResponsableId = U.UsuarioId
        INNER JOIN Roles R ON U.RolId = R.RolId
        WHERE A.ActividadId = @ActividadId
          AND C.MaestroResponsableId = @MaestroId
          AND U.Activo = 1
          AND R.Nombre = 'Maestro'
    )
        THROW 50044, 'No tienes acceso a las entregas de esta actividad.', 1;

    SELECT
        E.EntregaId,
        E.ActividadId,
        E.AlumnoId,
        U.Usuario AS CodigoAlumno,
        U.Nombre,
        U.ApellidoPaterno,
        U.ApellidoMaterno,
        E.TextoEntrega,
        E.EnlaceDrive,
        E.FechaEntrega,
        E.EsTardia,
        E.FechaActualizacion
    FROM Entregas E
    INNER JOIN Usuarios U ON U.UsuarioId = E.AlumnoId
    WHERE E.ActividadId = @ActividadId
    ORDER BY E.FechaEntrega DESC;
END;
GO

-- 29. Consultar entregas de un alumno ~ GET /api/Entregas/alumno/{alumnoId}
CREATE OR ALTER PROCEDURE sp_ConsultarEntregasPorAlumno
    @AlumnoId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM Usuarios U
        INNER JOIN Roles R ON U.RolId = R.RolId
        WHERE U.UsuarioId = @AlumnoId
          AND R.Nombre = 'Alumno'
          AND U.Activo = 1
    )
        THROW 50045, 'El alumno no existe o no está activo.', 1;

    SELECT
        E.EntregaId,
        E.ActividadId,
        A.Titulo AS TituloActividad,
        A.CursoId,
        C.Nombre AS NombreCurso,
        E.TextoEntrega,
        E.EnlaceDrive,
        E.FechaEntrega,
        E.EsTardia,
        E.FechaActualizacion,
        CAL.Calificacion,
        CAL.Observaciones,
        CAL.FechaCalificacion
    FROM Entregas E
    INNER JOIN Actividades A ON A.ActividadId = E.ActividadId
    INNER JOIN Cursos C ON C.CursoId = A.CursoId
    LEFT JOIN Calificaciones CAL ON CAL.EntregaId = E.EntregaId
    WHERE E.AlumnoId = @AlumnoId
    ORDER BY E.FechaEntrega DESC;
END;
GO

-- 30. Consultar una entrega por ID (MAESTRO) ~ GET /api/Entregas/{entregaId}
CREATE OR ALTER PROCEDURE sp_ConsultarEntregaPorId
    @EntregaId INT,
    @MaestroId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM Entregas E
        INNER JOIN Actividades A ON A.ActividadId = E.ActividadId
        INNER JOIN Cursos C ON C.CursoId = A.CursoId
        INNER JOIN Usuarios U ON C.MaestroResponsableId = U.UsuarioId
        INNER JOIN Roles R ON U.RolId = R.RolId
        WHERE E.EntregaId = @EntregaId
          AND C.MaestroResponsableId = @MaestroId
          AND U.Activo = 1
          AND R.Nombre = 'Maestro'
    )
        THROW 50046, 'La entrega no existe o no tienes permiso para consultarla.', 1;

    SELECT
        E.EntregaId,
        E.ActividadId,
        A.Titulo AS TituloActividad,
        E.AlumnoId,
        U.Usuario AS CodigoAlumno,
        U.Nombre,
        U.ApellidoPaterno,
        U.ApellidoMaterno,
        E.TextoEntrega,
        E.EnlaceDrive,
        E.FechaEntrega,
        E.EsTardia,
        E.FechaActualizacion
    FROM Entregas E
    INNER JOIN Actividades A ON A.ActividadId = E.ActividadId
    INNER JOIN Usuarios U ON U.UsuarioId = E.AlumnoId
    WHERE E.EntregaId = @EntregaId;
END;
GO

-- 31. Actualizar entrega (ALUMNO) ~ PUT /api/Entregas/{entregaId}
CREATE OR ALTER PROCEDURE sp_ActualizarEntrega
    @EntregaId INT,
    @AlumnoId INT,
    @TextoEntrega VARCHAR(MAX) = NULL,
    @EnlaceDrive VARCHAR(1000) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Ahora DATETIME2 = SYSDATETIME();

    IF NOT EXISTS (
        SELECT 1
        FROM Entregas E
        INNER JOIN Actividades A ON A.ActividadId = E.ActividadId
        INNER JOIN Cursos C ON C.CursoId = A.CursoId
        INNER JOIN Inscripciones I ON I.CursoId = C.CursoId AND I.AlumnoId = E.AlumnoId
        INNER JOIN Usuarios U ON U.UsuarioId = E.AlumnoId
        INNER JOIN Roles R ON U.RolId = R.RolId
        WHERE E.EntregaId = @EntregaId
          AND E.AlumnoId = @AlumnoId
          AND A.Estado = 'Activa'
          AND C.Activo = 1
          AND I.Activa = 1
          AND U.Activo = 1
          AND R.Nombre = 'Alumno'
    )
        THROW 50047, 'La entrega no existe, no te pertenece, el curso/inscripción está inactivo o la actividad está cerrada.', 1;

    IF EXISTS (
        SELECT 1
        FROM Entregas E
        INNER JOIN Actividades A ON A.ActividadId = E.ActividadId
        WHERE E.EntregaId = @EntregaId
          AND E.AlumnoId = @AlumnoId
          AND A.FechaLimite <= @Ahora
    )
        THROW 50067, 'La fecha límite de la actividad ya venció; no puedes modificar la entrega.', 1;

    IF EXISTS (
        SELECT 1
        FROM Calificaciones
        WHERE EntregaId = @EntregaId
    )
        THROW 50048, 'No puedes modificar una entrega que ya fue calificada.', 1;

    IF NULLIF(LTRIM(RTRIM(@TextoEntrega)), '') IS NULL
       AND NULLIF(LTRIM(RTRIM(@EnlaceDrive)), '') IS NULL
        THROW 50049, 'Debes proporcionar texto o un enlace de entrega.', 1;

    UPDATE Entregas
    SET
        TextoEntrega = @TextoEntrega,
        EnlaceDrive = @EnlaceDrive,
        FechaActualizacion = @Ahora
    WHERE EntregaId = @EntregaId
      AND AlumnoId = @AlumnoId;

    SELECT 'Entrega actualizada correctamente.' AS Mensaje;
END;
GO

-- =============================================
-- MODULO: INSCRIPCIONES
-- =============================================

-- 32. Inscribir alumno en un curso ~ POST /api/Inscripciones
CREATE OR ALTER PROCEDURE sp_InscribirAlumno
    @CursoId INT,
    @AlumnoId INT,
    @AdministradorId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM Usuarios U
        INNER JOIN Roles R ON U.RolId = R.RolId
        WHERE U.UsuarioId = @AdministradorId
          AND R.Nombre = 'Administrador'
          AND U.Activo = 1
    )
        THROW 50020, 'El administrador no es válido.', 1;

    IF NOT EXISTS (
        SELECT 1
        FROM Usuarios U
        INNER JOIN Roles R ON U.RolId = R.RolId
        WHERE U.UsuarioId = @AlumnoId
          AND R.Nombre = 'Alumno'
          AND U.Activo = 1
    )
        THROW 50021, 'El alumno no es válido.', 1;

    IF NOT EXISTS (
        SELECT 1 FROM Cursos
        WHERE CursoId = @CursoId AND Activo = 1
    )
        THROW 50022, 'El curso no existe o está inactivo.', 1;

    IF EXISTS (
        SELECT 1 FROM Inscripciones
        WHERE CursoId = @CursoId
          AND AlumnoId = @AlumnoId
          AND Activa = 1
    )
        THROW 50023, 'El alumno ya está inscrito en este curso.', 1;

    INSERT INTO Inscripciones (CursoId, AlumnoId)
    VALUES (@CursoId, @AlumnoId);

    SELECT
        CAST(SCOPE_IDENTITY() AS INT) AS InscripcionId,
        'Alumno inscrito correctamente.' AS Mensaje;
END;
GO

-- 33. Consultar inscripciones por curso ~ GET /api/Inscripciones/curso/{cursoId}
CREATE OR ALTER PROCEDURE sp_ConsultarInscripcionesPorCurso
    @CursoId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        I.InscripcionId,
        I.CursoId,
        I.AlumnoId,
        U.Usuario AS CodigoAlumno,
        U.Nombre,
        U.ApellidoPaterno,
        U.ApellidoMaterno,
        I.FechaInscripcion,
        I.Activa
    FROM Inscripciones I
    INNER JOIN Usuarios U ON I.AlumnoId = U.UsuarioId
    WHERE I.CursoId = @CursoId
      AND I.Activa = 1
    ORDER BY U.ApellidoPaterno, U.ApellidoMaterno, U.Nombre;
END;
GO

-- 34. Consultar cursos activos de un alumno ~ GET /api/Inscripciones/alumno/{alumnoId}
CREATE OR ALTER PROCEDURE sp_ConsultarInscripcionesPorAlumno
    @AlumnoId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        I.InscripcionId,
        I.AlumnoId,
        I.CursoId,
        C.Nombre AS NombreCurso,
        C.Descripcion,
        C.MaestroResponsableId,
        M.Usuario AS CodigoMaestro,
        M.Nombre AS NombreMaestro,
        M.ApellidoPaterno,
        M.ApellidoMaterno,
        I.FechaInscripcion
    FROM Inscripciones I
    INNER JOIN Cursos C ON I.CursoId = C.CursoId
    INNER JOIN Usuarios M ON C.MaestroResponsableId = M.UsuarioId
    WHERE I.AlumnoId = @AlumnoId
      AND I.Activa = 1
      AND C.Activo = 1
    ORDER BY C.Nombre;
END;
GO

-- 35. Desinscribir alumno ~ DELETE /api/Inscripciones/{inscripcionId}
CREATE OR ALTER PROCEDURE sp_DesinscribirAlumno
    @InscripcionId INT,
    @AdministradorId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM Usuarios U
        INNER JOIN Roles R ON U.RolId = R.RolId
        WHERE U.UsuarioId = @AdministradorId
          AND R.Nombre = 'Administrador'
          AND U.Activo = 1
    )
        THROW 50024, 'El administrador no es válido.', 1;

    IF NOT EXISTS (
        SELECT 1 FROM Inscripciones
        WHERE InscripcionId = @InscripcionId
          AND Activa = 1
    )
        THROW 50025, 'La inscripción no existe o ya está inactiva.', 1;

    UPDATE Inscripciones
    SET
        Activa = 0,
        FechaDesinscripcion = SYSDATETIME()
    WHERE InscripcionId = @InscripcionId;

    SELECT 'Alumno desinscrito correctamente.' AS Mensaje;
END;
GO

-- =============================================
-- MODULO: NOTIFICACIONES
-- =============================================

-- 36. Registrar notificación ~ POST /api/Notificaciones
CREATE OR ALTER PROCEDURE sp_RegistrarNotificacion
    @UsuarioId INT,
    @Tipo VARCHAR(30),
    @Titulo VARCHAR(150),
    @Mensaje VARCHAR(500),
    @ReferenciaId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM Usuarios
        WHERE UsuarioId = @UsuarioId
          AND Activo = 1
    )
        THROW 50060, 'El usuario no existe o no está activo.', 1;

    IF @Tipo NOT IN ('NuevaActividad', 'NuevaEntrega', 'NuevaCalificacion')
        THROW 50061, 'El tipo de notificación no es válido.', 1;

    INSERT INTO Notificaciones (
        UsuarioId,
        Tipo,
        Titulo,
        Mensaje,
        ReferenciaId
    )
    VALUES (
        @UsuarioId,
        @Tipo,
        @Titulo,
        @Mensaje,
        @ReferenciaId
    );

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS NotificacionId;
END;
GO

-- 37. Consultar notificaciones de un usuario ~ GET /api/Notificaciones/usuario/{usuarioId}
CREATE OR ALTER PROCEDURE sp_ConsultarNotificacionesPorUsuario
    @UsuarioId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM Usuarios
        WHERE UsuarioId = @UsuarioId
          AND Activo = 1
    )
        THROW 50062, 'El usuario no existe o no está activo.', 1;

    SELECT
        NotificacionId,
        UsuarioId,
        Tipo,
        Titulo,
        Mensaje,
        ReferenciaId,
        Leida,
        FechaCreacion
    FROM Notificaciones
    WHERE UsuarioId = @UsuarioId
    ORDER BY FechaCreacion DESC;
END;
GO

-- 38. Consultar notificación por ID ~ GET /api/Notificaciones/{notificacionId}
CREATE OR ALTER PROCEDURE sp_ConsultarNotificacionPorId
    @NotificacionId INT,
    @UsuarioId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        NotificacionId,
        UsuarioId,
        Tipo,
        Titulo,
        Mensaje,
        ReferenciaId,
        Leida,
        FechaCreacion
    FROM Notificaciones
    WHERE NotificacionId = @NotificacionId
      AND UsuarioId = @UsuarioId;

    IF @@ROWCOUNT = 0
        THROW 50063, 'La notificación no existe o no te pertenece.', 1;
END;
GO

-- 39. Marcar notificación como leída ~ PATCH /api/Notificaciones/{notificacionId}/leer
CREATE OR ALTER PROCEDURE sp_MarcarNotificacionLeida
    @NotificacionId INT,
    @UsuarioId INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Notificaciones
    SET Leida = 1
    WHERE NotificacionId = @NotificacionId
      AND UsuarioId = @UsuarioId;

    IF @@ROWCOUNT = 0
        THROW 50064, 'La notificación no existe o no te pertenece.', 1;

    SELECT 'Notificación marcada como leída.' AS Mensaje;
END;
GO

-- 40. Consultar notificaciones pendientes ~ GET /api/Notificaciones/usuario/{usuarioId}/pendientes
CREATE OR ALTER PROCEDURE sp_ConsultarNotificacionesPendientes
    @UsuarioId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM Usuarios
        WHERE UsuarioId = @UsuarioId
          AND Activo = 1
    )
        THROW 50065, 'El usuario no existe o no está activo.', 1;

    SELECT
        NotificacionId,
        UsuarioId,
        Tipo,
        Titulo,
        Mensaje,
        ReferenciaId,
        Leida,
        FechaCreacion
    FROM Notificaciones
    WHERE UsuarioId = @UsuarioId
      AND Leida = 0
    ORDER BY FechaCreacion DESC;

    SELECT CAST(COUNT(*) AS INT) AS TotalPendientes
    FROM Notificaciones
    WHERE UsuarioId = @UsuarioId
      AND Leida = 0;
END;
GO

-- =============================================
-- MODULO: ROLES Y USUARIOS
-- =============================================

-- 41. Consultar todos los roles ~ GET /api/Roles
CREATE OR ALTER PROCEDURE sp_ConsultarRoles
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        RolId,
        Nombre,
        Descripcion
    FROM Roles
    ORDER BY RolId;
END;
GO

-- 42. Consultar un rol por ID ~ GET /api/Roles/{rolId}
CREATE OR ALTER PROCEDURE sp_ConsultarRolPorId
    @RolId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        RolId,
        Nombre,
        Descripcion
    FROM Roles
    WHERE RolId = @RolId;
END;
GO

-- 43. Registrar usuario ~ POST /api/Usuarios
CREATE OR ALTER PROCEDURE sp_RegistrarUsuario
    @Usuario VARCHAR(20),
    @Nombre VARCHAR(80),
    @ApellidoPaterno VARCHAR(80),
    @ContrasenaHash VARCHAR(255),
    @RolId INT,
    @ApellidoMaterno VARCHAR(80) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM Usuarios WHERE Usuario = @Usuario)
        THROW 50001, 'El identificador ya está registrado.', 1;

    IF NOT EXISTS (SELECT 1 FROM Roles WHERE RolId = @RolId)
        THROW 50002, 'El rol indicado no existe.', 1;

    INSERT INTO Usuarios
        (Usuario, RolId, Nombre, ApellidoPaterno,
         ApellidoMaterno, ContrasenaHash, Activo)
    VALUES
        (@Usuario, @RolId, @Nombre, @ApellidoPaterno,
         @ApellidoMaterno, @ContrasenaHash, 1);

    SELECT
        CAST(SCOPE_IDENTITY() AS INT) AS UsuarioId,
        @Usuario AS Usuario,
        'Usuario registrado correctamente.' AS Mensaje;
END;
GO

-- 44. Consultar todos los usuarios ~ GET /api/Usuarios
CREATE OR ALTER PROCEDURE sp_ConsultarUsuarios
    @RolNombre VARCHAR(50) = NULL,
    @SoloActivos BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        U.UsuarioId,
        U.Usuario,
        U.Usuario AS CodigoUsuario,
        U.Nombre,
        U.ApellidoPaterno,
        U.ApellidoMaterno,
        U.RolId,
        R.Nombre AS NombreRol,
        '' AS ContrasenaHash,
        U.Activo,
        U.FechaRegistro AS FechaCreacion,
        U.FechaActualizacion
    FROM Usuarios U
    INNER JOIN Roles R ON U.RolId = R.RolId
    WHERE (@RolNombre IS NULL OR @RolNombre = '' OR R.Nombre = @RolNombre)
      AND (@SoloActivos IS NULL OR U.Activo = @SoloActivos)
    ORDER BY U.ApellidoPaterno, U.ApellidoMaterno, U.Nombre;
END;
GO

-- 45. Consultar usuario por ID ~ GET /api/Usuarios/{usuarioId}
CREATE OR ALTER PROCEDURE sp_ConsultarUsuarioPorId
    @UsuarioId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        U.UsuarioId,
        U.Usuario,
        U.Usuario AS CodigoUsuario,
        U.Nombre,
        U.ApellidoPaterno,
        U.ApellidoMaterno,
        U.RolId,
        R.Nombre AS NombreRol,
        '' AS ContrasenaHash,
        U.Activo,
        U.FechaRegistro AS FechaCreacion,
        U.FechaActualizacion
    FROM Usuarios U
    INNER JOIN Roles R ON U.RolId = R.RolId
    WHERE U.UsuarioId = @UsuarioId;
END;
GO

-- 46. Consultar usuario por código ~ GET /api/Usuarios/codigo/{codigoUsuario}
CREATE OR ALTER PROCEDURE sp_ConsultarUsuarioPorCodigo
    @Usuario VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        U.UsuarioId,
        U.Usuario,
        U.Usuario AS CodigoUsuario,
        U.Nombre,
        U.ApellidoPaterno,
        U.ApellidoMaterno,
        U.RolId,
        R.Nombre AS NombreRol,
        '' AS ContrasenaHash,
        U.Activo,
        U.FechaRegistro AS FechaCreacion,
        U.FechaActualizacion
    FROM Usuarios U
    INNER JOIN Roles R ON U.RolId = R.RolId
    WHERE U.Usuario = @Usuario;
END;
GO

-- 47. Actualizar usuario ~ PUT /api/Usuarios/{usuarioId}
CREATE OR ALTER PROCEDURE sp_ActualizarUsuario
    @UsuarioId INT = NULL,
    @Usuario VARCHAR(20) = NULL,
    @Nombre VARCHAR(80),
    @ApellidoPaterno VARCHAR(80),
    @ApellidoMaterno VARCHAR(80) = NULL,
    @NuevaContrasenaHash VARCHAR(255) = NULL,
    @ContrasenaHash VARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @HashFinal VARCHAR(255) = COALESCE(@NuevaContrasenaHash, @ContrasenaHash);

    IF @UsuarioId IS NULL AND (@Usuario IS NULL OR LTRIM(RTRIM(@Usuario)) = '')
        THROW 50003, 'Debe indicar el identificador del usuario.', 1;

    IF @UsuarioId IS NOT NULL
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE UsuarioId = @UsuarioId)
            THROW 50003, 'El usuario no existe.', 1;

        UPDATE Usuarios
        SET
            Nombre = @Nombre,
            ApellidoPaterno = @ApellidoPaterno,
            ApellidoMaterno = @ApellidoMaterno,
            ContrasenaHash = COALESCE(@HashFinal, ContrasenaHash),
            FechaActualizacion = SYSDATETIME()
        WHERE UsuarioId = @UsuarioId;
    END
    ELSE
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE Usuario = @Usuario)
            THROW 50003, 'El usuario no existe.', 1;

        UPDATE Usuarios
        SET
            Nombre = @Nombre,
            ApellidoPaterno = @ApellidoPaterno,
            ApellidoMaterno = @ApellidoMaterno,
            ContrasenaHash = COALESCE(@HashFinal, ContrasenaHash),
            FechaActualizacion = SYSDATETIME()
        WHERE Usuario = @Usuario;
    END

    SELECT 'Usuario actualizado correctamente.' AS Mensaje;
END;
GO

-- 48. Cambiar estado de usuario ~ PATCH /api/Usuarios/{usuarioId}/estado
CREATE OR ALTER PROCEDURE sp_CambiarEstadoUsuario
    @UsuarioId INT,
    @Activo BIT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE UsuarioId = @UsuarioId)
        THROW 50004, 'El usuario no existe.', 1;

    UPDATE Usuarios
    SET
        Activo = @Activo,
        FechaActualizacion = SYSDATETIME()
    WHERE UsuarioId = @UsuarioId;

    SELECT 'Estado del usuario actualizado correctamente.' AS Mensaje;
END;
GO

-- 49. Desactivar usuario por código
CREATE OR ALTER PROCEDURE sp_DesactivarUsuario
    @Usuario VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE Usuario = @Usuario)
        THROW 50004, 'El usuario no existe.', 1;

    UPDATE Usuarios
    SET
        Activo = 0,
        FechaActualizacion = SYSDATETIME()
    WHERE Usuario = @Usuario;

    SELECT 'Usuario desactivado correctamente.' AS Mensaje;
END;
GO