# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy solution and project files for layer caching of package restore
COPY SoundSystem.sln ./
COPY Model/Model.csproj Model/
COPY Persistent/Persistent.csproj Persistent/
COPY SoundSystem/SoundSystem.csproj SoundSystem/

RUN dotnet restore SoundSystem.sln

# Copy the rest of the source
COPY Model/ Model/
COPY Persistent/ Persistent/
COPY SoundSystem/ SoundSystem/

# Publish the web app
RUN dotnet publish SoundSystem/SoundSystem.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

# Copy static asset folders not included by dotnet publish
RUN cp -r SoundSystem/Content /app/publish/Content \
    && cp -r SoundSystem/Scripts /app/publish/Scripts \
    && cp -r SoundSystem/fonts /app/publish/fonts

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Create required static file directories
RUN mkdir -p /app/Content/Uploads \
    && mkdir -p /app/Scripts \
    && mkdir -p /app/fonts \
    && mkdir -p /app/Areas/Admin/Content

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 8080

ENTRYPOINT ["dotnet", "SoundSystem.dll"]
