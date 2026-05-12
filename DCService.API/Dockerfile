# Build context: repository root (see docker-compose.yml)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["DCService.Domain/DCService.Domain.csproj", "DCService.Domain/"]
COPY ["DCService.Application/DCService.Application.csproj", "DCService.Application/"]
COPY ["DCService.Infrastructure/DCService.Infrastructure.csproj", "DCService.Infrastructure/"]
COPY ["DCService.API/DCService.API.csproj", "DCService.API/"]

RUN dotnet restore "DCService.API/DCService.API.csproj"

COPY . .
WORKDIR /src/DCService.API
RUN dotnet publish "DCService.API.csproj" -c "$BUILD_CONFIGURATION" -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "DCService.API.dll"]
