# Reports function - dev

## Run locally (without container)
dotnet build
func start --verbose   # using Azure Functions Core Tools (install required)

## Run in container (local)
docker build -t eye/reports:dev .
docker run -e AzureWebJobsStorage="UseDevelopmentStorage=true" -p 7075:80 eye/reports:dev
