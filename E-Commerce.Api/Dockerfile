FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 9090
EXPOSE 9091

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["E-Commerce.Api/E-Commerce.AccountService.Api.csproj", "E-Commerce.Api/"]
RUN dotnet restore "E-Commerce.Api/E-Commerce.AccountService.Api.csproj"

COPY . .
WORKDIR "/src/E-Commerce.Api"

RUN dotnet build "E-Commerce.AccountService.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "E-Commerce.AccountService.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

ENV POSTGRES_HOST=localhost
ENV POSTGRES_PASSWORD=admin
ENV POSTGRES_USER=postgres
ENV POSTGRES_DB=E-Commerce.Users
ENV POSTGRES_PORT=5432

ENTRYPOINT ["dotnet", "E-Commerce.AccountService.Api.dll"]