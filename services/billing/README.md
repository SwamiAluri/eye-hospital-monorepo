# Billing function - dev

## Run locally (without container)
dotnet build
func start --verbose   # using Azure Functions Core Tools (install required)

## Run in container (local)
docker build -t eye/billing:dev .
docker run -e AzureWebJobsStorage="UseDevelopmentStorage=true" -p 7074:80 eye/billing:dev
