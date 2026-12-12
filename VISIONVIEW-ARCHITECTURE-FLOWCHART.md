# Flowchart: Solution chung và VisionView theo Flow

Xem quy tắc và thứ tự triển khai trong `VISIONVIEW-ARCHITECTURE-PLAN.md`.

## 1. Khởi động và gắn Flow

```mermaid
flowchart TD
    A["Mở App: đọc AppSettings và VisionViews chưa xóa mềm"] --> B["Khôi phục trạng thái panel và footer"]
    B --> C{"Có SolutionPath?"}
    C -- "Không" --> D["App vẫn mở; view báo chưa cấu hình và khóa Trigger"]
    C -- "Có" --> E["Nạp Solution chung một lần trong tiến trình"]
    E --> F{"Nạp thành công?"}
    F -- "Không" --> G["App vẫn mở; view báo lỗi Solution và khóa Trigger"]
    F -- "Có" --> H["Với từng VisionView: tìm Flow đã lưu"]
    H --> I{"Flow tồn tại?"}
    I -- "Không" --> J["Chỉ view đó báo thiếu Flow và khóa Trigger"]
    I -- "Có" --> K["Gắn Flow; liệt kê tool nhóm và tool con"]
    K --> L{"Tool đã lưu còn tồn tại?"}
    L -- "Có" --> M["Khôi phục tool đã chọn"]
    L -- "Không" --> N["Chọn và lưu tool đầu tiên; nếu không có tool thì để trống"]
    M --> P["View sẵn sàng; ComboBox Tool chỉ đổi vùng render"]
    N --> P
```

Settings vẫn truy cập được khi chưa cấu hình hoặc nạp Solution thất bại.

## 2. Đổi Solution chung

```mermaid
flowchart TD
    A["Chọn SolutionPath trong Cài đặt chung"] --> B{"File .solw tồn tại và đọc được?"}
    B -- "Không" --> C["Báo lỗi; không lưu"]
    B -- "Có" --> D["Cảnh báo trước khi lưu: phải khởi động lại để áp dụng"]
    D --> E["Lưu SolutionPath vào AppSettings"]
    E --> F{"Xác nhận khởi động lại ngay?"}
    F -- "Có" --> G["Đóng an toàn; App tự khởi động lại và nạp Solution mới"]
    F -- "Không" --> H["Giữ đường dẫn mới đã lưu; tiếp tục dùng Solution cũ trong phiên này"]
```

Thay đổi ẩn/hiện panel kết quả hoặc footer được áp dụng và lưu ngay, không cần khởi động lại.

## 3. Thêm, sửa và xóa VisionView

```mermaid
flowchart TD
    A["Thêm hoặc sửa VisionView trong Settings"] --> B["Chọn Flow từ Solution đang nạp; không nhập tay"]
    B --> C{"Flow đã thuộc view khác chưa xóa mềm?"}
    C -- "Có" --> D["Chặn lưu; báo tên view đang dùng Flow"]
    C -- "Không" --> E["Cấu hình Tool Result theo VisionViewId: chọn tool thuộc Flow và các cột"]
    E --> F["Lưu VisionView và cấu hình"]
    F --> G{"View mới hoặc vừa đổi Flow?"}
    G -- "Có" --> H["Chọn và lưu tool hiển thị đầu tiên; nếu không có thì để trống"]
    G -- "Không" --> I["Giữ lựa chọn tool hiển thị hiện tại"]
    J["Xóa VisionView"] --> K["Xóa mềm; giải phóng Flow; giữ cấu hình và lịch sử"]
```

## 4. Trigger, render và lưu kết quả

```mermaid
flowchart TD
    A["Trigger trên một VisionView có Flow hợp lệ"] --> B["Điều phối: hàng đợi tuần tự; chỉ chạy song song khi đã xác minh an toàn"]
    B --> C["Chạy đúng Flow của view một lần"]
    C --> D{"Chạy thành công?"}
    D -- "Không" --> E["Báo lỗi lượt chạy; không lưu kết quả mới"]
    D -- "Có" --> F["Cập nhật vùng render theo tool đang xem"]
    F --> G{"Tool Result và các cột đã cấu hình còn hợp lệ?"}
    G -- "Không" --> H["Vẫn hiển thị ảnh; cảnh báo; giữ lịch sử và không lưu kết quả mới"]
    G -- "Có" --> I["Đọc dữ liệu từ Tool Result; lưu theo VisionViewId"]
    I --> J["Cập nhật panel kết quả và footer/DataGridView nếu đang hiện"]
```
