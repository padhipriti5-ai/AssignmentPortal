
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["AssignmentPortal.API.csproj", "./"]
RUN dotnet restore "AssignmentPortal.API.csproj"

COPY . .
RUN dotnet publish "AssignmentPortal.API.csproj" -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 10000

ENTRYPOINT ["sh", "-c", "dotnet AssignmentPortal.API.dll --urls http://0.0.0.0:${PORT:-10000}"]

