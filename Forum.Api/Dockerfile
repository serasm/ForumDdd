#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:5.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:5.0 AS build
WORKDIR /src
COPY ["Forum.Api/Forum.Api.csproj", "Forum.Api/"]
RUN dotnet restore "Forum.Api/Forum.Api.csproj"
COPY . .
WORKDIR "/src/Forum.Api"
RUN dotnet build "Forum.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Forum.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Forum.Api.dll"]