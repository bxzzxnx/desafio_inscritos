FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/Desafio.Api/Desafio.Api.csproj", "src/Desafio.Api/"]
COPY ["src/Desafio.Application/Desafio.Application.csproj", "src/Desafio.Application/"]
COPY ["src/Desafio.Domain/Desafio.Domain.csproj", "src/Desafio.Domain/"]
COPY ["src/Desafio.Infrastructure/Desafio.Infrastructure.csproj", "src/Desafio.Infrastructure/"]
RUN dotnet restore "src/Desafio.Api/Desafio.Api.csproj"
COPY . .
WORKDIR "/src/src/Desafio.Api"
RUN dotnet build "./Desafio.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Desafio.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Desafio.Api.dll"]
