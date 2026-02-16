FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY code-name.sln ./
COPY src/CodeName.Domain/CodeName.Domain.csproj src/CodeName.Domain/
COPY src/CodeName.Site/CodeName.Site.csproj src/CodeName.Site/
RUN dotnet restore src/CodeName.Site/CodeName.Site.csproj

COPY src/ src/
RUN dotnet publish src/CodeName.Site/CodeName.Site.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CodeName.Site.dll"]
