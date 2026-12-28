# Bài 8 – Vận hành Docker Compose

Mã nguồn Bài 8 đã được đưa lên repository trong gói:
`../EduSubmit-Bai7-Bai8.tar.gz`

## Giải nén trên Windows

Tải gói TAR.GZ ở thư mục cha, mở PowerShell tại thư mục tải về và chạy từng lệnh riêng:

```powershell
tar -xzf .\EduSubmit-Bai7-Bai8.tar.gz
Get-ChildItem -Recurse -Filter compose.yaml
```

Mở thư mục có file `compose.yaml`, sau đó chạy:

```powershell
docker compose up -d --build
docker compose ps
docker compose logs --tail=100
```

## Trạng thái kiểm thử và minh chứng

Chưa xác nhận build/chạy Docker Compose trên máy thực tế. Ảnh minh chứng thật và kết quả PT1–PT4 cần được bổ sung sau khi chạy thành công; không dùng ảnh minh họa thay cho bằng chứng thực tế.

Xem thư mục `Evidence/` để biết danh sách ảnh cần chụp.
