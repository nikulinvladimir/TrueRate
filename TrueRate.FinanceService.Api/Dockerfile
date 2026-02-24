FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080


FROM mcr.microsoft.com/dotnet/sdk:8.0-windowsservercore-ltsc2019 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["TrueRate.FinanceService.Api/TrueRate.FinanceService.Api.csproj", "TrueRate.FinanceService.Api/"]
COPY ["TrueRate.FinanceService.Infrastructure/TrueRate.FinanceService.Infrastructure.csproj", "TrueRate.FinanceService.Infrastructure/"]
COPY ["TrueRate.FinanceService.Application/TrueRate.FinanceService.Application.csproj", "TrueRate.FinanceService.Application/"]
COPY ["TrueRate.Common/TrueRate.Common.csproj", "TrueRate.Common/"]
COPY ["TrueRate.FinanceService.Domain/TrueRate.FinanceService.Domain.csproj", "TrueRate.FinanceService.Domain/"]
RUN dotnet restore "./TrueRate.FinanceService.Api/TrueRate.FinanceService.Api.csproj"
COPY . .
WORKDIR "/src/TrueRate.FinanceService.Api"
RUN dotnet build "./TrueRate.FinanceService.Api.csproj" -c %BUILD_CONFIGURATION% -o /app/build


FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./TrueRate.FinanceService.Api.csproj" -c %BUILD_CONFIGURATION% -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TrueRate.FinanceService.Api.dll"]