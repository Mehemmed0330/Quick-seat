#Build section
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /app
COPY . .

RUN dotnet restore
RUN dotnet publish --no-restore -o out -c Release


#Run section
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app/out .
ENTRYPOINT ["dotnet","RestAPI.dll","--environment=Development"]