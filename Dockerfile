# ---------- build ----------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY LinearFactory.Domain/LinearFactory.Domain.csproj LinearFactory.Domain/
COPY LinearFactory.Application/LinearFactory.Application.csproj LinearFactory.Application/
COPY LinearFactory.Infrastructure/LinearFactory.Infrastructure.csproj LinearFactory.Infrastructure/
COPY LinearFactory.Api/LinearFactory.Api.csproj LinearFactory.Api/
RUN dotnet restore LinearFactory.Api/LinearFactory.Api.csproj

COPY LinearFactory.Domain/ LinearFactory.Domain/
COPY LinearFactory.Application/ LinearFactory.Application/
COPY LinearFactory.Infrastructure/ LinearFactory.Infrastructure/
COPY LinearFactory.Api/ LinearFactory.Api/
RUN dotnet publish LinearFactory.Api/LinearFactory.Api.csproj -c Release -o /app --no-restore

# ---------- runtime ----------
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .

ENV ASPNETCORE_ENVIRONMENT=Production \
    ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "LinearFactory.Api.dll"]
