# Bài 8 – Ảnh minh chứng

Thư mục này dành cho ảnh chụp màn hình khi chạy và kiểm thử Bài 8 trên máy thực tế.

**Trạng thái:** Chưa có ảnh minh chứng thực tế. Không sử dụng ảnh dựng hoặc ảnh giao diện mẫu thay cho kết quả chạy thật. Cần chạy Docker Compose trên máy có Docker Desktop/Engine rồi chụp ảnh và bổ sung các tệp PNG/JPG vào thư mục này.

## Ảnh cần bổ sung

1. `01-docker-compose-ps.png` – kết quả `docker compose ps`, các dịch vụ ở trạng thái Up/Healthy.
2. `02-rabbitmq-management.png` – RabbitMQ Management hiển thị node hoạt động và các queue/exchange.
3. `03-submit-api.png` – gửi yêu cầu đến Submission API và nhận phản hồi thành công.
4. `04-grading-worker.png` – log Grading Worker nhận và xử lý job.
5. `05-notification.png` – log/API hoặc giao diện xác nhận thông báo sau khi chấm.
6. `06-analytics.png` – log Analytics Worker thể hiện bộ đếm sự kiện (nếu chạy phần mở rộng).
7. `PT1-PT4/` – ảnh riêng cho từng tình huống phá thử PT1–PT4 theo hướng dẫn giảng viên.

## Lệnh chạy tham khảo

Mở PowerShell tại thư mục `Bai8/EduSubmitCompose` sau khi giải nén mã nguồn:

```powershell
docker compose up -d --build
docker compose ps
docker compose logs --tail=100
```

Sau khi chụp ảnh, đặt đúng tên như danh sách trên và commit các ảnh vào thư mục này. Chỉ đánh dấu bài đã kiểm thử sau khi đã quan sát kết quả thực tế.
