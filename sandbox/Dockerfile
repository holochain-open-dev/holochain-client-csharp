# The HoloNET sandbox on its own: the service, the page and a Holochain conductor. Build from the repository root:
#   docker build -f sandbox/Dockerfile -t holonet-sandbox .
#   docker run -p 5000:5000 holonet-sandbox
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
COPY sandbox/HoloNET.Sandbox /src/HoloNET.Sandbox
RUN dotnet publish /src/HoloNET.Sandbox -c Release -o /app -p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENV HOLONET_CONDUCTOR_FOLDER=/opt/conductor SANDBOX_STATE_DIR=/tmp/holonet-sandbox
# Downloads the conductor (HoloNET checks its SHA-256), starts it and makes a real call, so an image that cannot work is never built.
RUN timeout 180 dotnet HoloNET.Sandbox.dll --check && chmod -R a+rX /opt/conductor && rm -rf /tmp/holonet-sandbox
USER $APP_UID
EXPOSE 5000
CMD ["sh", "-c", "ASPNETCORE_URLS=http://0.0.0.0:${PORT:-5000} exec dotnet HoloNET.Sandbox.dll"]
