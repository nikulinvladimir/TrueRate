FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080


# Этот этап используется для сборки проекта службы
FROM mcr.microsoft.com/dotnet/sdk:8.0-windowsservercore-ltsc2019 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["TrueRate.DataBaseMigration.Api/TrueRate.DataBaseMigration.Api.csproj", "TrueRate.DataBaseMigration.Api/"]
COPY ["TrueCode.CurrencyService.Persistence/TrueCode.CurrencyService.Persistence.csproj", "TrueCode.CurrencyService.Persistence/"]
COPY ["TrueRate.CurrencyService.Domain/TrueRate.CurrencyService.Domain.csproj", "TrueRate.CurrencyService.Domain/"]
COPY ["TrueRate.FinanceService.Infrastructure/TrueRate.FinanceService.Infrastructure.csproj", "TrueRate.FinanceService.Infrastructure/"]
COPY ["TrueRate.FinanceService.Application/TrueRate.FinanceService.Application.csproj", "TrueRate.FinanceService.Application/"]
COPY ["TrueRate.Common/TrueRate.Common.csproj", "TrueRate.Common/"]
COPY ["TrueRate.FinanceService.Domain/TrueRate.FinanceService.Domain.csproj", "TrueRate.FinanceService.Domain/"]
COPY ["TrueRate.UserService.Infrastruction/TrueRate.UserService.Infrastruction.csproj", "TrueRate.UserService.Infrastruction/"]
COPY ["TrueRate.UserService.Application/TrueRate.UserService.Application.csproj", "TrueRate.UserService.Application/"]
COPY ["TrueRate.UserService.Domain/TrueRate.UserService.Domain.csproj", "TrueRate.UserService.Domain/"]
RUN dotnet restore "./TrueRate.DataBaseMigration.Api/TrueRate.DataBaseMigration.Api.csproj"
COPY . .
WORKDIR "/src/TrueRate.DataBaseMigration.Api"
RUN dotnet build "./TrueRate.DataBaseMigration.Api.csproj" -c %BUILD_CONFIGURATION% -o /app/build

# Этот этап используется для публикации проекта службы, который будет скопирован на последний этап
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./TrueRate.DataBaseMigration.Api.csproj" -c %BUILD_CONFIGURATION% -o /app/publish /p:UseAppHost=false

# Этот этап используется в рабочей среде или при запуске из VS в обычном режиме (по умолчанию, когда конфигурация отладки не используется)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TrueRate.DataBaseMigration.Api.dll"]