FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["finalproject.csproj", "."]
RUN dotnet restore "finalproject.csproj"
COPY . .
RUN dotnet build "finalproject.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "finalproject.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "finalproject.dll"]