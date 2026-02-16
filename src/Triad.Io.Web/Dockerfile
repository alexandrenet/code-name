FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Triad.Io.sln ./
COPY src/Triad.Io.Domain/Triad.Io.Domain.csproj src/Triad.Io.Domain/
COPY src/Triad.Io.Web/Triad.Io.Web.csproj src/Triad.Io.Web/
RUN dotnet restore src/Triad.Io.Web/Triad.Io.Web.csproj

COPY src/ src/
RUN dotnet publish src/Triad.Io.Web/Triad.Io.Web.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Triad.Io.Web.dll"]


