USE SistemaHospedaje;
GO

INSERT INTO dbo.Habitaciones
    (Numero, Tipo, PrecioNoche, Estado)
SELECT v.Numero, v.Tipo, v.PrecioNoche, v.Estado
FROM (VALUES
    (201, N'Matrimonial', 40.00, N'Disponible'),
    (202, N'Simple', 30.00, N'Ocupada'),
    (203, N'Doble', 50.00, N'Disponible')
) AS v(Numero, Tipo, PrecioNoche, Estado)
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.Habitaciones h
    WHERE h.Numero = v.Numero
);
GO

SELECT * FROM dbo.Habitaciones
ORDER BY Numero;
