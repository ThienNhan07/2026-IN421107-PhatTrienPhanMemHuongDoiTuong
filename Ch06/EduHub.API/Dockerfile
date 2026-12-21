# ── Giai đoạn 1: Build (có SDK, nặng — sẽ bị bỏ đi sau khi build xong) ──
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src
 
# Chép các file .csproj TRƯỚC để Docker cache bước restore (build lần sau nhanh hơn)
COPY ["EduHub.API/EduHub.API.csproj", "EduHub.API/"]
COPY ["EduHub.Application/EduHub.Application.csproj", "EduHub.Application/"]
COPY ["EduHub.Domain/EduHub.Domain.csproj", "EduHub.Domain/"]
COPY ["EduHub.Infrastructure/EduHub.Infrastructure.csproj", "EduHub.Infrastructure/"]
RUN dotnet restore "EduHub.API/EduHub.API.csproj"
 
# Rồi mới chép code, từng project một (không chép EduHub.Tests vào image)
COPY EduHub.API/ EduHub.API/
COPY EduHub.Application/ EduHub.Application/
COPY EduHub.Domain/ EduHub.Domain/
COPY EduHub.Infrastructure/ EduHub.Infrastructure/
RUN dotnet publish "EduHub.API/EduHub.API.csproj" \
    -c Release -o /app/publish --no-restore
 
# ── Giai đoạn 2: Runtime (chỉ aspnet, image nhẹ để chạy) ──
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "EduHub.API.dll"]
