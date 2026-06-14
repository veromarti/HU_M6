FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY HU_M6.sln ./
COPY src/HU_M6.Domain/HU_M6.Domain.csproj src/HU_M6.Domain/
COPY src/HU_M6.Application/HU_M6.Application.csproj src/HU_M6.Application/
COPY src/HU_M6.Infrastructure/HU_M6.Infrastructure.csproj src/HU_M6.Infrastructure/
COPY src/HU_M6.Api/HU_M6.Api.csproj src/HU_M6.Api/
COPY tests/HU_M6.Tests/HU_M6.Tests.csproj tests/HU_M6.Tests/
RUN dotnet restore HU_M6.sln
COPY . .
RUN dotnet publish src/HU_M6.Api/HU_M6.Api.csproj -c Release -o /app/publish

FROM runtime AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "HU_M6.Api.dll"]
