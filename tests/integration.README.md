# Integration Test Skeleton

# Example: Use docker-compose to spin up Postgres and the function Docker image, then run integration tests.

# docker-compose.integration.yml (example):
version: '3.8'
services:
  postgres:
    image: postgres:15
    environment:
      POSTGRES_USER: test
      POSTGRES_PASSWORD: test
      POSTGRES_DB: testdb
    ports:
      - 5433:5432
  appointments:
    image: <ACR_LOGIN>/appointments:test
    environment:
      - ConnectionStrings__Default=Host=postgres;Username=test;Password=test;Database=testdb
    depends_on:
      - postgres
    ports:
      - 8081:80

# Integration test runner would call endpoints on http://localhost:8081
