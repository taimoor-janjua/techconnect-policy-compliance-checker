FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["PrivacyNotice.Api/PrivacyNotice.Api.csproj", "PrivacyNotice.Api/"]
COPY ["nuget.config", "."]
RUN dotnet restore "PrivacyNotice.Api/PrivacyNotice.Api.csproj"
COPY . .
WORKDIR "/src/PrivacyNotice.Api"
RUN dotnet build "PrivacyNotice.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "PrivacyNotice.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PrivacyNotice.Api.dll"]
