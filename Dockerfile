FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /source

COPY Directory.Build.props ./
COPY global.json ./
COPY src/ ./src/

RUN dotnet restore src/BlindSpot.Presentation/BlindSpot.Presentation.csproj

RUN dotnet publish src/BlindSpot.Presentation/BlindSpot.Presentation.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

WORKDIR /app

COPY --from=build /app/publish .

COPY data/geospatial/rosario-centro.osm /app/data/rosario-centro.osm
COPY data/geospatial/municipal/lugares-zona.json /app/data/lugares-zona.json

ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

USER $APP_UID

ENTRYPOINT ["dotnet", "BlindSpot.Presentation.dll"]

