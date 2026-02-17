FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/Backend/Host.Api/Host.Api.csproj", "src/Backend/Host.Api/"]
COPY ["src/Backend/Slice1.Onion/Slice1.Onion.csproj", "src/Backend/Slice1.Onion/"]
COPY ["src/Backend/Slice2.Services/Slice2.Services.csproj", "src/Backend/Slice2.Services/"]
COPY ["src/Backend/Slice3.Repository/Slice3.Repository.csproj", "src/Backend/Slice3.Repository/"]
RUN dotnet restore "src/Backend/Host.Api/Host.Api.csproj"
COPY . .
WORKDIR "/src/src/Backend/Host.Api"
RUN dotnet build "Host.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Host.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Host.Api.dll"]
