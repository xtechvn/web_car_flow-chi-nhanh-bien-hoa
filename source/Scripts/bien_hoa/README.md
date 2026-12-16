# Biên Hòa — Database setup

## SQL Server: `Cargill_Bien_Hoa`

| File | Mục đích |
|------|----------|
| `01_clone_schema_Cargill_Bien_Hoa.sql` | Clone **toàn bộ tables + stored procedures** từ `Cargill_BinhDuong_v2` (schema only) |
| `02_seed_config_from_binhduong.sql` | Copy AllCode / Menu / User / Role / ObdConfig (không copy xe nghiệp vụ) |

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
- PublicBaseUrl placeholder: `https://be.cargillbienhoa.vn` (đổi khi có domain thật)
