# -------- build stage --------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY SmartParcelApi/NuGet.Config ./NuGet.Config
COPY SmartParcelApi/SmartParcelApi.csproj ./SmartParcelApi/SmartParcelApi.csproj

RUN dotnet restore ./SmartParcelApi/SmartParcelApi.csproj --configfile ./NuGet.Config

COPY . .

RUN rm -rf ./SmartParcelApi/bin ./SmartParcelApi/obj \
    && dotnet publish ./SmartParcelApi/SmartParcelApi.csproj -c Release -o /app/publish \
       -p:RestoreConfigFile=./NuGet.Config \
       -p:RestoreFallbackFolders=""

# -------- runtime stage --------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080

COPY --from=build /app/publish ./

EXPOSE 8080
ENTRYPOINT ["dotnet", "SmartParcelApi.dll"]
