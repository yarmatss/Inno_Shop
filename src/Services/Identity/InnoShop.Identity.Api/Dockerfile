# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Directory.Packages.props", "."]
COPY ["src/Services/Identity/InnoShop.Identity.Api/InnoShop.Identity.Api.csproj", "src/Services/Identity/InnoShop.Identity.Api/"]
COPY ["src/Shared/InnoShop.Shared/InnoShop.Shared.csproj", "src/Shared/InnoShop.Shared/"]
COPY ["src/Services/Identity/InnoShop.Identity.Application/InnoShop.Identity.Application.csproj", "src/Services/Identity/InnoShop.Identity.Application/"]
COPY ["src/Services/Identity/InnoShop.Identity.Domain/InnoShop.Identity.Domain.csproj", "src/Services/Identity/InnoShop.Identity.Domain/"]
COPY ["src/Services/Identity/InnoShop.Identity.Infrastructure/InnoShop.Identity.Infrastructure.csproj", "src/Services/Identity/InnoShop.Identity.Infrastructure/"]
RUN dotnet restore "./src/Services/Identity/InnoShop.Identity.Api/InnoShop.Identity.Api.csproj"
COPY . .
WORKDIR "/src/src/Services/Identity/InnoShop.Identity.Api"
RUN dotnet build "./InnoShop.Identity.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./InnoShop.Identity.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "InnoShop.Identity.Api.dll"]