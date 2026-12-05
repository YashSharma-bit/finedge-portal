FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY backend/FinEdge.Api/FinEdge.Api.csproj FinEdge.Api/
RUN dotnet restore FinEdge.Api/FinEdge.Api.csproj
COPY backend/FinEdge.Api/ FinEdge.Api/
RUN dotnet publish FinEdge.Api/FinEdge.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "FinEdge.Api.dll"]
