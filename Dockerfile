FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ParkingGarage.sln ./
COPY Directory.Build.props ./
COPY src/ src/
COPY tests/ tests/

RUN dotnet restore ParkingGarage.sln
RUN dotnet publish src/ParkingGarage.Api/ParkingGarage.Api.csproj \
    --configuration Release \
    --output /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

USER app

EXPOSE 8080
ENTRYPOINT ["dotnet", "ParkingGarage.Api.dll"]
