# Biên Hòa — Database setup

## SQL Server: `Cargill_Bien_Hoa`

| File | Mục đích |
|------|----------|
| `01_clone_schema_Cargill_Bien_Hoa.sql` | Clone **toàn bộ tables + stored procedures** từ `Cargill_BinhDuong_v2` (schema only) |
| `02_seed_config_from_binhduong.sql` | Copy AllCode / Menu / User / Role / ObdConfig (không copy xe nghiệp vụ) |
| `05_fix_summary_report_sps.sql` | Sửa SP `/SummaryReport` (cửa sổ ca TIME_RESET + fallback kg cân) |
| `../vehicle_multi_weight.sql` | B6 multi-weight. Kind 1 (Net cân đầu ra) một giá trị / xe, không cộng dồn |
| `07_repair_weigh_out_kind1.sql` | Gộp dòng Kind 1 trùng và ghi lại `VehicleWeightOut` |
| `08_fix_list_prevdatetime_cutoff.sql` | 6 bước: sau cut-off đến 23:59 vẫn hiện ca đang chạy; ca mới chỉ lên sau 00:00 |
| `09_fe_driver_profile.sql` | Bảng `FeDriverProfile` cho cổng đăng ký Frontend (tài xế quen, session 30 ngày) |

```bat
sqlcmd -S 103.163.216.60,1433 -U adavigo -P "***" -C -I -i 01_clone_schema_Cargill_Bien_Hoa.sql
sqlcmd -S 103.163.216.60,1433 -U adavigo -P "***" -C -I -d Cargill_Bien_Hoa -i 02_seed_config_from_binhduong.sql
```

## MongoDB (`CarLog` @ `103.163.216.60:27017`)

| Collection | Vai trò |
|------------|---------|
| `Data_Car_Bien_Hoa` | Đăng ký / số thứ tự (FE) |
| `VehicleActivityLog_Bien_Hoa` | Monitor activity log (CMS) |

```bat
mongosh "mongodb://adavigoroot:***@103.163.216.60:27017/CarLog?authSource=admin" 03_mongo_create_collections.js
```

Hoặc Compass → Create Collection thủ công 2 tên trên trong DB `CarLog`.

## App config (đã set trong source Biên Hòa)

- SQL: `Initial Catalog=Cargill_Bien_Hoa`
- Mongo: `Data_Car_Bien_Hoa`, `VehicleActivityLog_Bien_Hoa`
- `RegistrationConsumer:Site=BIEN_HOA`, `LocationType=5`
- Redis channel: `Add_ReceiveRegistration_BienHoa`
- Queue FE: `QUEUE_CAR_REGISTRATION_BIEN_HOA`
- PublicBaseUrl: `https://be.cargillbienhoa.vn`

## n8n (bắt buộc — nếu thiếu thì FE cấp số nhưng CMS không nhận xe)

FE chỉ **publish** RabbitMQ. n8n phải **consume** queue rồi gọi CMS:

| Mục | Giá trị Biên Hòa |
|-----|------------------|
| Queue | `QUEUE_CAR_REGISTRATION_BIEN_HOA` |
| vhost | `booking_car` |
| HTTP | `POST https://be.cargillbienhoa.vn/api/registration-queue/receive` |
| Header | `X-Api-Key` = `RegistrationConsumer:ApiKey` (CMS appsettings) |

Workflow mẫu: `source/WEB.CMS/Docs/n8n-registration-consumer-bien-hoa.json`

**Lưu ý:** workflow Bình Dương (`QUEUE_CAR_REGISTRATION_BINH_DUONG`) **không** đọc được message Biên Hòa — cần workflow riêng (hoặc đổi queue trên trigger).
