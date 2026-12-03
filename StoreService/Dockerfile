FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish StoreService.Host/StoreService.Host.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
RUN mkdir /artifacts && chown app:app /artifacts
USER $APP_UID
ENTRYPOINT ["dotnet", "StoreService.Host.dll"]
