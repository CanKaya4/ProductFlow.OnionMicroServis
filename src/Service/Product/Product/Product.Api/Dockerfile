FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080


RUN apt-get update && apt-get install -y libgssapi-krb5-2 && rm -rf /var/lib/apt/lists/*

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src


COPY ["src/Service/Product/Product/Product.Api/Product.Api.csproj", "src/Service/Product/Product/Product.Api/"]
COPY ["src/Service/Product/Product/Product.Infrastructure/Product.Infrastructure.csproj", "src/Service/Product/Product/Product.Infrastructure/"]
COPY ["src/Service/Product/Product/Product.Application/Product.Application.csproj", "src/Service/Product/Product/Product.Application/"]
COPY ["src/Service/Product/Product/Product.Domain/Product.Domain.csproj", "src/Service/Product/Product/Product.Domain/"]


RUN dotnet restore "src/Service/Product/Product/Product.Api/Product.Api.csproj"


COPY . .
WORKDIR "/src/src/Service/Product/Product/Product.Api"
RUN dotnet build "Product.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Product.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Product.Api.dll"]