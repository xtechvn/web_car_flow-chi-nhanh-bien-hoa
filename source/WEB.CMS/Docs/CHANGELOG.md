# CHANGELOG – WEB.CMS

Mỗi lần thay đổi code phải thêm một mục mới ở đầu file: ngày, mục đích, danh sách file, lưu ý vận hành.

---

## 2026-12-24 – B2: chọn được chữ biển số và mã khách hàng

**Mục đích:** Sau khi thêm click copy, cột Biển số xe và Mã số khách hàng không bôi đen được, và rê chuột vào chữ hiện hình bàn tay.

**Sửa:** Chữ hai cột chọn được, cursor dạng text. Click vẫn copy khi chưa bôi đen. Kéo chọn chữ không bị kéo bảng. JS `?v=53`, CSS `?v=39`.

**Vận hành:** Restart / publish CMS. Không đổi SP.

---

## 2026-12-24 – B2: click copy biển số và mã khách hàng

**Mục đích:** Trên `/Car/ProcessingIsLoading`, cột Biển số xe và Mã số khách hàng chưa copy nhanh được khi click.

**Sửa:** Click vào biển số hoặc mã khách hàng thì copy nội dung. Tooltip `Click to copy`. Áp dụng bảng Chưa xử lý và Đã xử lý. Bấm icon sửa vẫn mở form, không copy. JS `?v=52`, CSS `?v=38`.

**Vận hành:** Restart / publish CMS. Không đổi SP.

---

## 2026-12-24 – RegisteredVehicle: giờ đăng ký hiện thêm giây

**Mục đích:** `/Car/RegisteredVehicle` chỉ hiện `HH:mm`, không phân biệt được xe đăng ký đúng cut-off hay sau cut-off vài giây.

**Sửa:** Cột giờ đăng ký hiện `HH:mm:ss`. Dòng realtime cũng lấy giây từ `registrationTime`. Cột giờ rộng hơn để không cắt chữ. JS `?v=31`, CSS `?v=37`.

**Vận hành:** Restart / publish CMS. Không đổi SP.

---

## 2026-12-24 – WeighedInput: cột Tải trọng xe và CS nội bộ

**Mục đích:** B4 `/Car/WeighedInput` chưa hiện tải trọng xe giữa Name và Net Weight, và chưa có cột CS nội bộ giữa Phân loại hàng bao / xá và Ghi chú. CS nội bộ đã nhập ở B2 cần hiện lại, sửa được và lưu database.

**Sửa:** `ListWeighedInput.cshtml` thêm cột **Tải trọng xe** (K đăng kiểm, chỉ đọc) và cột **CS nội bộ** (textarea, cả bảng Chưa xử lý và Đã xử lý). Rời ô thì lưu bằng `UpdateStatus` type 15, cùng `VehicleInspection.CSInternalNotes` với B2. Xóa hết nội dung rồi rời ô thì lưu thành trống. SignalR `CSInternalNoteUpdated` cập nhật ô trên B4. CSS bảng 13 cột, JS `?v=67`, CSS `?v=36`.

**Vận hành:** Restart / publish CMS. Không đổi SP. DB Biên Hòa đã có `CSInternalNotes` trên `SP_GetListVehicleWeighedInput` và `sp_UpdateVehicleInspection`.

---

## 2026-12-23 – WeighOutDailyReport: 4 flash card trên một hàng

**Mục đích:** Trên `/SummaryReport/WeighOutDailyReport`, 4 chỉ số Tổng xe đăng ký, Tổng xe hoàn thành, Tổng OBD trong ngày và Tổng Net Weight bị xuống hàng.

**Sửa:** Lưới flash card giữ 4 cột trên một hàng từ khoảng 760px trở lên. Khung hẹp hơn xếp 2 cột để số Net Weight không bị cắt. CSS gắn `?v=4`.

**Vận hành:** Publish lại CSS/view CMS. Không đổi SP.

---

## 2026-12-23 – Inspection/Index: sửa biển số và gen lại AUDIO

**Mục đích:** Trên `/Inspection/Index`, lightbox **Cập nhật đăng kiểm** khóa ô Biển số xe nên không sửa được. Đổi biển trước đây cũng không gen lại audio gọi cân / gọi máng.

**Nguyên nhân:** Form edit luôn khóa biển. Bảng `Inspection` không lưu `AudioPath`; audio nằm trên `VehicleInspection`. `Inspection/SetUp` chỉ cập nhật hồ sơ đăng kiểm.

**Sửa:** Mở ô biển khi sửa từ trang danh sách đăng kiểm. B2 vẫn khóa biển vì bind từ xe đang xử lý. Khi biển đổi: chặn trùng hồ sơ đăng kiểm và biển đang có xe chưa cân ra; cập nhật biển các xe chưa cân ra; clear `AudioPath`/`AudioPathMang` rồi đẩy queue TTS giống luồng sửa biển trên màn hình xe. Xe đã cân ra giữ biển lịch sử.

**File:** `InspectionController`, `AddOrUpdate.cshtml`, `inspection.js`, `InspectionPlateRules`, DAL/Repository đăng kiểm và xe, `PlateAudioGuardService`.

**Vận hành:** Restart / publish CMS. Không đổi SP. Sau khi đổi biển, chờ vài giây để audio mới sẵn sàng trước khi gọi loa.

---

## 2026-12-22 – CarCallList: xóa hết ghi chú

**Mục đích:** Trên `/ListCar/CarCallList` sửa được ghi chú nhưng xóa hết nội dung cũ rồi lưu thì ghi chú cũ vẫn còn.

**Nguyên nhân:** Ô ghi chú gửi chuỗi rỗng. ASP.NET bind thành `null`. `sp_UpdateVehicleInspection` dùng `Note=ISNULL(@Note, Note)` nên `null` giữ nguyên ghi chú cũ. API vẫn báo cập nhật thành công.

**Sửa:** `CarController.UpdateStatus` type 13 lấy đúng giá trị form, kể cả chuỗi rỗng, rồi mới lưu.

**Vận hành:** Restart / publish CMS. Không đổi SP.

---

## 2026-12-22 – WeighOutDailyReport: lọc ngày và ô biển số

**Mục đích:** Bấm icon lịch trên `/SummaryReport/WeighOutDailyReport` làm tải lại báo cáo dù chưa chọn ngày. Ngày từ lớn hơn Đến chưa được chỉnh. Ô biển số chưa có nút xóa và kính lúp nhỏ.

**Sửa:** JS chỉ tải lại khi đổi ngày. Ngày từ lớn hơn Đến thì Đến = Ngày từ. Ô biển số hiện nút xóa khi đã nhập; kính lúp to hơn. CSS/JS/view `?v=3`.

**Vận hành:** Restart CMS để nhận view. Không đổi SP.

---

## 2026-12-22 – WeighOutDailyReport: flash card Tổng OBD trong ngày

**Mục đích:** `/SummaryReport/WeighOutDailyReport` chưa hiện tổng số OBD của ngày trên các flash card.

**Sửa:** KPI `TotalObd` đếm OBD đã gắn trên các xe của báo cáo (mọi xe trong bộ lọc ngày/biển số). View, JS và CSS thêm flash card **Tổng OBD trong ngày**. CSS/JS gắn `?v=2` để trình duyệt lấy bản mới. Test `WeighOutDailyReportTests`.

**Vận hành:** Restart CMS. Không đổi SP.

---

## 2026-12-22 – Excel báo cáo: logo base64, TimeProductDelivery bỏ dòng trống

**Mục đích:** File Excel `/SummaryReport/TimeProductDelivery` chưa có header chuẩn (logo, tên báo cáo, ngày giờ xuất), mỗi xe bị cách 1 dòng. `logo-excel.png` chưa nằm trong git nên publish Production mất logo.

**Sửa:** `CmsExcelReportBanner` nhúng logo PNG dạng base64 (`CmsExcelLogoData`) và chèn ảnh từ bộ nhớ, không phụ thuộc file trên đĩa. `ExportTimeProductDelivery` dùng cùng banner xanh, bỏ dòng trắng giữa các xe. Áp dụng luôn cho Excel DetailSummaryReport và WeighOutDailyReport.

**Vận hành:** Publish lại CMS (DLL Repositories). Không đổi SP.

---

## 2026-12-22 – TimeProductDelivery: pin header, mở rộng bảng, style báo cáo

**Mục đích:** `/SummaryReport/TimeProductDelivery` bảng thấp (310px), header không dính, layout lệch các báo cáo CMS khác.

**Sửa:** `TimeProductDelivery.cshtml`, `GetlistTimeProductDelivery.cshtml`, `timeproductdelivery.js`, `wwwroot/css/time-product-delivery.css`. Pin 2 hàng thead khi cuộn; khung bảng cao theo viewport; filter/nút Excel/màu nhóm cột giống DetailSummaryReport. Xuất Excel theo khoảng ngày đang xem. Khoảng «Tuần trước» lấy đúng thứ Hai–Chủ nhật.

**Vận hành:** Restart CMS để nhận view/JS/CSS. Không đổi SP.

---

## 2026-12-22 – WeighOutDailyReport: OBD thiếu / không cập nhật sau import

**Mục đích:** Xe đã xong B6 (vd. `86C08222`) trên `/SummaryReport/WeighOutDailyReport` thiếu đại lý, TL PXH, CL/duyệt/chênh lệch. Sửa hoặc import lại OBD cũng không đổi số trên báo cáo.

**Nguyên nhân:** Báo cáo join đúng `ObdId` đã gắn. Import OBD tạo version/`ObdId` mới cùng Delivery; xe vẫn giữ `ObdId` cũ (Net = 0 hoặc một dòng). B6 lấy theo Delivery + version mới nhất nên đủ số.

**Sửa:** `DAL/VehicleInspectionDAL.GetObdByVehicleIdsHistorical` — theo Delivery, ưu tiên ngày nghiệp vụ hiện tại + Version mới nhất, không có thì LoadingDate/Version mới nhất của Delivery; `SUM` mọi dòng. Bù giờ ra máng từ `TroughWeight` khi phiếu xe trống. `VehicleInspectionRepository` gắn trough history. Test `WeighOutDailyReportTests`.

**Vận hành:** Restart / publish CMS. Không cần chạy SP. Làm mới trang báo cáo sau import OBD.

---

## 2026-12-21 – B6: chọn lại Blank ở Đã xử lý phải hiện lại xe trên Danh sách xe đã cân ra

**Mục đích:** Trên `/ListCar/ListVehicles`, đổi tình trạng ở **Đã xử lý** về Blank làm dòng biến mất. Phải F5 mới thấy xe trở lại **Danh sách xe đã cân ra**.

**Nguyên nhân:** UI xóa dòng khỏi cả hai bảng và chờ SignalR `ListVehicles` chèn lại. Không render lại bảng chờ xử lý sau khi lưu.

**Sửa:** `wwwroot/modules/listVehicles.js` — sau khi Blank lưu thành công, gọi lại `ListVehiclesisLoading` cho danh sách chờ và danh sách đã xử lý. SignalR `ListVehicles` nếu không chèn được dòng thì cũng render lại danh sách chờ.

**Vận hành:** Restart CMS để nhận JS. Không đổi SP. Net cân đầu ra giữ nguyên khi chỉ đổi trạng thái.

---

## 2026-12-21 – 6 bước: F5 sau cut-off không được mất ca đang chạy

**Mục đích:** Sau 16:30, `/ListCar/ListVehicles` và các màn 6 bước bị trống khi refresh. Ca mới phải ở màn chờ đến 00:00. Ca đang chạy phải còn trên 6 bước đến hết ngày.

**Nguyên nhân:** Mốc đầu cửa sổ lấy xe `RecordNumber = 1` mới nhất, kể cả xe số 1 của ca mới đăng ký sau cut-off. Mốc cuối vẫn là cut-off hôm nay nên `BETWEEN` ra rỗng. Fallback theo ngày lịch cũng chọn xe số 1 của ca mới.

**Sửa SP:** `SP_GetListVehicleInspection`, `SP_GetListVehicleProcessingIsLoading`, `SP_GetListVehicleCallTheScale`, `SP_GetListVehicleWeighedInput`, `SP_GetListVehicleCarCallList`, `SP_GetListVehicleListVehicles`. Script `Scripts/bien_hoa/08_fix_list_prevdatetime_cutoff.sql`.  
**Test:** `WEB.CMS.Tests/ListWindowCutoffTests.cs`.

**Vận hành:** Chạy script trên `Cargill_Bien_Hoa` với `sqlcmd -f 65001`. Không cần restart CMS vì chỉ đổi SP. `SP_GetListRegisteredVehicle` giữ nguyên: ca mới vẫn nằm màn chờ sau cut-off.

---

## 2026-12-21 – B6 ListVehicles: Net cân đầu ra không cộng dồn khi đổi Blank / Đã cân ra

**Mục đích:** `/ListCar/ListVehicles` cộng dồn “Net cân đầu ra (kg)” mỗi lần Blank rồi xác nhận Đã cân ra. Đổi trạng thái chỉ được đổi status, không đổi số user đã nhập.

**Nguyên nhân:** Kind 1 bị insert thêm dòng; SignalR B6 không gửi `MultiWeightList` nên UI mất `data-line-id`; lần blur sau insert lại số đang hiện; `VehicleWeightOut` = SUM các dòng Kind 1.

**Sửa:** `CarController.UpdateStatus` (case 7), `ChatbotVehicleWriteService`, `GetDetailtVehicleInspection`, `CartoFactoryModel`, `MapReportRow`, `ListVehiclesisLoading.cshtml`, `listVehicles.js`, `multi-weight.js`.  
**Thêm:** `Utilities/WeighOutNetRules.cs`, `WEB.CMS.Tests/WeighOutNetRulesTests.cs`.  
**SP:** `Scripts/vehicle_multi_weight.sql` — Kind 1 update dòng đã có, `VehicleWeightOut` = số vừa lưu.  
**Dữ liệu:** `Scripts/bien_hoa/07_repair_weigh_out_kind1.sql` gộp dòng Kind 1 trùng và ghi lại `VehicleWeightOut`.

**Vận hành:** Chạy SP + script sửa dữ liệu trên `Cargill_Bien_Hoa` với `sqlcmd -f 65001`. Restart CMS. Kind 2 (Repete) và Kind 3 (xe tải) vẫn nhiều dòng và cộng tổng.

---

## 2026-12-21 – WeighOutDailyReport: pin header/cột, header Excel

**Mục đích:** Pin 2 hàng header + 4 cột đầu; xuất Excel có logo, tên báo cáo, ngày giờ xuất giống DetailSummaryReport.

**Sửa:** `WeighOutDailyReport.cshtml` (css/js cache), `weigh-out-daily-report.css`, `weigh-out-daily-report.js`, `ExportWeighOutDailyReport`, `SummaryReportController.ExportWeighOutDailyReport`.

**Vận hành:** Restart CMS. Pin UI: STT, Ngày đăng tải, Biển số xe, Tên đại lý. Excel dùng `CmsExcelReportBanner` và `logo-excel.png`.

---

## 2026-12-21 – DetailSummaryReport: pin cột, auto height, header Excel

**Mục đích:** Pin 4 cột trái + thead; bỏ khoảng trắng thừa dưới bảng; Excel có logo, tên báo cáo, ngày giờ xuất.

**Sửa:** `DailyStatistics.cshtml`, `detail-summary-report.css`, `detailsummaryreport.js`, `ExportSummaryReport`, `SummaryReportController.ExportExcel`.  
**Thêm:** `Repositories/CmsExcelReportBanner.cs` (header Excel dùng chung), `wwwroot/images/graphics/logo-excel.png` (logo Cargill nền trắng, lấy từ bộ logo dự án).

**Vận hành:** Restart CMS. File Excel khác có thể gọi `CmsExcelReportBanner.Write`. Logo header web là bản trắng trên nền tối nên Excel dùng bản logo đen/xanh trên nền trắng. Tên báo cáo căn giữa vùng cột mở file để không bị đẩy sang phải khi sheet nhiều cột.

---

## 2026-12-21 – /SummaryReport/DetailSummaryReport: giao diện, giờ máng, Excel, xe nâng

**Mục đích:** Trang chi tiết báo cáo hẹp/xấu (bảng cao 310px), giờ vào/ra máng sai khi xe ngắt máng hoặc `VehicleTroughTimeComeIn` bị ghi đè, Excel xen dòng trắng, thiếu kiểm đếm/xe nâng Bước 5.

**Sửa:** `Views/SummaryReport/DetailSummaryReport.cshtml`, `DailyStatistics.cshtml`, `wwwroot/css/detail-summary-report.css`, `wwwroot/modules/detailsummaryreport.js`, `ExportSummaryReport` (bỏ dòng trắng sau mỗi xe, thêm cột Kiểm đếm/Xe nâng), `TotalVehicleInspection` (máng 1–2).  
**SP:** `SP_GetListVehicleInspectionSynthetic` — giờ máng = MIN/MAX `TroughWeight.StartDate/EndDate`; trả `CheckerName`, `ForkliftName`. Script `Scripts/bien_hoa/06_fix_detail_summary_list_sp.sql`.

**Vận hành:** Chạy script trên `Cargill_Bien_Hoa` với `sqlcmd -f 65001`. Restart CMS để xuất Excel dùng code mới. Không đổi luồng cân/gọi xe.

---

## 2026-12-21 – /SummaryReport: sửa SP cửa sổ ca + khối lượng

**Mục đích:** Báo cáo Biên Hòa ra 0 dù SQL có xe. SP lấy `RecordNumber=1` + `@ToDate=TIME_RESET` tạo cửa sổ rỗng; kg máng đang 0.

**Sửa SP (chỉ báo cáo):** `SP_CountTotalVehicleInspectionSynthetic`, `SP_GetListVehicleInspectionSynthetic`, `SP_GetTotalWeightByHour`, `SP_GetTotalWeightByWeightGroup`, `SP_GetTotalWeightByTroughType` — script `Scripts/bien_hoa/05_fix_summary_report_sps.sql`.  
**Sửa CMS:** `GetTotalWeightByHour` dùng ngày đang chọn, không luôn lấy hôm nay.

**Vận hành:** Chạy script trên `Cargill_Bien_Hoa` với `sqlcmd -f 65001` (tránh lỗi font `Nhóm`/`Máng`). Không đổi SP đăng ký/cân/gọi xe. Chatbot `/api/chatbot/stats/summary` dùng chung SP đếm nên số liệu ngày cũng đúng theo.

---

## 2026-12-16 – n8n Biên Hòa: queue riêng chưa có consumer

**Mục đích:** FE `cargillbienhoa.vn` đã push `QUEUE_CAR_REGISTRATION_BIEN_HOA` (RabbitMQ có message, `consumers=0`). n8n đang chỉ listen `QUEUE_CAR_REGISTRATION_BINH_DUONG`.

**Thêm:** `Docs/n8n-registration-consumer-bien-hoa.json` — trigger queue Biên Hòa → `POST https://be.cargillbienhoa.vn/api/registration-queue/receive`.  
**Sửa:** FE `RabbitMqRegistrationPublisher` — bắt buộc `Queue:QueueRegistration` (không fallback nhầm Bình Dương).

**Vận hành:** Import/activate workflow n8n Biên Hòa; 4 message đang `ready` sẽ được xử lý sau khi có consumer.

---

## 2026-12-16 – Chatbot SSO: chỉ hiện nút với account `cuonglv`

**Mục đích:** Ẩn nút «Trợ lý Chatbot» với user khác; chặn `/chatbot/sso` nếu không phải `cuonglv`.

**Sửa:** `Views/Shared/Components/TopBar/Default.cshtml`, `Controllers/ChatbotSsoController.cs`

---

## 2026-12-16 – location_type từ appsettings (không hardcode)

**Mục đích:** `location_type` đọc từ `RegistrationConsumer:LocationType` — đổi chi nhánh chỉ sửa appsettings. Sửa lỗi n8n gửi `4` (Bình Dương) khi upload-audio Biên Hòa.

**Sửa:**
- `Common/BranchConnectionResolver.cs` — `ResolveLocationType()`, map ConnectionString theo config; `KnownLocationTypes`
- `WorkQueueClient` / `VehicleAudioController` / `CarController` / `ListCarController` / `PlateAudioGuardService` — lấy LocationType từ config
- FE `RegistrationOptions` — không default cứng; dùng `Registration:LocationType` trong appsettings

**Config:** `RegistrationConsumer:LocationType=5` (CMS), `Registration:LocationType=5` (FE).  
**Vận hành:** Redeploy `be.cargillbienhoa.vn`; đăng ký lại để queue TTS mang `location_type` mới.

---

## 2026-12-13 – Chatbot Admin demo: full phones + full plates (unmask)

**Mục đích:** Owner “mở hết”. List/by-plate/detail overlay SĐT đầy đủ từ `SP_Chatbot_VehiclePhonesBatch`. Driver 409 AMBIGUOUS trả `plates[]` và `maskedPlates[]` cùng biển đầy đủ. Cache `KeyPrefix` → `chatbot:binh_duong:v3`. SQL `14_alter_chatbot_open_unmask.sql` (chỉ object chatbot).

---

## 2026-12-13 – Fix reserved alias `AS LineNo` in chatbot weights SP

**Mục đích:** `AS LineNo` (LINENO reserved) làm SQL Server lỗi; đổi thành `AS [LineNo]`; `AS Count` → `AS [Count]`. Thêm unit test ScriptDom quét `Database/Chatbot/*.sql` bắt alias reserved chưa bracket.

---

## 2026-12-13 – Chatbot OBD net weight fix + GET weights + open driver phone

**Mục đích:** Sửa logic khối lượng OBD (không cộng dòng ObdId liên kết đơn lẻ). Với mỗi Delivery gắn trip: lấy `LoadingDate` của Delivery đó, `MAX(Version)` trong ngày, `SUM` **tất cả** dòng ObdConfig. Bổ sung `GET /vehicles/{id}/weights`; `netWeightKg` trên list/by-plate (batch); bump cache `KeyPrefix` → `chatbot:binh_duong:v2`. Driver demo Admin: trả `phoneNumber` đầy đủ.

**SQL (chatbot only):** `12_sp_chatbot_vehicle_weights.sql` (`SP_Chatbot_VehicleWeights`, `SP_Chatbot_VehicleObdNetBatch`, ALTER weighing-exceptions), `13_alter_driver_open_phone.sql`. **Không** đụng `SP_GetVehicleInspectionObdByVehicleIds`.  
**Golden:** 8681→5375, 8570→20875, 8690→57702 — `Database/Chatbot/tests/12_vehicle_weights_golden.sql`.  
**API/DTO:** `netWeightKg`, `ChatbotVehicleWeightsDto`; by-plate trả detail.  
**Config:** `ChatbotApi:Cache:KeyPrefix=chatbot:binh_duong:v2`.

---

## 2026-12-13 – Driver lookup: plate **or** phoneLast4 (+ AMBIGUOUS)

**Mục đích:** 4 endpoint tài xế nhận `plate` và/hoặc `phoneLast4` (không bắt buộc cả hai). Phone-only trùng nhiều biển → HTTP 409 `AMBIGUOUS` + `maskedPlates`.

**SQL:** `fn_Chatbot_MaskPlate`, `fn_Chatbot_DriverResolveIdentity`; ALTER `SP_Chatbot_Driver*` trong `01`–`04` và `11_alter_driver_lookup_plate_or_phone.sql`.  
**API:** docs §3; cache key `p:…|h:…`. Không đổi SP/table CMS ngoài chatbot.

---

## 2026-12-13 – Chatbot read latency: Redis cache-aside + p95 ≤ 300 ms

**Mục đích:** Mọi GET `/api/chatbot` target p95 ≤ 300 ms server-side; cache-aside Redis (reuse `RedisConn` / appsettings hiện có); fail-open; TTL-only (không hook CMS write paths).

**Mới:** `WEB.CMS/Chatbot/Cache/*`, `Middleware/ChatbotLatencyMiddleware`, `Scripts/chatbot_latency_benchmark.ps1`, tests cache hit/miss/fail-open.  
**Config:** `ChatbotApi:Cache` (TTL per endpoint, RedisTimeoutMs=50, LatencyBudgetMs=300).  
**SQL:** chỉ SP mới / timeout trên chatbot repo; `PROPOSAL_indexes_REQUIRES_OWNER_APPROVAL.sql` — **không** chạy trong 00–10.  
**Docs:** `docs/chatbot-api.md` mục 10 (budget / TTL / staleness).  
**Không đổi:** `CarController`, `RegistrationImportService`, SP/table CMS hiện có.

---

## 2026-12-13 – Fix `SP_Chatbot_ObdDaily`: ObdConfig PK is `ObdId`

**Mục đích:** Script `09_sp_chatbot_obd_daily.sql` dùng `O.Id` → lỗi Msg 207 trên DB thật (cột là `ObdId`).  
**Sửa:** CTE dùng `O.ObdId`; thêm unit test chặn tham chiếu cột ObdConfig không có trong schema/entity.  
**10_role** không đổi. Deploy lại chỉ cần chạy `09` (và test) trên DB đã chạy 00–08.

---

## 2026-12-13 – Chatbot read-only Q&A (scopes + driver/ops endpoints)

**Mục đích:** Chatbot chỉ Q&A đọc. Write tắt mặc định; thêm scope `driver`/`read`/`write`; endpoint tài xế + board nội bộ; SP trong `Database/Chatbot/`.

**Config:** `ChatbotApi:WritesEnabled=false` (default) → register/status/notes trả 404 + ẩn Swagger.  
**Scopes:** `driver` → `driver/*` + `info/*`; `read` → mọi GET; `write` → ghi (unused khi WritesEnabled=false).  
**SQL:** `Database/Chatbot/*.sql` — chạy trên DB copy trước; role `chatbot_reader` EXECUTE-only.  
**Contract:** `docs/chatbot-api.md` (tool schemas VI/EN).

**Endpoint mới:**  
`GET driver/my-vehicle|queue-position|call-status|inspection`, `GET info/registration-rules`,  
`GET troughs/board`, `GET weighing/exceptions`, `GET inspections/expiring`, `GET obd/daily`.  
Detail `vehicles/{id}` / `by-plate` bổ sung OBD + `weightApproveStatus`.

---

## 2026-12-13 – Chatbot / MCP HTTP API (`/api/chatbot`)

**Mục đích:** API riêng cho chatbot LangGraph (MCP tools) đọc/ghi luồng xe; không đổi hành vi controller CMS hiện có.

**Auth:** Header `X-Api-Key` (`ChatbotApi:Keys` trong appsettings) — tách quyền `read` / `write`.  
**Swagger:** `/swagger/chatbot`  
**Contract:** `docs/chatbot-api.md`  
**Config mẫu:** `WEB.CMS/appsettings.Chatbot.example.json` (merge vào `appsettings.json` trên server).

**Endpoint chính:** `GET/POST/PATCH /api/chatbot/vehicles*`, `GET /api/chatbot/stats/*`, `GET /api/chatbot/lookups*`.  
Write đi qua `RegistrationImportService` + cùng rule `UpdateStatus` type 1/2/3/7/8/9; audit qua ILogger + Telegram.

---

## 2026-10-29 – Listing đăng kiểm: dòng mới lên đầu, highlight, phân trang

- Import/thêm mới/sửa: biển vừa thao tác lên đầu trang 1, nền xanh nhạt + tag `Mới`
- Bỏ scroll dọc cố định 400px; bảng giãn theo trang
- Phân trang 20/50/100

---

## 2026-10-28 – Đăng kiểm: Excel import/export + hệ số trọng lượng tối đa

**Mục đích:** Xuất/nhập Excel đăng kiểm; cấu hình hệ số `VehicleWeightMax = VehicleWeight × hệ số` (mặc định 1.1).

**Excel**

- Header bắt buộc (tiếng Việt không dấu): `STT`, `bien-so-xe`, `ngay-dang-kiem`, `ngay-het-han-dang-kiem`, `trong-luong-xe-theo-dang-kiem-kg`
- File sai cột → báo lỗi + hướng dẫn / nút **Tải mẫu Excel**
- Biển số đã có → cập nhật (replace) và hiện alert các biển được cập nhật
- Ngày `dd/MM/yyyy`; trọng lượng tối đa tính theo hệ số lúc import

**Hệ số:** Cấu hình `/Configuration` (`AllCode.Type = VEHICLE_WEIGHT_MAX_RATIO`, Description = `1.1`). Chỉ áp dụng thêm mới / sửa / import, không tính lại dữ liệu cũ.

**SQL:** `Scripts/seed_vehicle_weight_max_ratio.sql` (CMS tự seed nếu thiếu).

---

## 2026-10-28 – upload-audio trả location_type + location_name

**Mục đích:** Cùng endpoint `https://be.cargillbinhduong.vn/api/vehicleaudio/upload-audio` cho nhiều chi nhánh; n8n cần biết file thuộc nhà máy nào.

**Sửa:** `VehicleAudioController.UploadAudio` / `GetListNoAudio` thêm `location_type`, `location_name`.

| `location_type` | `location_name` |
|---|---|
| 0 / 1 | `Ha_Nam` |
| 2 | `Long_An` |
| 3 | `Binh_Dinh` |
| 4 | `Binh_Duong` |

Response mẫu: `{ "status": 0, "url": "...mp3", "booking_id": 9066, "location_type": 3, "location_name": "Binh_Dinh" }`

---

## 2026-10-28 – location_type 3 = Bình Định (Cargill_BinhDinh)

**Mục đích:** n8n `LocationType=3` là nhà máy **Bình Định**, không phải Bình Dương. Booking 9063 (`30E45333`) nằm trên `Cargill_BinhDinh`.

**Sửa**

| File | Thay đổi |
|---|---|
| `appsettings.json` | `ConnectionString` Bình Dương (`10.0.101.9`); `ConnectionString3` → `Cargill_BinhDinh` |
| `Common/BranchConnectionResolver.cs` | 0/1 Hà Nam, 2 Long An, **3 Bình Định**, 4 Bình Dương |
| `Entities/ConfigModels/DataBaseConfig.cs` | Comment đúng catalog |
| `Controllers/API/VehicleAudioController.cs` | Tên chi nhánh trong 404 |

**n8n:** `LocationType=3` + `booking_id=9063` → DB Bình Định. Audio CMS Bình Dương dùng `LocationType=4`.

---

## 2026-10-28 – 404 upload-audio: báo booking đang ở chi nhánh nào

**Mục đích:** n8n gửi `booking_id=9063` + `location_type=3` — 9063 không có trên Bình Dương (max Id ~8091), có trên Long An và Hà Nam. 404 ghi `found_in` để khỏi đoán.

**Sửa:** `VehicleAudioController.UploadAudio` — khi không thấy trên DB đang chọn, dò 2 chi nhánh còn lại.

**n8n:** `LocationType` phải lấy từ message queue (1 Hà Nam / 2 Long An / 3 Bình Dương), **không hard-code 3** cho mọi job.

---

## 2026-10-28 – LocationType 3 = Bình Dương trên API CMS

**Mục đích:** n8n chuyển URL sang `https://be.cargillbinhduong.vn`. `3` là nhà máy Bình Dương (`Cargill_BinhDuong_v2`). Bổ sung key + endpoint cho đủ luồng TTS.

**Sửa**

| File | Thay đổi |
|---|---|
| `appsettings.json` | Thêm `ConnectionString3` (cùng catalog Bình Dương) |
| `Entities/ConfigModels/DataBaseConfig.cs` | Property `ConnectionString3` |
| `Common/BranchConnectionResolver.cs` | 0/1 Hà Nam, 2 Long An, **3 Bình Dương** |
| `Controllers/API/VehicleAudioController.cs` | `GetListNoAudio` (query `LocationType` / `location_type`, mặc định 3) |

**n8n (host Bình Dương)**

| Field | Giá trị |
|---|---|
| 0 / 1 | Hà Nam |
| 2 | Long An |
| **3** | **Bình Dương** |

- `POST /api/vehicleaudio/upload-audio` form `booking_id`, `file`, `LocationType=3`
- `GET /api/vehicleaudio/GetListNoAudio?LocationType=3`

**Lưu ý:** Publish `Web.Cargill.CMS.dll` + merge `ConnectionString3` vào appsettings server, recycle IIS.

---

## 2026-10-28 – upload-audio nhận LocationType = 3

**Mục đích:** n8n gửi field `LocationType` (PascalCase) thì ASP.NET không bind vào `location_type` → mặc định sai DB → 404 Không tìm thấy booking.

**Sửa**

| File | Thay đổi |
|---|---|
| `Controllers/API/VehicleAudioController.cs` | Đọc `LocationType` / `locationType` / `location_type` (form + query); 404 trả kèm booking_id + location_type |
| `Common/BranchConnectionResolver.cs` | Case 3 rõ; fallback `ConnectionString3` / `ConnectionString_binhduong` |

**n8n:** form-data `LocationType=3` hoặc `location_type=3` đều vào DB Bình Dương.

**Lưu ý:** Publish `Web.Cargill.CMS.dll`. API Hà Nam (`Web.Cargill.Api`) sửa cùng logic — publish DLL + đảm bảo server có `ConnectionString3` hoặc `ConnectionString_binhduong`.

---

## 2026-10-27 – upload-audio: không SELECT cột chỉ có trên DB Bình Dương

**Mục đích:** Production Long An/Hà Nam lỗi `Invalid column name CSNotes, DiffClassify, GoodsType, Rank, VehicleWeightIn, VehicleWeightOut` vì EF load full entity CMS.

**Sửa:** `VehicleAudioController.UploadAudio` — `Select` Id/VehicleNumber/RecordNumber; `UPDATE AudioPath` bằng SQL parameterized (EF 6 không có `ExecuteUpdateAsync`); insert `VehicleAudio` như cũ.

**Lưu ý:** Publish lại `Web.Cargill.CMS.dll`. Không cần SQL.

---

## 2026-10-27 – upload-audio CMS: chọn DB theo location_type (thay API Hà Nam)

**Mục đích:** n8n TTS bỏ `api-cargillhanam.../upload-audio` (CDN static-image chết). Gọi CMS Bình Dương `POST /api/vehicleaudio/upload-audio` với `location_type` để ghi `AudioPath` đúng DB chi nhánh. File lưu local `wwwroot/uploads/audio`.

**Không** nhét vào `/api/registration-queue/receive` (đăng ký xe, JSON, Site lock).

**Sửa / thêm**

| File | Thay đổi |
|---|---|
| `Common/BranchConnectionResolver.cs` | Hàm chung: 0/1 → `ConnectionString1` (Hà Nam), 2 → `ConnectionString2` (Long An), 3 → `ConnectionString` (Bình Dương) |
| `Controllers/API/VehicleAudioController.cs` | Form thêm `location_type` (mặc định 3) |
| `Entities/ConfigModels/DataBaseConfig.cs` | `ConnectionString1`, `ConnectionString2` |
| `appsettings.json` | Hai connection Hà Nam / Long An; **không** đổi `ConnectionString` CMS |

**n8n:** URL `https://be.cargillbinhduong.vn/api/vehicleaudio/upload-audio`; field `file` (không `file.mp3`); `location_type` 1/2/3.

**Lưu ý production:** merge 2 key vào `appsettings.json` đang chạy, không đè cả file. Recycle IIS. `wwwroot/uploads` ghi được.

---

## 2026-10-26 – Tắt log Telegram đo thời gian UpdateVehicleInspection

**Mục đích:** Log `UpdateVehicleInspection - VehicleInspectionDAL time: N` không phải lỗi, chỉ đo mili-giây mỗi lần cập nhật xe. Mỗi thao tác CMS (gọi máng, cân, đổi trạng thái) spam group Telegram.

**Sửa:** `DAL/VehicleInspectionDAL.cs` — bỏ `Stopwatch` + `InsertLogTelegram` sau SP update. Catch exception vẫn gửi Telegram như cũ.

**Lưu ý:** Restart WEB.CMS.

---

## 2026-10-26 – Báo cáo: không crash khi SP thống kê không trả dòng

**Mục đích:** `GetTotalWeightByWeightGroup` (và 2 API biểu đồ cùng kiểu) ném `ArgumentNullException` khi DAL trả `null` vì không có dữ liệu / SP lỗi. Ngày không có xe thì chart nhận mảng rỗng, `isSuccess = true`.

**Sửa**

| File | Thay đổi |
|---|---|
| `Controllers/SummaryReportController.cs` | `?? new List<>()` trước `Select` cho WeightGroup, TroughType, ByHour |
| `DAL/VehicleInspectionDAL.cs` | 3 hàm thống kê trả list rỗng thay vì `null` |
| `Repositories/VehicleInspectionRepository.cs` | Catch cũng trả list rỗng |

**Lưu ý:** Restart WEB.CMS. Không cần SQL. Mở `/SummaryReport` chọn ngày không có dữ liệu: API không còn báo Telegram NullException.

---

## 2026-10-17 – WeighedInput: multi-SKU Hàng xá + cột đúng wireframe

**Mục đích:** Chọn **Hàng xá** → nhập nhiều SKU (cân nặng thực tế) trên 1 dòng xe; thêm/xóa SKU; lưu DB. Sắp cột theo wireframe (13 cột).

**DB:** `Scripts/vehicle_weigh_in_sku.sql` — bảng `VehicleWeighInSku` + SP get/insert/update/delete (đã apply).

**Rule:** `GoodsType = 1` (Hàng xá) bật panel SKU; `= 0` (Hàng bao) giữ 1 ô `VehicleWeightIn`. Tổng SKU đồng bộ `VehicleWeightIn`.

**Cột:** STT | Giờ xử lý đăng tải | Biển số | OBD | Net cân đầu vào/SKU | Ship-to Party | Net Weight OBD | Tải ĐK | Check | Nhóm tài | Ghi chú | Loại hàng/Tiến độ | Tình trạng.

---

## 2026-10-17 – WeighedInput bổ sung theo wireframe

**Mục đích:** Giữ bảng cũ, bổ sung cột wireframe: OBD widget chung, Ship-to Party (= CustomerName), Net weight OBD, tải đăng kiểm, Check tải trọng, ghi chú, Loại hàng (Hàng bao/Hàng xá).

**DB:** chạy `Scripts/weighed_input_goods_type.sql` (đã apply trên Cargill_BinhDuong_v2): cột `VehicleInspection.GoodsType`, AllCode `GOODS_TYPE`, mở rộng `SP_GetListVehicleWeighedInput` + `sp_UpdateVehicleInspection`.

**Sửa / thêm**

| File | Thay đổi |
|---|---|
| `wwwroot/modules/obd-token.js` | Widget OBD dùng chung CartoFactory + WeighedInput |
| `Views/Car/ListWeighedInput.cshtml`, `WeighedInput.cshtml`, `weighedinput.js` | Cột mới + select GoodsType + Check |
| `cartofactory.js` / `CartoFactory.cshtml` | Gọi `_obdToken` |
| Entity/DAL/Repo/Controller | `GoodsType`, AttachObdList WeighedInput, UpdateStatus type=14 |

**Lưu ý:** Deploy WEB.CMS; Ctrl+F5. Tiến độ multi-SKU để sau (placeholder HTML).

---

## 2026-10-16 – CartoFactory: cột OBD nhận hàng (multi)

**Mục đích:** Gắn nhiều mã OBD vào từng xe ở bảng Chưa xử lý; suggest từ ObdSetting (ngày nghiệp vụ + version mới nhất); tạo mới NetWeight=0; lưu bảng quan hệ.

**Thêm mới**

| File | Nội dung |
|---|---|
| `Scripts/vehicle_inspection_obd.sql` | Bảng `VehicleInspectionObd` + SP suggest/get/attach/detach |
| `Entities/ViewModels/Car/VehicleInspectionObdModel.cs` | Model gắn OBD / suggest |

**Sửa**

| File | Thay đổi |
|---|---|
| `DAL/ObdConfigDAL.cs`, `Repositories/*ObdConfig*` | SuggestLatest, GetByVehicleIds, Attach/Detach |
| `Repositories/VehicleInspectionRepository.cs` | Load OBD khi list + Export Excel thêm cột |
| `Controllers/CarController.cs` | `SuggestObd`, `AttachVehicleObd`, `DetachVehicleObd` |
| `Views/Car/ListCartoFactory.cshtml`, `cartofactory.js`, `cms-list-page.css` | Token input cột **OBD nhận hàng** |

**Vận hành:** Chạy script `Scripts/vehicle_inspection_obd.sql` trên DB trước khi deploy CMS.

## 2026-10-16 – Chỉnh layout section + nút Xuất Excel

**Sửa**

| File | Thay đổi |
|---|---|
| `wwwroot/css/cms-list-page.css` | Title/search cùng line, cùng cỡ chữ; `th` `vertical-align: middle`; bỏ margin lệch |
| `Views/Car/*.cshtml`, `Views/ListCar/*.cshtml` | Mỗi bảng: `cms-head` (tên trái + search phải) rồi `cms-table` |
| `Views/Car/CartoFactory.cshtml` + SummaryReport | Nút **Xuất Excel**: icon trái + chữ phải |

## 2026-10-16 – Quy chuẩn UI danh sách CMS (theo mẫu ObdSetting)

**Mục đích:** Một style dùng chung cho các màn danh sách xe; ObdSetting giữ nguyên style riêng.

**Thêm mới**

| File | Nội dung |
|---|---|
| `wwwroot/css/cms-list-page.css` | `cms-page` / `cms-head` / `cms-table` / pin cột; load qua `_Layout` |

**Sửa**

| File | Thay đổi |
|---|---|
| `Views/Shared/_Layout.cshtml` | Link `cms-list-page.css` |
| `Views/Car/CartoFactory.cshtml`, `RegisteredVehicle.cshtml` | Áp dụng `cms-*`; bỏ scroll dọc cố định |
| `Views/Car/ListCartoFactory.cshtml`, `ListRegisteredVehicle.cshtml` | Pin STT/giờ/biển số; RegisteredVehicle sort mới nhất trước |
| `Views/Car/ProcessingIsLoading.cshtml`, `WeighedInput.cshtml`, `CallTheScale.cshtml` | Cùng layout `cms-*` |
| `Views/ListCar/ListVehicles.cshtml`, `CarCallList.cshtml` | Cùng layout `cms-*` |
| `Controllers/CarController.cs` | `ListRegisteredVehicle` / `ListCartoFactory`: `OrderByDescending(RegisterDateOnline)` |
| `wwwroot/modules/cartofactory.js`, `registeredvehicle.js` | Sort DESC + cột pin |

---

## 2026-10-16 – Rule cut-off: sau TIME_RESET chỉ hiện ở Danh sách xe đăng ký đến 00:00

**Mục đích:** Xe đăng ký sau giờ cut-off (AllCode.TIME_RESET, vd 17:23) không còn nhảy realtime sang
CartoFactory (trang có nút Excel, dù title UI ghi "Danh sách xe đăng ký"). Chỉ hiện ở `Car/RegisteredVehicle`
đến hết ngày; sau 00:00 ngày hôm sau mới vào CartoFactory qua SQL.

**Nguyên nhân vẫn thấy nhảy:** CMS chưa deploy bản publish theo kênh `_DK`, hoặc publisher cũ còn đẩy kênh CartoFactory.

**Sửa (chặn 3 lớp)**

| File | Thay đổi |
|---|---|
| `Services/RegistrationImportService.cs` | Sau cut-off publish Redis `_DK`; trước cut-off publish kênh CartoFactory |
| `Services/RedisSubscriberService.cs` | Nếu nhận nhầm trên kênh CartoFactory mà giờ ≥ cut-off → chuyển `ReceiveRegistration_DK`, không gửi `ReceiveRegistration` |
| `Controllers/CarController.cs` + `Views/Car/CartoFactory.cshtml` | Truyền `CART_CUTOFF_TIME` từ AllCode |
| `wwwroot/modules/cartofactory.js` | Bỏ qua SignalR `ReceiveRegistration` nếu giờ đăng ký ≥ cut-off |
| `appsettings.json` | `RealtimeChannelRegistered` |

**Lưu ý vận hành:** **Bắt buộc publish lại WEB.CMS + restart** (BackgroundService `RedisSubscriberService` chỉ nạp lúc start). Hard refresh (Ctrl+F5) trang CartoFactory.

---

## 2026-10-16 – Đẩy lại xe bị thiếu từ MongoDB + khôi phục quy tắc gốc

**Mục đích:** xe có trong MongoDB (FE đã cấp số) nhưng chưa vào SQL (message mất / n8n lỗi) được hiển thị
bằng icon nhấp nháy có số đếm cạnh tiêu đề "Danh sách xe đăng ký"; bấm icon mở lightbox để đẩy vào hệ thống.

**Khôi phục (theo yêu cầu, không đổi quy tắc dự án):**

- `SP_GetListVehicleInspection` trên `Cargill_BinhDuong_v2` đã ALTER lại đúng bản gốc (đã đối chiếu khớp).
- `Repositories/Repositories/VehicleInspectionRepository.cs` chép lại bản gốc.
- Xóa `source/Scripts/SP_GetListVehicleInspection_20261015.sql`.
- Mục 2026-10-15 bên dưới **không còn hiệu lực**.

**Thêm mới**

| File | Nội dung |
|---|---|
| `Services/RegistrationImportService.cs` | Kiểm tra xe đã có trong SQL + insert (có khóa), publish realtime, queue audio. Dùng chung cho API n8n và đẩy lại |
| `Services/RegistrationRecoveryService.cs` | Tính đợt hiện tại từ `TIME_RESET`, đối chiếu MongoDB ↔ SQL, đẩy xe thiếu theo số thứ tự |
| `Controllers/RegistrationRecoveryController.cs` | `Count`, `Popup`, `Push` (`[CustomAuthorize]`) |
| `Views/RegistrationRecovery/Popup.cshtml` | Lightbox danh sách xe thiếu + nút "Đẩy vào hệ thống" |
| `wwwroot/modules/registrationRecovery.js` | Đếm mỗi 30 giây, hiện/ẩn icon, mở lightbox, đẩy |

**Sửa**

| File | Thay đổi |
|---|---|
| `Controllers/API/RegistrationQueueController.cs` | Dùng `RegistrationImportService`; xe đã có trong SQL → `200 DUPLICATE` |
| `Views/Car/CartoFactory.cshtml` | Icon nhấp nháy + số đếm cạnh tiêu đề, CSS, nạp `registrationRecovery.js` |
| `Program.cs` | Đăng ký `RegistrationImportService`, `RegistrationRecoveryService` (singleton) |
| `appsettings.json` | Thêm section `MongoServer` |
| `Docs/README.md` | Thay mục 4.1 bằng quy tắc gốc, thêm mục 4.2 + sơ đồ, bảng cấu hình |

Bản sao trước khi sửa: `binh_duong/_backup/WEB.CMS_before_recovery_20261015/`.

**Lưu ý vận hành**

- Deploy phải thêm section `MongoServer` vào `appsettings.json` trên server; server CMS phải kết nối được MongoDB `103.163.216.60:27017`.
- Kiểm tra đọc dữ liệu thật lúc triển khai (không ghi): đợt 15/10 17:18 → 16/10 17:18 thiếu 4 xe – số 1 `30E45321`, 2 `30E11111`, 6 `30E4555`, 7 `30E852`.

---

## 2026-10-15 – Sửa màn "Danh sách xe đăng ký" không hiện xe (ĐÃ KHÔI PHỤC ngày 2026-10-16)

**Nguyên nhân:**
1. `SP_GetListVehicleInspection` lấy mốc đầu đợt = giờ đăng ký của xe `RecordNumber = 1`. Xe số 1–7 đợt 16/10 bị mất
   (n8n xóa message khỏi queue khi API lỗi SSL) → mốc NULL → danh sách trống.
2. CMS luôn dùng giờ reset hôm nay → xe đăng ký sau giờ chốt chỉ hiện từ 00:00.

**Sửa**

| File | Thay đổi |
|---|---|
| `Repositories/Repositories/VehicleInspectionRepository.cs` (`GetListCartoFactory`) | Đã qua giờ reset → dùng giờ reset ngày mai |
| `Scripts/SP_GetListVehicleInspection_20261015.sql` (mới, **đã chạy trên `Cargill_BinhDuong_v2`** lúc 22:58 15/10) | Lọc `[mốc − 1 ngày, mốc)`, bỏ phụ thuộc xe số 1 |
| `WEB.CMS/Docs/README.md` | Thêm mục 4.1 + sơ đồ |

Bản cũ: `binh_duong/_backup/SQL_before_window_fix_20261015/` (SP + Repository).

**Lưu ý vận hành**

- Phải deploy lại WEB.CMS (DLL `Repositories`) thì phần "hiện ngay sau giờ chốt" mới có hiệu lực; SP đã áp dụng ngay.
- Node RabbitMQ Trigger trên n8n phải đặt *Delete From Queue When = When Execution Finishes Successfully*.

---

## 2026-10-04 – Workflow n8n mẫu (chỉ tài liệu)

| File | Thay đổi |
|---|---|
| `Docs/n8n-registration-consumer.json` | Mới: Code parse `content` → HTTP Request gọi API → IF 200/400 ack, lỗi khác Stop and Error |
| `Docs/README.md` | Mục 7: hướng dẫn dán workflow vào n8n |

---

## 2026-10-04 – API nhận đăng ký xe từ n8n

**Mục đích:** n8n đọc queue `QUEUE_CAR_REGISTRATION_BINH_DUONG` (do XTECH-FRONTEND đẩy vào)
rồi gọi API này để ghi bảng `VehicleInspection`, thay cho luồng cũ gọi `api.longancargill.com`.

**Thêm mới**

| File | Nội dung |
|---|---|
| `Controllers/API/RegistrationQueueController.cs` | `POST /api/registration-queue/receive`: API key, validate, idempotent theo `MessageId`, gọi `sp_InsertVehicleInspection`, publish realtime, đẩy queue audio |
| `Models/RegistrationQueueMessage.cs` | Hợp đồng message (giống XTECH-FRONTEND) |
| `Docs/README.md`, `Docs/CHANGELOG.md` | Tài liệu |

**Sửa**

| File | Thay đổi |
|---|---|
| `Services/RedisConn.cs` | `Connect()` chỉ tạo 1 kết nối (có lock, `abortConnect=false`); thêm `EnsureConnected`, `SetIfNotExistsAsync`, `SetAsync(TimeSpan)`, `DeleteAsync` |
| `appsettings.json` | Thêm section `RegistrationConsumer` (`ApiKey`, `Site`, `RealtimeChannel`, `ProcessedKeyHours`) |

Bản sao trước khi sửa: `binh_duong/_backup/WEB.CMS_before_n8n_api_20261004/`.

**Lưu ý vận hành**

- Deploy phải bổ sung section `RegistrationConsumer` vào `appsettings.json` trên server và nhập cùng API key vào n8n.
- n8n phải ack message sau khi API trả 200 (xem README mục 7).
