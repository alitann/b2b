FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY BayiPortal.slnx ./
COPY src/BayiPortal.Domain/*.csproj src/BayiPortal.Domain/
COPY src/BayiPortal.Application/*.csproj src/BayiPortal.Application/
COPY src/BayiPortal.Infrastructure/*.csproj src/BayiPortal.Infrastructure/
COPY src/BayiPortal.Integration.Sap/*.csproj src/BayiPortal.Integration.Sap/
COPY src/BayiPortal.Api/*.csproj src/BayiPortal.Api/
RUN dotnet restore src/BayiPortal.Api/BayiPortal.Api.csproj

COPY src/ src/
RUN dotnet publish src/BayiPortal.Api/BayiPortal.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
ENTRYPOINT ["dotnet", "BayiPortal.Api.dll"]
