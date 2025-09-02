# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY Ecommerce.sln .
COPY ECommerceApi1/ECommerceApi1.csproj ./ECommerceApi1/
COPY WebApi.Data/WebApi.Data.csproj ./WebApi.Data/
COPY WebApi.Logic/WebApi.Logic.csproj ./WebApi.Logic/
COPY Web.Shared/WebApi.Shared.csproj ./Web.Shared/

# Restore dependencies
RUN dotnet restore Ecommerce.sln

# Copy all files
COPY . .

# Build and publish only the API project
WORKDIR /src/ECommerceApi1
RUN dotnet publish -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 80
ENTRYPOINT ["dotnet", "ECommerceApi1.dll"]
