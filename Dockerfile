FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ParkManagement.slnx                                               ./
COPY ParkManagementApi/ParkManagement.Api.csproj                       ParkManagementApi/
COPY ParkManagementDomain/ParkManagement.Domain.csproj                 ParkManagementDomain/
COPY ParkMagementApplication/ParkMagement.Application.csproj           ParkMagementApplication/
COPY ParkManagementInfrastructure/ParkManagement.Infrastructure.csproj ParkManagementInfrastructure/
COPY ParkManagementTest/ParkManagement.Test.csproj                     ParkManagementTest/

RUN dotnet restore ParkManagement.slnx

COPY . .

RUN dotnet publish ParkManagementApi/ParkManagement.Api.csproj \
    -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "ParkManagement.Api.dll"]
