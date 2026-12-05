# ==============================================================================
# STAGE 1: BUILD (Uses the full .NET SDK to compile your C# code)
# ==============================================================================

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy only the project file first and restore NuGet packages (optimizes Docker layer caching)
COPY backend.csproj .
RUN dotnet restore

# Copy the rest of the source code and compile into a Release folder
COPY Program.cs .
RUN dotnet publish -c Release -o /app

# ==============================================================================
# STAGE 2: RUNTIME (Uses the tiny ASP.NET Runtime image to run the compiled app)
# ==============================================================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Copy only the compiled binaries from Stage 1 (leaves behind the heavy SDK)
COPY --from=build /app .

# Document that the container listens on port 5000
EXPOSE 5000

# Start the compiled C# application
ENTRYPOINT ["dotnet", "backend.dll"]
