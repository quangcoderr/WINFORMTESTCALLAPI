# EidVerify.WinForms

Ứng dụng desktop WinForms (`.NET 5.0` / `net5.0-windows`, C# 9.0) dùng để kiểm thử API xác thực thẻ CCCD gắn chip (eID RAR), tách riêng 2 luồng:

1. **Gọi API Mock (`POST /api/v1/eid/verify/mock`)**: gửi đúng **5 trường `snake_case`** theo tài liệu RAR (`id_card`, `dscert`, `authentication_location`, `authentication_purpose`, `authentication_source`) và nhận phản hồi HTTP 200 gồm đúng **5 trường `responds`** (`responseId`, `exitcode`, `result`, `message`, `time`).
2. **Gọi API Thật gửi RAR (`POST /api/v1/eid/verify`)**: gửi đúng **6 trường dữ liệu theo tài liệu RAR** (`idCard`, `dscert`, `diaChi`, `authenticationLocation`, `authenticationPurpose`, `authenticationSource`) để Backend tự đưa `diaChi` lên HTTP Header `dia_chi`, ký RSA-SHA256 và đẩy lên RAR Sandbox / AgentGW.

## Chạy ứng dụng

Yêu cầu cài **.NET 5.0 Desktop Runtime** (và .NET SDK hoặc Visual Studio 2019 / 2022) trên Windows:

```powershell
dotnet run
```

Hoặc mở `EidVerify.WinForms.sln` bằng Visual Studio và bấm **F5**.
