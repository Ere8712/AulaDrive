/* =====================================================
   AULADRIVE - BASE DE DATOS
   Motor: Microsoft SQL Server
   ===================================================== */

USE master;
GO

IF DB_ID('AulaDriveBD') IS NULL
BEGIN
    CREATE DATABASE AulaDriveBD;
END;
GO

USE AulaDriveBD;
GO

/* =====================================================
1. ROLES
   ===================================================== */

CREATE TABLE Roles (
    RolId INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(30) NOT NULL UNIQUE,
    Descripcion VARCHAR(150) NULL
);
GO

INSERT INTO Roles (Nombre, Descripcion)
VALUES
('Administrador', 'Administra usuarios y cursos'),
('Maestro', 'Gestiona actividades y calificaciones'),
('Alumno', 'Consulta cursos y entrega actividades');
GO

/* =====================================================
2. USUARIOS
   ===================================================== */

CREATE TABLE Usuarios (
    UsuarioId INT IDENTITY(1,1) PRIMARY KEY,
    Usuario VARCHAR(20) NOT NULL UNIQUE,
    RolId INT NOT NULL,
    Nombre VARCHAR(80) NOT NULL,
    ApellidoPaterno VARCHAR(80) NOT NULL,
    ApellidoMaterno VARCHAR(80) NULL,
    ContrasenaHash VARCHAR(255) NOT NULL,
    Activo BIT NOT NULL DEFAULT 1,
    FechaRegistro DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    FechaActualizacion DATETIME2 NULL,

    CONSTRAINT FK_Usuarios_Roles
        FOREIGN KEY (RolId) REFERENCES Roles(RolId)
);
GO

/* =====================================================
3. CURSOS
   ===================================================== */

CREATE TABLE Cursos (
    CursoId INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(120) NOT NULL,
    Descripcion VARCHAR(500) NULL,
    MaestroResponsableId INT NOT NULL,
    Activo BIT NOT NULL DEFAULT 1,
    FechaCreacion DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    FechaActualizacion DATETIME2 NULL,

    CONSTRAINT FK_Cursos_Maestro
        FOREIGN KEY (MaestroResponsableId)
        REFERENCES Usuarios(UsuarioId)
);
GO

/* =====================================================
4. INSCRIPCIONES
   ===================================================== */

CREATE TABLE Inscripciones (
    InscripcionId INT IDENTITY(1,1) PRIMARY KEY,
    CursoId INT NOT NULL,
    AlumnoId INT NOT NULL,
    FechaInscripcion DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    Activa BIT NOT NULL DEFAULT 1,
    FechaDesinscripcion DATETIME2 NULL,

    CONSTRAINT FK_Inscripciones_Cursos
        FOREIGN KEY (CursoId) REFERENCES Cursos(CursoId),

    CONSTRAINT FK_Inscripciones_Alumnos
        FOREIGN KEY (AlumnoId) REFERENCES Usuarios(UsuarioId)
);
GO

CREATE UNIQUE INDEX UX_Inscripciones_Activas
ON Inscripciones(CursoId, AlumnoId)
WHERE Activa = 1;
GO

/* =====================================================
5. ACTIVIDADES
   ===================================================== */

CREATE TABLE Actividades (
    ActividadId INT IDENTITY(1,1) PRIMARY KEY,
    CursoId INT NOT NULL,
    Titulo VARCHAR(150) NOT NULL,
    Instrucciones VARCHAR(MAX) NOT NULL,
    FechaPublicacion DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    FechaLimite DATETIME2 NOT NULL,
    Estado VARCHAR(15) NOT NULL DEFAULT 'Activa',
    FechaCreacion DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    FechaActualizacion DATETIME2 NULL,

    CONSTRAINT FK_Actividades_Cursos
        FOREIGN KEY (CursoId) REFERENCES Cursos(CursoId),

    CONSTRAINT CK_Actividades_Estado
        CHECK (Estado IN ('Activa', 'Cerrada'))
);
GO

/* =====================================================
6. ENTREGAS
   ===================================================== */

CREATE TABLE Entregas (
    EntregaId INT IDENTITY(1,1) PRIMARY KEY,
    ActividadId INT NOT NULL,
    AlumnoId INT NOT NULL,
    TextoEntrega VARCHAR(MAX) NULL,
    EnlaceDrive VARCHAR(1000) NULL,
    FechaEntrega DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    EsTardia BIT NOT NULL DEFAULT 0,
    FechaActualizacion DATETIME2 NULL,

    CONSTRAINT FK_Entregas_Actividades
        FOREIGN KEY (ActividadId) REFERENCES Actividades(ActividadId),

    CONSTRAINT FK_Entregas_Alumnos
        FOREIGN KEY (AlumnoId) REFERENCES Usuarios(UsuarioId),

    CONSTRAINT UQ_Entregas_Actividad_Alumno
        UNIQUE (ActividadId, AlumnoId),

    CONSTRAINT CK_Entregas_Contenido
        CHECK (
            NULLIF(LTRIM(RTRIM(TextoEntrega)), '') IS NOT NULL
            OR NULLIF(LTRIM(RTRIM(EnlaceDrive)), '') IS NOT NULL
        )
);
GO

/* =====================================================
7. CALIFICACIONES
   ===================================================== */

CREATE TABLE Calificaciones (
    CalificacionId INT IDENTITY(1,1) PRIMARY KEY,
    EntregaId INT NOT NULL UNIQUE,
    MaestroId INT NOT NULL,
    Calificacion INT NOT NULL,
    Observaciones VARCHAR(1000) NULL,
    FechaCalificacion DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    FechaActualizacion DATETIME2 NULL,

    CONSTRAINT FK_Calificaciones_Entregas
        FOREIGN KEY (EntregaId) REFERENCES Entregas(EntregaId),

    CONSTRAINT FK_Calificaciones_Maestros
        FOREIGN KEY (MaestroId) REFERENCES Usuarios(UsuarioId),

    CONSTRAINT CK_Calificaciones_Rango
        CHECK (Calificacion >= 0 AND Calificacion <= 100)
);
GO

/* =====================================================
8. NOTIFICACIONES
   ===================================================== */

CREATE TABLE Notificaciones (
    NotificacionId INT IDENTITY(1,1) PRIMARY KEY,
    UsuarioId INT NOT NULL,
    Tipo VARCHAR(30) NOT NULL,
    Titulo VARCHAR(150) NOT NULL,
    Mensaje VARCHAR(500) NOT NULL,
    ReferenciaId INT NULL,
    Leida BIT NOT NULL DEFAULT 0,
    FechaCreacion DATETIME2 NOT NULL DEFAULT SYSDATETIME(),

    CONSTRAINT FK_Notificaciones_Usuarios
        FOREIGN KEY (UsuarioId) REFERENCES Usuarios(UsuarioId),

    CONSTRAINT CK_Notificaciones_Tipo
        CHECK (Tipo IN (
            'NuevaActividad',
            'NuevaEntrega',
            'NuevaCalificacion'
        ))
);
GO

/* =====================================================
9. HISTORIAL DE MAESTROS POR CURSO
   ===================================================== */

CREATE TABLE HistorialMaestrosCurso (
    HistorialMaestroId INT IDENTITY(1,1) PRIMARY KEY,
    CursoId INT NOT NULL,
    MaestroAnteriorId INT NULL,
    MaestroNuevoId INT NOT NULL,
    AdministradorId INT NOT NULL,
    FechaCambio DATETIME2 NOT NULL DEFAULT SYSDATETIME(),

    CONSTRAINT FK_HistorialMaestros_Cursos
        FOREIGN KEY (CursoId) REFERENCES Cursos(CursoId),

    CONSTRAINT FK_HistorialMaestros_Anterior
        FOREIGN KEY (MaestroAnteriorId) REFERENCES Usuarios(UsuarioId),

    CONSTRAINT FK_HistorialMaestros_Nuevo
        FOREIGN KEY (MaestroNuevoId) REFERENCES Usuarios(UsuarioId),

    CONSTRAINT FK_HistorialMaestros_Admin
        FOREIGN KEY (AdministradorId) REFERENCES Usuarios(UsuarioId),

    CONSTRAINT CK_HistorialMaestros_Diferentes
        CHECK (
            MaestroAnteriorId IS NULL
            OR MaestroAnteriorId <> MaestroNuevoId
        )
);
GO

/* =====================================================
10. HISTORIAL DE CALIFICACIONES
   ===================================================== */

CREATE TABLE HistorialCalificaciones (
    HistorialCalificacionId INT IDENTITY(1,1) PRIMARY KEY,
    CalificacionId INT NOT NULL,
    CalificacionAnterior INT NOT NULL,
    CalificacionNueva INT NOT NULL,
    ObservacionesAnteriores VARCHAR(1000) NULL,
    ObservacionesNuevas VARCHAR(1000) NULL,
    UsuarioModificacionId INT NOT NULL,
    FechaModificacion DATETIME2 NOT NULL DEFAULT SYSDATETIME(),

    CONSTRAINT FK_HistorialCalificaciones_Calificaciones
        FOREIGN KEY (CalificacionId)
        REFERENCES Calificaciones(CalificacionId),

    CONSTRAINT FK_HistorialCalificaciones_Usuarios
        FOREIGN KEY (UsuarioModificacionId)
        REFERENCES Usuarios(UsuarioId),

    CONSTRAINT CK_HistorialCalificaciones_Rango
        CHECK (
            CalificacionAnterior BETWEEN 0 AND 100
            AND CalificacionNueva BETWEEN 0 AND 100
        )
);
GO

/* =====================================================
   ÍNDICES PARA CONSULTAS FRECUENTES
   ===================================================== */

CREATE INDEX IX_Cursos_Maestro
ON Cursos(MaestroResponsableId);
GO

CREATE INDEX IX_Inscripciones_Alumno
ON Inscripciones(AlumnoId);
GO

CREATE INDEX IX_Actividades_Curso
ON Actividades(CursoId);
GO

CREATE INDEX IX_Actividades_Curso_Estado_FechaLimite
ON Actividades(CursoId, Estado, FechaLimite);
GO

CREATE INDEX IX_Entregas_Alumno
ON Entregas(AlumnoId);
GO

CREATE INDEX IX_Notificaciones_Usuario
ON Notificaciones(UsuarioId, Leida, FechaCreacion);
GO

CREATE INDEX IX_HistorialCalificaciones_Calificacion
ON HistorialCalificaciones(CalificacionId);
GO

PRINT 'AulaDriveBD creada correctamente.';
GO