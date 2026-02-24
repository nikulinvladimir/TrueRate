FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080



# Этот этап используется для сборки проекта службы
FROM mcr.microsoft.com/dotnet/sdk:8.0-windowsservercore-ltsc2019 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["TrueRate.Gateway.Api/TrueRate.Gateway.Api.csproj", "TrueRate.Gateway.Api/"]
RUN dotnet restore "./TrueRate.Gateway.Api/TrueRate.Gateway.Api.csproj"
COPY . .
WORKDIR "/src/TrueRate.Gateway.Api"
RUN dotnet build "./TrueRate.Gateway.Api.csproj" -c %BUILD_CONFIGURATION% -o /app/build

# Этот этап используется для публикации проекта службы, который будет скопирован на последний этап
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./TrueRate.Gateway.Api.csproj" -c %BUILD_CONFIGURATION% -o /app/publish /p:UseAppHost=false

# Этот этап используется в рабочей среде или при запуске из VS в обычном режиме (по умолчанию, когда конфигурация отладки не используется)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TrueRate.Gateway.Api.dll"]