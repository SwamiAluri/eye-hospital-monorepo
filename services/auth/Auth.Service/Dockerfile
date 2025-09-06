# Use .NET 7.0 SDK for build stage (since project is net7.0)
FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore "Auth.Service.csproj"
RUN dotnet publish "Auth.Service.csproj" -c Release -o /app/publish

# Use .NET 7.0 ASP.NET runtime for final image
FROM mcr.microsoft.com/dotnet/aspnet:7.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:80
EXPOSE 80
ENTRYPOINT ["dotnet", "Auth.Service.dll"]
