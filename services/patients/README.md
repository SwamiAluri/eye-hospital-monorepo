# Patients function - dev

## Run locally (without container)
dotnet build
func start --verbose   # using Azure Functions Core Tools (install required)

## Run in container (local)
docker build -t eye/patients:dev .
docker run -e AzureWebJobsStorage="UseDevelopmentStorage=true" -p 7073:80 eye/patients:dev
