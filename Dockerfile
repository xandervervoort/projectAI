# ---------- BUILD STAGE ----------
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY *.sln .
COPY DAL/*.csproj DAL/
COPY BL/*.csproj BL/
COPY Domain/*.csproj Domain/
COPY UI-MVC/*.csproj UI-MVC/

RUN dotnet restore

COPY DAL/ DAL/
COPY BL/ BL/
COPY Domain/ Domain/
COPY UI-MVC/ UI-MVC/
COPY Prompts/ Prompts/

RUN apt-get update && \
    apt-get install -y curl && \
    curl -fsSL https://deb.nodesource.com/setup_20.x | bash - && \
    apt-get install -y nodejs

WORKDIR /src/UI-MVC
RUN npm ci
RUN npm run build

WORKDIR /src
RUN dotnet publish UI-MVC/UI-MVC.csproj -c Release -o /app /p:CompressionEnabled=false

# ---------- RUNTIME STAGE ----------
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

COPY --from=build /app .
COPY --from=build /src/Prompts /app/Prompts

EXPOSE 8080

ENTRYPOINT ["dotnet", "UI-MVC.dll"]