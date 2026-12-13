# Stage 1: ASP.NET Core runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base

WORKDIR /app

ENV ASPNETCORE_URLS=http://+:10000

EXPOSE 10000


# Stage 2: Build application
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY ["Portfolio.API/Portfolio.API.csproj", "Portfolio.API/"]
COPY ["Portfolio.Application/Portfolio.Application.csproj", "Portfolio.Application/"]
COPY ["Portfolio.Domain/Portfolio.Domain.csproj", "Portfolio.Domain/"]
COPY ["Portfolio.Infrastructure/Portfolio.Infrastructure.csproj", "Portfolio.Infrastructure/"]

RUN dotnet restore "Portfolio.API/Portfolio.API.csproj"

COPY . .

WORKDIR /src/Portfolio.API

RUN dotnet publish "Portfolio.API.csproj" -c Release -o /app/publish /p:UseAppHost=false


# Stage 3: Production image
FROM base AS final

WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "Portfolio.API.dll"]