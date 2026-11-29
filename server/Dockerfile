FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Nasty.Server/Nasty.Server.csproj Nasty.Server/
RUN dotnet restore Nasty.Server/Nasty.Server.csproj
COPY Nasty.Server/ Nasty.Server/
RUN dotnet publish Nasty.Server/Nasty.Server.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_HTTP_PORTS=5080
EXPOSE 5080
USER app
ENTRYPOINT ["dotnet", "Nasty.Server.dll"]
