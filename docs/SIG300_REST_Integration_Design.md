# Thiết kế tích hợp REST API — SICK SIG300

**Mục đích:** tổng hợp ví dụ C# tại `E:\1 Project\C#\RestAPISig300` và hợp đồng trong `SIG300 OpenAPI.json` thành flow, sơ đồ dữ liệu và cách kết nối cho VisionMasterViews. Đây là tài liệu thiết kế; không triển khai polling, REST client hay ghi PLC trong tài liệu này.

## 1. Kết luận nhanh

- PC là **HTTP client**, SIG300 là **HTTP server** trong mạng OT. Với REST, PC chủ động gọi `GET`; gateway không tự đẩy REST response về PC. Vì thế nếu cần dữ liệu theo lượt inspection, app phải request khi lượt chạy cần dữ liệu, hoặc poll theo lịch rồi xác định rõ dữ liệu có thể cũ bao lâu.
- Endpoint trong ví dụ và OpenAPI:

  ```text
  GET http://<gateway-ip>/iolink/v1/devices/<deviceAlias>/processdata/value?format=iodd
  ```

  Ví dụ đang dùng `192.168.0.15`, alias mặc định `master1port1` và `master1port2`.
- Response ở `format=iodd` có dạng tổng quát `getData.iolink.valid` + `getData.iolink.value` (object phụ thuộc IODD/thiết bị). Cần chỉ đọc dữ liệu khi `valid == true`.
- Không gửi request body cho GET. Không lấy phép scale của ví dụ làm chuẩn: biểu thức hiện tại chia số nguyên ở `/ 10`, rồi mới đổi sang float và `/ 100`, làm mất độ chính xác.
- MQTT Publish là một hướng giao tiếp khác: gateway publish tới broker, PC subscribe; không dùng REST GET để nhận MQTT.

## 2. REST flow chart

```mermaid
flowchart TD
    A[Settings: gateway IP/base URL, API path, timeout] --> B[Settings: device alias + source tag mapping]
    B --> C[VisionView cần dữ liệu cho inspection]
    C --> D{REST config enabled và hợp lệ?}
    D -- Không --> E[Không gọi gateway; báo cấu hình thiếu]
    D -- Có --> F[Ghép URL: /devices/{alias}/processdata/value?format=iodd]
    F --> G[HTTP GET bằng HttpClient dùng lại]
    G --> H{HTTP 2xx?}
    H -- Không --> I[Đọc status/error; log và dừng lượt ghi PLC]
    H -- Có --> J[Parse JSON response]
    J --> K{getData.iolink.valid == true?}
    K -- Không --> L[Đánh dấu dữ liệu không hợp lệ; không ghi PLC]
    K -- Có --> M[Resolve tag trong getData.iolink.value]
    M --> N{Tag tồn tại và kiểu/giá trị hợp lệ?}
    N -- Không --> O[Mapping/payload error; không ghi PLC]
    N -- Có --> P[Convert theo datatype, scale/Multiplier đã chốt]
    P --> Q[Map tới mapping PLC hiện có]
    Q --> R[Ghi qua Mc3EClient trong luồng inspection tuần tự]
    R --> S[Log kết quả/hiển thị trạng thái]
```

### Trình tự kết nối đề xuất

```mermaid
sequenceDiagram
    participant UI as Settings / VisionView
    participant App as VisionMasterViews
    participant GW as SIG300 REST API
    participant PLC as PLC (Mc3EClient)
    UI->>App: Lưu REST config + tag mapping
    Note over App: SettingsEditorService lưu draft trong transaction; secrets hiện lưu dạng rõ theo quyết định dự án
    UI->>App: Trigger inspection cần dữ liệu
    App->>GW: GET /iolink/v1/devices/{deviceAlias}/processdata/value?format=iodd
    GW-->>App: 200 JSON (getData, setData)
    App->>App: Kiểm HTTP, valid, alias/tag, datatype, scale
    alt Dữ liệu hợp lệ
        App->>PLC: Ghi địa chỉ mapping qua Mc3EClient
        PLC-->>App: Kết quả ghi
    else HTTP/payload/tag invalid hoặc timeout
        App->>App: Log lỗi; không ghi giá trị cũ/không hợp lệ vào PLC
    end
```

> Đây là flow mục tiêu cho một task runtime sau này. Hiện task SIG300-gateway mới lưu cấu hình/tag; chưa có REST request hay đoạn từ response tới PLC. Không giả định có thể viết PLC trước khi có chính sách lỗi, stale-data và mapping datatype được chốt.

## 3. Sơ đồ dữ liệu / bảng

### Sơ đồ quan hệ cấu hình hiện tại

```mermaid
erDiagram
    Sig300GatewayConfiguration {
        int Id PK "singleton = 1"
        bool Enabled
        string RestBaseUrl
        string RestPath
        string RestMethod
        int RestTimeoutMs
        string RestUsername
        string RestPassword
        string MqttHost
        int MqttPort
        string MqttClientId
        string MqttTopic
        int MqttQos
        int MqttKeepAliveSeconds
        string MqttUsername
        string MqttPassword
    }
    VisionViews ||--o{ MapPLCs : "VisionViewId"
    MapPLCs {
        int Id PK
        int VisionViewId FK
        string AddressRegister
        string ColumnName
        string Sig300Tag "nullable source tag"
        decimal Multiplier
        int AccessType
        bool IsTrigger
        bool IsDeleted
    }
```

`Sig300GatewayConfiguration` chứa cấu hình giao thức chung của app (một row, `Id=1`); `MapPLCs` giữ vai trò ánh xạ từng VisionView tới địa chỉ PLC. `Sig300Tag` là field nguồn tự do, chưa có runtime semantics. Bảng gateway hiện **không có** cột riêng cho `deviceAlias`, format, polling interval, TLS hoặc auth scheme; không nên giả vờ các thông số đó đã được lưu/áp dụng.

### Bảng thông số — giao thức REST

| Thành phần | Giá trị / nguồn | Ghi chú |
|---|---|---|
| Scheme/host | `http://<gateway-ip>` | OpenAPI server dùng HTTP; đặt địa chỉ gateway thật. Không suy ra port đặc biệt từ spec; HTTP mặc định không ghi port nghĩa là 80. |
| Base path | `/iolink/v1` | OpenAPI server template `http://{ipAddress}/{basePath}`, default basePath `iolink/v1`. |
| Device alias | `{deviceAlias}` | Path parameter bắt buộc; sample dùng alias mặc định `master1port1`, `master1port2`. Nên lấy alias đã cấu hình trong SIG300, không hardcode trong runtime. |
| Process value | `/devices/{deviceAlias}/processdata/value` | GET trả cả getData/setData tùy mode của port; chỉ đọc `getData` cho input. |
| Format | `?format=iodd` | enum API là `byteArray` hoặc `iodd`; IODD dễ map theo tên/value nhưng cần IODD support. |
| Request body | Không có | Sample tạo `StringContent("", ..., "text/plain")` cho GET; bỏ body trong client thật. |
| Response validation | HTTP 2xx, `getData.iolink.valid == true` | API cũng có lỗi 400/403/404/500/501; payload lỗi thường `{ "code": ..., "message": ... }`. |
| Authentication | Không được khai báo trong OpenAPI `securitySchemes` | Sample không gửi auth header. 403 có thể là permission denied; xác minh quyền REST trên firmware/master trước khi chọn Basic/Bearer. Đừng gửi username/password tùy ý. |
| Timeout | Giá trị cấu hình app | Dùng timeout hữu hạn/cancellation; OpenAPI không ấn định timeout hoặc chu kỳ. |
| Connection lifetime | `HttpClient` dùng lại | Sample đã tạo một client ngoài vòng lặp; giữ nguyên nguyên tắc đó, không tạo mới mỗi request. |

### Bảng mapping đề xuất cho runtime

| Nguồn SIG300 | Cấu hình nhận diện | Dữ liệu trích | Đích | Quy tắc |
|---|---|---|---|---|
| Port IO-Link | `deviceAlias` (ví dụ `master1port1`) | `getData.iolink.valid` | trạng thái dữ liệu | `false`/missing = invalid, tuyệt đối không ghi PLC |
| Tag IODD | key trong `getData.iolink.value`, ví dụ `Distance` hoặc tên cụ thể trong IODD OD200 | object `{ "value": number }` | `MapPLCs.Sig300Tag` → `MapPLCs.AddressRegister` | key phân biệt theo IODD; exact spelling/case phải xác nhận từ response thiết bị |
| Measurement demo | `MDC___Measurement_value` theo sample model | nested `value` (integer raw trong class sample) | PLC register theo map | raw scale/đơn vị chưa được suy ra chắc chắn; xác minh IODD/manual; dùng decimal, không chia integer |
| PLC output | `MapPLCs.AddressRegister` | giá trị đã validate/scale | Mc3EClient | chỉ áp dụng hệ số sau khi chốt ý nghĩa `Multiplier`; giữ luồng tuần tự `VisionRuntime.RunGate` |

**Quy ước khóa mapping cần chốt trước runtime:** `MapPLCs.Sig300Tag` một mình chỉ giữ key, nhưng ví dụ có nhiều device alias. Đề xuất hoặc thêm `DeviceAlias` thành field mapping (đúng mô hình nhiều port), hoặc quy ước có cấu trúc như `master1port1:Distance` và parse hai phần. Không dùng `RestPath` làm nơi nhét alias của từng mapping nếu nhiều port dùng cùng gateway. Đây là quyết định schema/UI cho task runtime; task hiện tại chưa sửa.

## 4. JSON response và điểm khác biệt của sample

OpenAPI 1.0.2 mô tả response mẫu `format=iodd`:

```json
{
  "getData": {
    "iolink": {
      "valid": true,
      "value": {
        "Distance": { "value": 55 },
        "Quality": { "value": 12 }
      }
    },
    "iqValue": true
  },
  "setData": {
    "iolink": {
      "valid": true,
      "value": { "Buzzer": { "value": 5 } }
    }
  }
}
```

OpenAPI cho `iolink.value` ba dạng: byte array, simple value và object phức hợp của IODD. Tên field không cố định toàn SIG300 mà phụ thuộc thiết bị/representation. Ví dụ OD200 khai báo key `MDC___Measurement_value`, `MDC___Scale`, `SSC_1`… trong class, vì thế chỉ hợp lệ khi response thực tế của OD200 trả các key đó. Các class typed cứng này không parse mọi IODD device.

Đường tính của sample:

```csharp
(float)((int)raw / 10) / 100
```

Do `(int)raw / 10` là phép chia integer, chữ số dư bị loại trước khi chuyển sang float. Không sao chép công thức này. Cần đọc scale/engineering unit theo IODD của sensor; chỉ sau đó convert `decimal` bằng phép toán thập phân và kiểm range PLC.

## 5. Ví dụ gọi REST an toàn hơn (minh họa)

Ví dụ dưới đây chỉ minh họa cách gọi/đọc response bằng `HttpClient` và Newtonsoft.Json (dependency app đã có), không phải code đã tích hợp vào runtime. `httpClient` phải được dùng lại lâu dài. URL encode alias/tag nếu giá trị có ký tự đặc biệt.

```csharp
var url = baseUrl.TrimEnd('/') + "/devices/" + Uri.EscapeDataString(deviceAlias)
    + "/processdata/value?format=iodd";
using (var response = await httpClient.GetAsync(url, cancellationToken).ConfigureAwait(false))
{
    var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
    if (!response.IsSuccessStatusCode)
        throw new HttpRequestException("SIG300 HTTP " + (int)response.StatusCode + ": " + body);

    var json = JObject.Parse(body);
    var valid = (bool?)json["getData"]?["iolink"]?["valid"];
    if (valid != true)
        throw new InvalidOperationException("SIG300 process data is invalid.");

    // deviceAlias/tag path must be selected by configuration and match this device's IODD.
    var valueToken = json["getData"]?["iolink"]?["value"]?[tagName]?["value"];
    if (valueToken == null || valueToken.Type != JTokenType.Integer && valueToken.Type != JTokenType.Float)
        throw new InvalidOperationException("SIG300 tag is missing or is not numeric: " + tagName);

    decimal rawValue = valueToken.Value<decimal>();
    // Apply sensor-specific scale only after confirming IODD engineering unit.
}
```

Yêu cầu xử lý runtime: timeout/cancellation; phân biệt HTTP lỗi, JSON lỗi, `valid=false`, tag không tồn tại/type mismatch; không dùng kết quả cũ im lặng; log đủ alias/tag/status nhưng không ghi credential; chặn hoặc báo lỗi trước ghi PLC nếu scale vượt miền PLC. Không `.Result`/`.Wait()` trên UI/runtime async path.

## 6. Kết nối thực tế

1. Nối PC và SIG300 vào mạng cho phép định tuyến giữa hai thiết bị; đặt IP/route/subnet phù hợp, xác nhận bằng ping hoặc công cụ mạng (ping chỉ chứng minh ICMP, không chứng minh REST).
2. Dùng `deviceAlias` trong cấu hình port của master. Theo OpenAPI alias mặc định được hình thành `masterNportM`; sample đang dùng `master1port1` và `master1port2`.
3. Trên PC mở browser/curl/Postman và gọi GET thử:

   ```powershell
   curl.exe -i "http://192.168.0.15/iolink/v1/devices/master1port1/processdata/value?format=iodd"
   ```

   Ví dụ IP/alias lấy từ sample, phải thay bằng IP/alias thực. Không kèm body. Nếu 403, kiểm tra access rights cho REST client; nếu 404, kiểm tra alias/port/device online; nếu 400 với code 601, IODD representation có thể không sẵn có — thử `format=byteArray` để lấy raw bytes và cần decoder theo IODD.
4. So sánh JSON trả về với model/IEDD của sensor thật; xác nhận tag, kiểu số, scale, unit, cờ validity, range và chu kỳ cập nhật.
5. Chỉ sau GET ổn định mới cấu hình app. Với yêu cầu inspection đồng bộ, thiết kế ưu tiên gọi theo lượt inspection; không poll nhanh tùy ý. Nếu chọn polling nền thì phải chốt freshness/staleness, chu kỳ, reconnect và behavior khi gateway mất kết nối.
6. Nếu chọn MQTT thay REST, cấu hình SIG300 publisher tới broker, PC subscribe topic và parse payload riêng. REST endpoint/path/auth không áp dụng cho MQTT.

## 7. Tham chiếu

- Sample project: `E:\1 Project\C#\RestAPISig300\RestAPISig300\Program.cs`, `OD200_IOLink.cs`.
- OpenAPI: `E:\1 Project\C#\RestAPISig300\SIG300 OpenAPI.json`, OpenAPI 3.0.1, SICK IO-Link Master 1.0.2; bản trong ZIP có cùng tên.
- Endpoint: `GET /devices/{deviceAlias}/processdata/value`, query `format` (`byteArray`/`iodd`), response schema `deviceProcessDataValueGet` → `processDataValue`.
