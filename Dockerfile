# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj files and restore dependencies
COPY ["PlanInAPI/PlanIn.API.csproj", "PlanInAPI/"]
COPY ["PlanIn.Business/PlanIn.Business.csproj", "PlanIn.Business/"]
COPY ["PlanIn.Core/PlanIn.Core.csproj", "PlanIn.Core/"]
COPY ["PlanIn.DataAccess/PlanIn.DataAccess.csproj", "PlanIn.DataAccess/"]
COPY ["PlanInEntities/PlanIn.Entities.csproj", "PlanInEntities/"]

RUN dotnet restore "PlanInAPI/PlanIn.API.csproj"

# Copy everything else and build
COPY . .
WORKDIR "/src/PlanInAPI"
RUN dotnet build "PlanIn.API.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "PlanIn.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 80
EXPOSE 443

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PlanIn.API.dll"]
