
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source

COPY src/Directory.Build.props src/Directory.Packages.props src/
COPY src/BootcampCLTNoviembre.Domain/*.csproj src/BootcampCLTNoviembre.Domain/
COPY src/BootcampCLTNoviembre.Application/*.csproj src/BootcampCLTNoviembre.Application/
COPY src/BootcampCLTNoviembre.Infrastructure/*.csproj src/BootcampCLTNoviembre.Infrastructure/
COPY src/BootcampCLTNoviembre.Api/*.csproj src/BootcampCLTNoviembre.Api/
RUN dotnet restore src/BootcampCLTNoviembre.Api/BootcampCLTNoviembre.Api.csproj
COPY src/ src/
RUN dotnet publish src/BootcampCLTNoviembre.Api/BootcampCLTNoviembre.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "BootcampCLTNoviembre.Api.dll"]