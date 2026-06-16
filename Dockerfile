FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY MyPortfolio.Backend.csproj ./
RUN dotnet restore MyPortfolio.Backend.csproj
COPY . .
RUN dotnet publish MyPortfolio.Backend.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "MyPortfolio.Backend.dll"]
