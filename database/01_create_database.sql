
-- Pide la clave al correrlo con psql.
\prompt 'Clave para bootcamp_user: ' clave

CREATE USER bootcamp_user WITH PASSWORD :'clave';

CREATE DATABASE bootcamp_db OWNER bootcamp_user;