# Usar la imagen del SDK de .NET 9 para compilar
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /source

# Copiar el archivo de proyecto y restaurar dependencias
COPY *.sln .
COPY Lab08/*.csproj ./Lab08/
RUN dotnet restore

# Copiar el resto del código y publicar
COPY Lab08/. ./Lab08/
WORKDIR /source/Lab08
RUN dotnet publish -c Release -o /app --no-restore

# Usar la imagen de runtime de ASP.NET Core para ejecutar
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app ./

# Exponer el puerto que Render asigna (por defecto 8080 en la imagen, pero Render usa PORT env)
EXPOSE 8080

# Comando de inicio
ENTRYPOINT ["dotnet", "Lab08.dll"]
