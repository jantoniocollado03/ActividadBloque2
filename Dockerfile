FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Alquileres/Alquileres.csproj Alquileres/
COPY Mostrador/Mostrador.csproj Mostrador/
RUN dotnet restore Mostrador/Mostrador.csproj
COPY Alquileres/ Alquileres/
COPY Mostrador/ Mostrador/
RUN dotnet publish Mostrador/Mostrador.csproj -c Release -o /app --no-restore
FROM mcr.microsoft.com/dotnet/runtime:10.0
WORKDIR /app
ENV LANG=es_ES.UTF-8
COPY --from=build /app .
ENTRYPOINT ["dotnet", "Mostrador.dll"]
