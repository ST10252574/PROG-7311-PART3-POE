FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["SabeinGLMS.API/SabeinGLMS.API.csproj", "SabeinGLMS.API/"]
RUN dotnet restore "SabeinGLMS.API/SabeinGLMS.API.csproj"
COPY . .
WORKDIR "/src/SabeinGLMS.API"
RUN dotnet build "SabeinGLMS.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "SabeinGLMS.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
RUN mkdir -p wwwroot/uploads/contracts
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SabeinGLMS.API.dll"]
