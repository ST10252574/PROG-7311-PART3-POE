FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["SabeinGLMS.Web/SabeinGLMS.Web.csproj", "SabeinGLMS.Web/"]
RUN dotnet restore "SabeinGLMS.Web/SabeinGLMS.Web.csproj"
COPY . .
WORKDIR "/src/SabeinGLMS.Web"
RUN dotnet build "SabeinGLMS.Web.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "SabeinGLMS.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SabeinGLMS.Web.dll"]
