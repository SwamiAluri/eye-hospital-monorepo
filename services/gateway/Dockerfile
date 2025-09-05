FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Gateway.Worker/Gateway.Worker.csproj", "Gateway.Worker/"]
RUN dotnet restore "Gateway.Worker/Gateway.Worker.csproj"
COPY . .
WORKDIR "/src/Gateway.Worker"
RUN dotnet build "Gateway.Worker.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Gateway.Worker.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Gateway.Worker.dll"]
