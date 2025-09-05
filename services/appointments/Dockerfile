# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore "Appointments.Function/Appointments.Function.csproj"
RUN dotnet publish "Appointments.Function/Appointments.Function.csproj" -c Release -o /app/publish

# Runtime stage - Azure Functions isolated worker base image
FROM mcr.microsoft.com/azure-functions/dotnet-isolated:4-dotnet-isolated8.0
WORKDIR /home/site/wwwroot
COPY --from=build /app/publish .
ENV AzureWebJobsScriptRoot=/home/site/wwwroot
ENV AzureFunctionsJobHost__Logging__Console__IsEnabled=true
# set ENTRYPOINT if required by image (base image handles host startup)
