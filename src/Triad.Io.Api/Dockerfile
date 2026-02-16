FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Triad.Io.sln ./
COPY src/Triad.Io.Domain/Triad.Io.Domain.csproj src/Triad.Io.Domain/
COPY src/Triad.Io.Api/Triad.Io.Api.csproj src/Triad.Io.Api/
RUN dotnet restore src/Triad.Io.Api/Triad.Io.Api.csproj

COPY src/ src/
RUN dotnet publish src/Triad.Io.Api/Triad.Io.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Triad.Io.Api.dll"]


