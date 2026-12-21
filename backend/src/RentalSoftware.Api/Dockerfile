FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY Directory.Build.props Directory.Packages.props ./
COPY src/RentalSoftware.Domain/RentalSoftware.Domain.csproj src/RentalSoftware.Domain/
COPY src/RentalSoftware.Application/RentalSoftware.Application.csproj src/RentalSoftware.Application/
COPY src/RentalSoftware.Infrastructure/RentalSoftware.Infrastructure.csproj src/RentalSoftware.Infrastructure/
COPY src/RentalSoftware.Api/RentalSoftware.Api.csproj src/RentalSoftware.Api/

RUN dotnet restore src/RentalSoftware.Api/RentalSoftware.Api.csproj

COPY src/ src/
WORKDIR /src/src/RentalSoftware.Api
RUN dotnet publish -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:5000
EXPOSE 5000

ENTRYPOINT ["dotnet", "RentalSoftware.Api.dll"]