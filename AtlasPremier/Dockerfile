# 1. Use the .NET 10 SDK to build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["AtlasPremier.csproj", "./"]
RUN dotnet restore "./AtlasPremier.csproj"

COPY . .
RUN dotnet build "AtlasPremier.csproj" -c Release -o /app/build

# 2. Use the .NET 10 SDK to publish
FROM build AS publish
RUN dotnet publish "AtlasPremier.csproj" -c Release -o /app/publish

# 3. Use the .NET 10 Runtime to run
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
# .NET listens on 8080 in containers
EXPOSE 8080
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AtlasPremier.dll"]
