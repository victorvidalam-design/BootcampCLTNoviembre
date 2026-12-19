# BootcampCLTNoviembre

[![CI/CD](https://github.com/victorvidalam-design/BootcampCLTNoviembre/actions/workflows/ci-cd.yml/badge.svg)](https://github.com/victorvidalam-design/BootcampCLTNoviembre/actions/workflows/ci-cd.yml)

API de productos hecha para el bootcamp de CLT S.A. (noviembre 2026).

Está hecha en .NET 10 con Clean Architecture y CQRS. Guarda los datos en PostgreSQL con EF Core, valida con FluentValidation y manda los logs a Seq con Serilog. Se puede correr local, con Docker o en minikube con Helm.

## Estructura

- `src/BootcampCLTNoviembre.Domain`: la entidad Product y sus reglas
- `src/BootcampCLTNoviembre.Application`: commands, queries y validaciones
- `src/BootcampCLTNoviembre.Infrastructure`: conexión a PostgreSQL
- `src/BootcampCLTNoviembre.Api`: endpoints y manejo de errores
- `database`: scripts de la base
- `helm/bootcamp-api`: chart para Kubernetes

## Endpoints

```
GET    /v1/api/products           lista (se puede filtrar con ?search=)
GET    /v1/api/products/{id}
POST   /v1/api/products
PUT    /v1/api/products/{id}
PATCH  /v1/api/products/{id}      solo los campos que se quieren cambiar
DELETE /v1/api/products/{id}
```

El nombre es obligatorio y no se puede repetir, el precio no puede ser negativo y el stock tiene que ser mayor o igual al mínimo configurado (por defecto 5). Si algo no cumple devuelve 400, y si el producto no existe, 404.

## Correr local

Se necesita el SDK de .NET 10 y PostgreSQL 17. Primero crear la base. El primer script pide una clave nueva para `bootcamp_user`:

```
psql -h localhost -U postgres -f database/01_create_database.sql
psql -h localhost -U bootcamp_user -d bootcamp_db -f database/02_create_tables.sql
psql -h localhost -U bootcamp_user -d bootcamp_db -f database/03_seed.sql
```

Guardar la conexión con esa misma clave. Se hace una sola vez y queda fuera del repo:

```
dotnet user-secrets set "ConnectionStrings:BootcampDb" "Host=localhost;Port=5432;Database=bootcamp_db;Username=bootcamp_user;Password=<contraseña>" --project src/BootcampCLTNoviembre.Api
```

Después:

```
dotnet run --project src/BootcampCLTNoviembre.Api
```

y entrar a http://localhost:5081/scalar

## Docker

```
docker build -t bootcamp-clt-api:1.2 .
docker run --rm -p 8081:8080 -e ASPNETCORE_ENVIRONMENT=Development -e "ConnectionStrings__BootcampDb=Host=host.docker.internal;Port=5432;Database=bootcamp_db;Username=bootcamp_user;Password=<contraseña>" bootcamp-clt-api:1.2
```

Queda en http://localhost:8081/scalar. Uso el 8081 porque en mi PC el 8080 ya está ocupado.

## Kubernetes

La base sigue corriendo en la PC, en minikube van la API y Seq. Con la imagen ya creada:

```
minikube start --driver=docker
minikube image load bootcamp-clt-api:1.2
helm upgrade --install bootcamp-api helm/bootcamp-api -n bootcamp --create-namespace --wait --set database.password=<contraseña>
```

Para entrar, un port-forward en cada terminal:

```
kubectl port-forward svc/bootcamp-api 8082:80 -n bootcamp
kubectl port-forward svc/bootcamp-api-seq 8083:80 -n bootcamp
```

- Scalar: http://localhost:8082/scalar
- Seq: http://localhost:8083

### Cambiar el stock mínimo

```
helm upgrade bootcamp-api helm/bootcamp-api -n bootcamp --reset-then-reuse-values --set config.minimumStock=10
kubectl rollout restart deployment bootcamp-api -n bootcamp
```

`--reset-then-reuse-values` mantiene la contraseña que ya se había pasado. El reinicio corta el port-forward de la API, hay que volver a abrirlo.

## Logs

Las respuestas correctas salen como Information, los 400 y 404 como Warning y los 500 y 503 como Error. En Seq se pueden filtrar, por ejemplo con `StatusCode >= 400`.

Seq está sin contraseña y si se borra el pod se pierden los logs. Es solo para desarrollo.

## CI/CD

Con cada push a main, GitHub Actions compila el proyecto y después lo despliega en un minikube temporal para probar que la API responda y que los logs lleguen a Seq.

---

Victor Vidal Ayala Mendoza
