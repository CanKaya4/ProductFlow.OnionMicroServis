FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080


USER root
RUN apt-get update && apt-get install -y libgssapi-krb5-2 && rm -rf /var/lib/apt/lists/*
USER app 


FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src


COPY ["src/Service/Auth/Auth/Auth.API/Auth.API.csproj", "src/Service/Auth/Auth/Auth.API/"]
COPY ["src/Service/Auth/Auth/Auth.Infrastructure/Auth.Infrastructure.csproj", "src/Service/Auth/Auth/Auth.Infrastructure/"]
COPY ["src/Service/Auth/Auth/Auth.Application/Auth.Application.csproj", "src/Service/Auth/Auth/Auth.Application/"]
COPY ["src/Service/Auth/Auth/Auth.Domain/Auth.Domain.csproj", "src/Service/Auth/Auth/Auth.Domain/"]

RUN dotnet restore "src/Service/Auth/Auth/Auth.API/Auth.API.csproj"
COPY . .
WORKDIR "/src/src/Service/Auth/Auth/Auth.API"
RUN dotnet build "Auth.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Auth.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Auth.API.dll"]