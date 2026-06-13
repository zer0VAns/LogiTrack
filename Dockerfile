# Etapa 1: Compilación
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copiar proyecto y restaurar
COPY ["LogiTrack.csproj", "./"]
RUN dotnet restore "./LogiTrack.csproj"

# Copiar todo el código y wwwroot
COPY . .
RUN dotnet publish "LogiTrack.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Etapa 2: Ejecución
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Forzar a .NET a escuchar en el puerto que Render espera
ENV ASPNETCORE_URLS=http://+:10000
EXPOSE 10000

ENTRYPOINT ["dotnet", "LogiTrack.dll"]