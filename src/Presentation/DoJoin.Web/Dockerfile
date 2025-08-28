# Base image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

# Build image
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy project files and restore dependencies
COPY ["src/Presentation/DoJoin.Web/DoJoin.Web.csproj", "src/Presentation/DoJoin.Web/"]
COPY ["src/Libraries/DoJoin.Core/DoJoin.Core.csproj", "src/Libraries/DoJoin.Core/"]
COPY ["src/Libraries/DoJoin.Data/DoJoin.Data.csproj", "src/Libraries/DoJoin.Data/"]
COPY ["src/Libraries/DoJoin.Services/DoJoin.Services.csproj", "src/Libraries/DoJoin.Services/"]
COPY ["src/Presentation/DoJoin.Web.Framework/DoJoin.Web.Framework.csproj", "src/Presentation/DoJoin.Web.Framework/"]

RUN dotnet restore "src/Presentation/DoJoin.Web/DoJoin.Web.csproj"

# Copy the full source tree and build the application
COPY . . 
WORKDIR "/src/src/Presentation/DoJoin.Web"
RUN dotnet build "DoJoin.Web.csproj" -c $BUILD_CONFIGURATION -o /app/build

# 🔧 Updated plugin build step
WORKDIR /src/src/Plugins
RUN find . -name "*.csproj" -exec dotnet build {} -c Release \;

# Publish the application
WORKDIR /src/src/Presentation/DoJoin.Web
RUN dotnet publish "DoJoin.Web.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Final stage: Set up the runtime environment
FROM base AS final
WORKDIR /app

# Copy the published application
COPY --from=build /app/publish .

# Copy additional required directories
COPY src/Presentation/DoJoin.Web/Views /app/Views
COPY src/Presentation/DoJoin.Web/Themes /app/Themes
COPY src/Presentation/DoJoin.Web/wwwroot /app/wwwroot
COPY src/Presentation/DoJoin.Web/App_Data /app/App_Data

ENTRYPOINT ["dotnet", "DoJoin.Web.dll"]
