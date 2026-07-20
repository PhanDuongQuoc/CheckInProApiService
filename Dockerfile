FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY CheckInProApiService.csproj ./
RUN dotnet restore CheckInProApiService.csproj

COPY . ./
RUN dotnet publish CheckInProApiService.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY --from=build /app/publish ./

ENV ASPNETCORE_ENVIRONMENT=Production

CMD ["sh", "-c", "dotnet CheckInProApiService.dll --urls http://0.0.0.0:${PORT:-10000}"]
