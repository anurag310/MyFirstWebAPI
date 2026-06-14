###See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.
##
###Depending on the operating system of the host machines(s) that will build or run the containers, the image specified in the FROM statement may need to be changed.
###For more information, please see https://aka.ms/containercompat
##
##FROM mcr.microsoft.com/dotnet/aspnet:8.0-nanoserver-1809 AS base
##WORKDIR /app
##EXPOSE 8080
##EXPOSE 8081
##
##FROM mcr.microsoft.com/dotnet/sdk:8.0-nanoserver-1809 AS build
##ARG BUILD_CONFIGURATION=Release
##WORKDIR /src
##COPY ["MyFirstWebAPI/MyFirstWebAPI.csproj", "MyFirstWebAPI/"]
##RUN dotnet restore "./MyFirstWebAPI/MyFirstWebAPI.csproj"
##COPY . .
##WORKDIR "/src/MyFirstWebAPI"
##RUN dotnet build "./MyFirstWebAPI.csproj" -c %BUILD_CONFIGURATION% -o /app/build
##
##FROM build AS publish
##ARG BUILD_CONFIGURATION=Release
##RUN dotnet publish "./MyFirstWebAPI.csproj" -c %BUILD_CONFIGURATION% -o /app/publish /p:UseAppHost=false
##
##FROM base AS final
##WORKDIR /app
##COPY --from=publish /app/publish .
##ENTRYPOINT ["dotnet", "MyFirstWebAPI.dll"]
#
#
#FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
#
#WORKDIR /app
#
#EXPOSE 8080
#
#FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
#
#WORKDIR /src
#
#COPY . .
#
#RUN dotnet restore
#
#RUN dotnet publish -c Release -o /app/publish
#
#FROM base AS final
#
#WORKDIR /app
#
#COPY --from=build /app/publish .
#
#ENTRYPOINT ["dotnet","MyFirstWebAPI.dll"]

version: '3.8'

services:

  api:
    build:
      context: .
      dockerfile: Dockerfile
    container_name: employee-api

    ports:
      - "8080:8080"

    depends_on:
      - sqlserver

    environment:
      - ConnectionStrings__DefaultConnection=Server=sqlserver;Database=EmployeeDB;User Id=sa;Password=Password@123;TrustServerCertificate=True;Encrypt=False

  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest

    container_name: employee-sql

    environment:
      ACCEPT_EULA: "Y"
      MSSQL_SA_PASSWORD: "Password@123"

    ports:
      - "1433:1433"

    volumes:
      - sql_data:/var/opt/mssql

volumes:
  sql_data: