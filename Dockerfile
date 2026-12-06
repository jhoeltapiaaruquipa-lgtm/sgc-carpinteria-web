# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY SGC.Web/SGC.Web.csproj SGC.Web/
RUN dotnet restore SGC.Web/SGC.Web.csproj

COPY SGC.Web/ SGC.Web/
RUN dotnet publish SGC.Web/SGC.Web.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

ENV PORT=8080
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "SGC.Web.dll"]
