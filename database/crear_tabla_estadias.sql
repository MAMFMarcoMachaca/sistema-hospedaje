SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.Estadias', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.Estadias
        (
            EstadiaId INT IDENTITY(1,1) PRIMARY KEY,
            ClienteId INT NOT NULL,
            HabitacionId INT NOT NULL,
            FechaIngreso DATETIME2(0) NOT NULL,
            FechaSalida DATETIME2(0) NULL,
            PrecioNoche DECIMAL(10,2) NOT NULL,
            Estado NVARCHAR(20) NOT NULL,

            CONSTRAINT FK_Estadias_Clientes
                FOREIGN KEY (ClienteId)
                REFERENCES dbo.Clientes(ClienteId),

            CONSTRAINT FK_Estadias_Habitaciones
                FOREIGN KEY (HabitacionId)
                REFERENCES dbo.Habitaciones(HabitacionId),

            CONSTRAINT CK_Estadias_Precio
                CHECK (PrecioNoche > 0),

            CONSTRAINT CK_Estadias_Fechas
                CHECK (FechaSalida IS NULL
                    OR FechaSalida >= FechaIngreso),

            CONSTRAINT CK_Estadias_Estado
                CHECK (
                    (Estado = N'Activa' AND FechaSalida IS NULL)
                    OR
                    (Estado = N'Finalizada' AND FechaSalida IS NOT NULL)
                )
        );

        PRINT 'Tabla Estadias creada.';
    END;

    IF NOT EXISTS (
        SELECT 1
        FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.Estadias')
        AND name = N'UX_Estadias_Habitacion_Activa'
    )
    BEGIN
        CREATE UNIQUE INDEX UX_Estadias_Habitacion_Activa
        ON dbo.Estadias(HabitacionId)
        WHERE Estado = N'Activa';

        PRINT 'Indice de estadias activas creado.';
    END;

    COMMIT TRANSACTION;

    PRINT 'Configuracion completada correctamente.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;

SELECT COUNT(*) AS TotalEstadias FROM dbo.Estadias;

SELECT name, is_unique, filter_definition
FROM sys.indexes
WHERE object_id = OBJECT_ID(N'dbo.Estadias');
