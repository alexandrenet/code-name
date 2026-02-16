FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY code-name.sln ./
COPY src/CodeName.Domain/CodeName.Domain.csproj src/CodeName.Domain/
COPY src/CodeName.Api/CodeName.Api.csproj src/CodeName.Api/
RUN dotnet restore src/CodeName.Api/CodeName.Api.csproj

COPY src/ src/
RUN dotnet publish src/CodeName.Api/CodeName.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CodeName.Api.dll"]
