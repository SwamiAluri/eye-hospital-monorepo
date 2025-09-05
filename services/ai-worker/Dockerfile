FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["AiWorker.Worker/AiWorker.Worker.csproj", "AiWorker.Worker/"]
RUN dotnet restore "AiWorker.Worker/AiWorker.Worker.csproj"
COPY . .
WORKDIR "/src/AiWorker.Worker"
RUN dotnet build "AiWorker.Worker.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "AiWorker.Worker.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AiWorker.Worker.dll"]
