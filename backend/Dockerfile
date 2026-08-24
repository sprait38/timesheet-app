FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY Timesheet.Api/Timesheet.Api.csproj .
RUN dotnet restore
COPY . .
RUN dotnet publish Timesheet.Api/Timesheet.Api.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "Timesheet.Api.dll"]