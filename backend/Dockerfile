FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src
COPY AgentTaskBoard.Api/AgentTaskBoard.Api.csproj AgentTaskBoard.Api/
RUN dotnet restore AgentTaskBoard.Api/AgentTaskBoard.Api.csproj
COPY AgentTaskBoard.Api/ AgentTaskBoard.Api/
RUN dotnet publish AgentTaskBoard.Api/AgentTaskBoard.Api.csproj -c Release -o /out --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS runtime
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=5080
RUN mkdir -p /app/data && chown $APP_UID /app/data
COPY --from=build /out .
USER $APP_UID
EXPOSE 5080
ENTRYPOINT ["dotnet", "AgentTaskBoard.Api.dll"]
