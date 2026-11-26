# Etapa 1: Compilación (Build)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copiar el archivo de proyecto y restaurar dependencias
COPY ["Tienda_Tecnologia.csproj", "./"]
RUN dotnet restore "Tienda_Tecnologia.csproj"

# Copiar el resto del código y compilar en modo Release
COPY . .
RUN dotnet publish "Tienda_Tecnologia.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Etapa 2: Ejecución (Runtime)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Exponer el puerto 10000 (el mismo que configuraste en Program.cs)
EXPOSE 10000

ENTRYPOINT ["dotnet", "Tienda_Tecnologia.dll"]