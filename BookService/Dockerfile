# Publish the site to obj/Docker/publish first.
# The connection string must point at a SQL Server the container can reach: LocalDB does not run here.
FROM mcr.microsoft.com/dotnet/framework/aspnet:4.8.1
ARG source
WORKDIR /inetpub/wwwroot
COPY ${source:-obj/Docker/publish} .
