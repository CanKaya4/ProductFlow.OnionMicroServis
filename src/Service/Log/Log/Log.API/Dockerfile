FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/Service/Log/Log/Log.API/Log.API.csproj", "src/Service/Log/Log/Log.API/"]
COPY ["src/Service/Log/Log/Log.Infrastructure/Log.Infrastructure.csproj", "src/Service/Log/Log/Log.Infrastructure/"]
COPY ["src/Service/Log/Log/Log.Application/Log.Application.csproj", "src/Service/Log/Log/Log.Application/"]
COPY ["src/Service/Log/Log/Log.Domain/Log.Domain.csproj", "src/Service/Log/Log/Log.Domain/"]

RUN dotnet restore "src/Service/Log/Log/Log.API/Log.API.csproj"
COPY . .
WORKDIR "/src/src/Service/Log/Log/Log.API"
RUN dotnet build "Log.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Log.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Log.API.dll"]