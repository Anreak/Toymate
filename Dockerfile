# ========================
# GIAI ĐOẠN 1: BUILD
# ========================
# Sử dụng image .NET SDK để build ứng dụng
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Sao chép file solution và tất cả các file project trước tiên để tận dụng cache layer của Docker.
# Lệnh restore sẽ chỉ chạy lại nếu có sự thay đổi trong các file project.
COPY ToyMate.sln .
COPY DAL/*.csproj DAL/
COPY Services/*.csproj Services/
COPY Shared/*.csproj Shared/
COPY ToyMate.Web/*.csproj ToyMate.Web/
COPY WebApi/*.csproj WebApi/

# Phục hồi các gói phụ thuộc (dependencies) cho toàn bộ solution
RUN dotnet restore ToyMate.sln

# Sao chép toàn bộ mã nguồn vào container
COPY . .

# Publish dự án WebApi, đây là dự án khởi chạy của bạn.
# Output sẽ được đặt trong thư mục /app/publish
RUN dotnet publish WebApi/WebApi.csproj -c Release -o /app/publish

# ========================
# GIAI ĐOẠN 2: RUNTIME
# ========================
# Sử dụng image ASP.NET runtime nhỏ hơn cho container cuối cùng
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Sao chép kết quả đã publish từ giai đoạn build
COPY --from=build /app/publish .

# THÊM DÒNG NÀY VÀO: Sao chép thủ công thư mục ProductFiles
# Lấy từ thư mục mã nguồn gốc (/src/WebApi/ProductFiles) trong stage build
# và chép vào thư mục hiện tại (/app) của stage runtime
COPY --from=build /src/WebApi/ProductFiles ./ProductFiles

# Mở cổng mà ứng dụng sẽ chạy (8080 là cổng mặc định phổ biến cho Web API)
EXPOSE 5083

# Cấu hình URL cho Kestrel để lắng nghe trên cổng đã mở
ENV ASPNETCORE_URLS=http://+:5083

# Thiết lập điểm vào (entry point) để chạy DLL của ứng dụng
# Tên file DLL sẽ khớp với tên dự án, tức là "WebApi.dll"
ENTRYPOINT ["dotnet", "WebApi.dll"]