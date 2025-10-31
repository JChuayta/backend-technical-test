FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /app

COPY Payments.Domain/ ./Payments.Domain/
COPY Payments.Application/ ./Payments.Application/
COPY Payments.Infrastructure/ ./Payments.Infrastructure/
COPY Payments.API/ ./Payments.API/
COPY Payments.sln ./

RUN dotnet restore Payments.sln
RUN dotnet build Payments.sln --configuration Release --no-restore

RUN dotnet publish Payments.API/Payments.API.csproj --configuration Release --no-build --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime

WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 5000
EXPOSE 5001

HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
  CMD curl -f http://localhost:5000/health || exit 1

ENTRYPOINT ["dotnet", "Payments.API.dll"]
