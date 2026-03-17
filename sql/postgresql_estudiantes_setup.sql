-- Script PostgreSQL
-- Crea tabla estudiantes con fechaNacimiento (DATE)
-- Inserta 100 registros de prueba automáticamente

DROP TABLE IF EXISTS estudiantes;

CREATE TABLE estudiantes (
    id SERIAL PRIMARY KEY,
    cedula VARCHAR(10) NOT NULL UNIQUE,
    nombres VARCHAR(100) NOT NULL,
    apellidos VARCHAR(100) NOT NULL,
    direccion VARCHAR(100) NOT NULL,
    "fechaNacimiento" DATE NOT NULL
);

INSERT INTO estudiantes (cedula, nombres, apellidos, direccion, "fechaNacimiento")
SELECT
    LPAD((1000000000 + gs)::text, 10, '0') AS cedula,
    'Nombre' || gs AS nombres,
    'Apellido' || gs AS apellidos,
    'Calle ' || gs || ' #' || ((gs % 50) + 1) AS direccion,
    (CURRENT_DATE - ((18 * 365) + (gs % 12000)))::date AS "fechaNacimiento"
FROM generate_series(1, 100) AS gs;

SELECT COUNT(*) AS total_registros FROM estudiantes;
