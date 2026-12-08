FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY DACSN_Stack.csproj ./
RUN dotnet restore DACSN_Stack.csproj

COPY . .
RUN dotnet publish DACSN_Stack.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENV PORT=80
EXPOSE 80

ENTRYPOINT ["dotnet", "DACSN_Stack.dll"]
