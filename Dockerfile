FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["Forum.csproj", "."]
RUN dotnet restore "Forum.csproj"

COPY . .

RUN dotnet build "Forum.csproj" -c Release -o /app/build --no-restore

FROM build AS publish
RUN dotnet publish "Forum.csproj" -c Release -o /app/publish /p:UseAppHost=false 

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080

COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "Forum.dll"]