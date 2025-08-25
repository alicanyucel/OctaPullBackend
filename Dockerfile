FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY *.sln .
COPY NTierArchitecture.Entities/*.csproj NTierArchitecture.Entities/
COPY NTierArchitecture.DataAccess/*.csproj NTierArchitecture.DataAccess/
COPY NTierArchitecture.Business/*.csproj NTierArchitecture.Business/
COPY NTierArchitecture.WebApi/*.csproj NTierArchitecture.WebApi/
RUN dotnet restore NTierArchitecture.WebApi/NTierArchitecture.WebApi.csproj
COPY . .
WORKDIR /src/NTierArchitecture.WebApi
RUN dotnet publish NTierArchitecture.WebApi.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet","NTierArchitecture.WebApi.dll"]
