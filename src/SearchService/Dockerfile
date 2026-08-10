FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

# ./ is WORKDIR /app, working directory insude docker image
WORKDIR /app 


# Copy solution files from file system to docker (file system ./) image
COPY Carsties.slnx ./
COPY src/SearchService/SearchService.csproj ./src/SearchService/
COPY src/Contracts/Contracts.csproj ./src/Contracts/

# Restore package deps
RUN dotnet restore ./src/SearchService/SearchService.csproj

# Copy outputted files
# COPY src/SearchService src/SearchService
# COPY src/Contracts src/Contracts
COPY . .
# WORKDIR /app/src/SearchService
RUN dotnet publish ./src/SearchService/SearchService.csproj -c Release -o /app/publish

# Build runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
EXPOSE 80
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "SearchService.dll"]