
# Use the official .NET 8 SDK image as a build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copy the project files and restore dependencies
COPY BurrosAPI.csproj .
RUN dotnet restore

# Copy the remaining source code and build the application
COPY . .
RUN dotnet publish -c Release -o out

# Create the final runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/out .

# Set the URL the app will listen on
ENV ASPNETCORE_URLS=http://+:8080

# Expose the port
EXPOSE 8080

# Set the entry point for the container
ENTRYPOINT ["dotnet", "BurrosAPI.dll"]
