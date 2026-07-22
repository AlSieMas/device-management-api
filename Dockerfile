# Build stage: restore dependencies and compile the application
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy the project file first so Docker can cache the restore layer
COPY ["src/DeviceManagement.Api/DeviceManagement.Api.csproj", "src/DeviceManagement.Api/"]

RUN dotnet restore "src/DeviceManagement.Api/DeviceManagement.Api.csproj"

# Copy the remaining source code
COPY . .

WORKDIR "/src/src/DeviceManagement.Api"

# Publish a Release build
RUN dotnet publish "DeviceManagement.Api.csproj" --configuration Release --output /app/publish --no-restore /p:UseAppHost=false

# Runtime stage: contains only the ASP.NET Core runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

COPY --from=build /app/publish .

# Run the application without root privileges
USER $APP_UID

ENTRYPOINT ["dotnet", "DeviceManagement.Api.dll"]