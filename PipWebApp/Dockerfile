FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["PipWebApp.csproj", "."]
RUN dotnet restore "PipWebApp.csproj"
COPY . .
RUN test -f Views/Home/Index.cshtml && test -f Views/Shared/Error.cshtml
RUN dotnet publish "PipWebApp.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://0.0.0.0:10000
ENV DISABLE_HTTPS_REDIRECT=true
EXPOSE 10000
COPY --from=build /app/publish .
COPY --from=build /src/Views ./Views
ENTRYPOINT ["sh", "-c", "dotnet PipWebApp.dll --urls http://0.0.0.0:${PORT:-10000}"]
