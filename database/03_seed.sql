SET client_encoding = 'UTF8';

INSERT INTO products (name, description, price, stock) VALUES
    ('Teclado',  'Teclado mecánico',        150000, 10),
    ('Mouse',    'Mouse inalámbrico',        85000, 25),
    ('Monitor',  'Monitor 24 pulgadas',     950000,  5)
ON CONFLICT DO NOTHING;