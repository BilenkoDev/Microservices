FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

# ./ is WORKDIR /app, working directory insude docker image
WORKDIR /app 


# Copy solution files from file system to docker (file system ./) image
COPY Carsties.slnx ./
COPY src/AuctionService/AuctionService.csproj ./src/AuctionService/
COPY src/Contracts/Contracts.csproj ./src/Contracts/

# Restore package deps
RUN dotnet restore ./src/AuctionService/AuctionService.csproj

# Copy outputted files
# COPY src/AuctionService src/AuctionService
# COPY src/Contracts src/Contracts
COPY . .
# WORKDIR /app/src/AuctionService
RUN dotnet publish ./src/AuctionService/AuctionService.csproj -c Release -o /app/publish

# Build runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
EXPOSE 80
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "AuctionService.dll"]