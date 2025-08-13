# 1. Build Aşaması
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Önce tüm proje dosyalarını konteynerin içine kopyala
COPY . .

# Projeyi tek bir komutla yayınla. 
# Bu komut, restore işlemini otomatik olarak yapar ve NETSDK1064 hatasını önler.
RUN dotnet publish "src/ContactService/ContactService.API/ContactService.API.csproj" -c Release -o /app/publish

# 2. Final Aşaması
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ContactService.API.dll"]
