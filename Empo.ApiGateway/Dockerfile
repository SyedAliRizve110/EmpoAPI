FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["Empo.ApiGateway/Empo.ApiGateway.csproj", "Empo.ApiGateway/"]
COPY ["Empo.EmloyeeService.Api/Empo.EmloyeeService.Api.csproj", "Empo.EmloyeeService.Api/"]
COPY ["Empo.EmployeeService.Application/Empo.EmployeeService.Application.csproj", "Empo.EmployeeService.Application/"]
COPY ["Empo.EmployeeService.Domain/Empo.EmployeeService.Domain.csproj", "Empo.EmployeeService.Domain/"]
COPY ["Empo.EmployeeService.Infrastructure/Empo.EmployeeService.Infrastructure.csproj", "Empo.EmployeeService.Infrastructure/"]
COPY ["Empo.MediaService.Api/Empo.MediaService.Api.csproj", "Empo.MediaService.Api/"]
COPY ["Empo.MediaService.Application/Empo.MediaService.Application.csproj", "Empo.MediaService.Application/"]
COPY ["Empo.MediaService.Infrastructure/Empo.MediaService.Infrastructure.csproj", "Empo.MediaService.Infrastructure/"]
COPY ["Empo.BuildingBlocks.Application/Empo.BuildingBlocks.Application.csproj", "Empo.BuildingBlocks.Application/"]
COPY ["Empo.BuildingBlocks.Domain/Empo.BuildingBlocks.Domain.csproj", "Empo.BuildingBlocks.Domain/"]
COPY ["Empo.BuildingBlocks.Infrastructure/Empo.BuildingBlocks.Infrastructure.csproj", "Empo.BuildingBlocks.Infrastructure/"]

RUN dotnet restore "./Empo.ApiGateway/Empo.ApiGateway.csproj"
COPY . .
WORKDIR "/src/Empo.ApiGateway"
RUN dotnet publish "./Empo.ApiGateway.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["sh", "-c", "dotnet Empo.ApiGateway.dll --urls http://0.0.0.0:${PORT:-8080}"]
