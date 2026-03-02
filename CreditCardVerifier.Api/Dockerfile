FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["CreditCardVerifier.Api/CreditCardVerifier.Api.csproj", "CreditCardVerifier.Api/"]
COPY ["CreditCardVerifier.Application/CreditCardVerifier.Application.csproj", "CreditCardVerifier.Application/"]
COPY ["CreditCardVerifier.Domain/CreditCardVerifier.Domain.csproj", "CreditCardVerifier.Domain/"]
COPY ["CreditCardVerifier.Infrastructure/CreditCardVerifier.Infrastructure.csproj", "CreditCardVerifier.Infrastructure/"]
RUN dotnet restore "CreditCardVerifier.Api/CreditCardVerifier.Api.csproj"
COPY . .
WORKDIR "/src/CreditCardVerifier.Api"
RUN dotnet build "CreditCardVerifier.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "CreditCardVerifier.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CreditCardVerifier.Api.dll"]
