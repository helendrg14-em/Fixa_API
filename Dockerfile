FROM mcr.microsoft.com/dotnet/sdk:10.0 AS compilar
WORKDIR /src
COPY Fixa.Api/Fixa.Api.csproj Fixa.Api/
RUN dotnet restore Fixa.Api/Fixa.Api.csproj
COPY Fixa.Api/ Fixa.Api/
RUN dotnet publish Fixa.Api/Fixa.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=compilar /app .
ENV ASPNETCORE_HTTP_PORTS=10000 \
    ASPNETCORE_ENVIRONMENT=Production
EXPOSE 10000
USER $APP_UID
ENTRYPOINT ["dotnet", "Fixa.Api.dll"]
