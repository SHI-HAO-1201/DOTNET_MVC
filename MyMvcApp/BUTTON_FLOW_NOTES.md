# MyMvcApp: bản đồ trang và luồng nút

Tài liệu này mô tả luồng đang có trong mã nguồn hiện tại. Đường dẫn bên dưới tính từ thư mục `MyMvcApp`. Link thường gửi `GET`; form lưu dữ liệu gửi `POST`; JavaScript phía trình duyệt chỉ thay đổi dữ liệu local nếu được ghi rõ. Cập nhật tài liệu khi đổi view, action hoặc selector mà JavaScript sử dụng.

## 1. Khởi động, định tuyến và layout

| File | Vai trò |
|---|---|
| `Program.cs` | Đăng ký MVC, SQL Server, cookie authentication, authorization và `SharedAdminStore`; áp dụng migration khi khởi động; route mặc định là `{controller=Home}/{action=Index}/{id?}`. `--create-admin` chạy prompt tạo/cập nhật admin rồi thoát. `--repair-motorcycle-images` chạy migration và SQL sửa ảnh rồi thoát, không khởi động web server. |
| `Views/_ViewImports.cshtml` | Import namespace và bật Razor Tag Helpers (`asp-action`, `asp-for`, ...). |
| `Views/_ViewStart.cshtml` | Dùng `Views/Shared/_Layout.cshtml` cho view thông thường. |
| `Views/Admin/_ViewStart.cshtml` | Dùng `Views/Shared/_AdminLayout.cshtml` cho trang admin. |
| `Views/Shared/_Layout.cshtml` | Header/footer cửa hàng, điều hướng, menu tài khoản, giỏ hàng; nạp `site.js` và `password-toggle.js`. |
| `Views/Shared/_AdminLayout.cshtml` | Sidebar, menu admin, topbar, đăng xuất; nạp `admin.js`. Menu admin được khai báo tại đầu file này. |
| `Views/Shared/Error.cshtml` | Trang lỗi dùng bởi `HomeController.Error`. |
| `wwwroot/js/site.js` | Giỏ hàng, yêu thích, render giỏ/yêu thích và chuẩn bị `cartJson` khi gửi checkout. |
| `wwwroot/js/password-toggle.js` | Xử lý nút có `data-password-toggle` trên form đăng nhập/đăng ký. |
| `wwwroot/js/admin.js` | Menu mobile, tìm/lọc bảng chung, lọc trạng thái đơn, chart dashboard và một số điều khiển minh họa. |
| `wwwroot/css/site.css`, `wwwroot/css/admin.css` | Trình bày giao diện; không xử lý nghiệp vụ lưu dữ liệu. |

Controller đặt theo nhóm chức năng nhưng URL vẫn dùng tên controller thông thường:

- Cửa hàng: `Controllers/User/HomeController.cs`, `MotorController.cs`, `ShoppingController.cs`, `AccountController.cs` tạo các URL `Home/*`, `Motor/*`, `Shopping/*`, `Account/*`.
- Admin: `Controllers/Admin/AdminController.cs` tạo các URL `Admin/*`; controller yêu cầu role `Admin`.
- Razor tìm các view cửa hàng trong `Views/User/{Controller}/{Action}.cshtml` nhờ cấu hình `ViewLocationFormats` trong `Program.cs`. View admin nằm trong `Views/Admin`.
- Login dùng `Account/Login`; `Admin/Login` chỉ chuyển hướng về trang login chung. Cookie role admin có `Admin` và `QuanTriVien`; các trang admin được bảo vệ bằng `[Authorize(Roles = "Admin")]`.

## 2. Luồng cửa hàng

| Trang/nút | Luồng hiện tại |
|---|---|
| Header/footer | `Views/Shared/_Layout.cshtml`: Trang chủ → `Home/Index`; Xe mô tô → `Motor/Index`; bộ sưu tập, ưu đãi, tạp chí, showroom và liên hệ → các action tương ứng của `HomeController`; danh mục Honda/Yamaha → `Motor/ByCategory?brand=...`; giỏ hàng → `Shopping/Cart`. |
| Trang chủ | `Views/User/Home/Index.cshtml` nhận xe, ưu đãi và đánh giá từ `HomeController.Index`. Nút thêm xe vào giỏ là `.add-cart[data-id]`, được `site.js` lưu vào localStorage. |
| Các trang nội dung | `Views/User/Home/Collections.cshtml`, `Magazine.cshtml`, `Offers.cshtml`, `Showroom.cshtml`, `About.cshtml`, `Privacy.cshtml`, `Contact.cshtml`. Offers đọc khuyến mãi đang hiệu lực; các trang còn lại chủ yếu là nội dung/link điều hướng. Form Contact POST `Home/Contact` nhưng chỉ hiện thông báo đã gửi, **chưa lưu SQL hoặc gửi email**. |
| Danh sách xe | `Views/User/Motor/Index.cshtml`: tìm kiếm, lọc giá/hãng/dòng và sắp xếp chạy trên card đã tải bằng JavaScript trong view. Link mở `Motor/Details/{id}`; nút thêm giỏ/yêu thích xử lý tại `site.js`. Xe hết hàng có link tới form tư vấn ở trang chi tiết. |
| Xe theo hãng/dòng | `Views/User/Motor/ByCategory.cshtml` → `MotorController.ByCategory`. Tham số `brand` được đối chiếu với `Brand`, hoặc `Type` nếu khớp dòng xe. |
| Chi tiết xe | `Views/User/Motor/Details.cshtml`: thêm giỏ/yêu thích chạy trên browser; gửi đánh giá POST `Motor/SubmitReview` → validate `ReviewInput` → ghi `Reviews`; yêu cầu xe đang nhập POST `Motor/RequestIncomingProduct` → kiểm tra xe còn active và tồn bằng 0 → ghi `ProductContactRequests`. Admin xử lý yêu cầu trong trang Khách hàng. |
| Giỏ hàng | `Views/User/Shopping/Cart.cshtml` và `site.js`: thêm, tăng/giảm số lượng, xóa dòng/xóa giỏ, tính tiền và badge đều dùng localStorage `motospeed-cart`; chưa ghi đơn vào SQL. Yêu thích dùng `motospeed-saved`. |
| Checkout | Link từ giỏ mở GET `Shopping/Checkout`. `site.js` dựng phần tóm tắt và đặt `cartJson` trước khi POST form về cùng action. Server kiểm tra thông tin người nhận, phương thức thanh toán, giỏ, giá/tồn kho và khuyến mãi; tạo/cập nhật khách hàng, trừ tồn, ghi `Orders`/`OrderItems` và lượt dùng khuyến mãi trong transaction. Giá và tồn từ browser không có thẩm quyền. Sau thành công trang hiển thị mã đơn và xóa `motospeed-cart` ở browser. |
| Đăng nhập/đăng ký | `Views/User/Account/Login.cshtml`, `Register.cshtml` → `Account/Login`, `Account/Register`. Login thử admin qua `SharedAdminStore`, sau đó thử khách trong bảng `Customers`; đăng ký hash mật khẩu và tạo session role Customer. Nút hiện mật khẩu gọi `password-toggle.js`. |
| Quên mật khẩu | `ForgotPassword.cshtml` POST `Account/ForgotPassword`; hiện chỉ hướng dẫn liên hệ cửa hàng, chưa gửi email hoặc reset mật khẩu. |
| Tài khoản khách | `Profile.cshtml` GET/POST `Account/Profile` đọc/ghi khách hiện đăng nhập. `Orders.cshtml` chỉ đọc đơn theo customer ID. `Reviews.cshtml` hiển thị đánh giá theo email và cho gửi đánh giá tới `Motor/SubmitReview`. `Saved.cshtml` đọc danh sách yêu thích từ localStorage, không phải danh sách lưu SQL. |
| Đăng xuất | Form trong menu khách POST `Account/Logout`; xóa cookie và chuyển về trang chủ. |

## 3. Luồng admin

Mục menu, nhãn và active route được khai báo trong `Views/Shared/_AdminLayout.cshtml`. Các thao tác ghi dữ liệu thường là form POST có anti-forgery token do Tag Helper sinh; action phía server kiểm tra lại dữ liệu rồi lưu bằng EF Core.

| Menu/trang | Nút và action đích | Kết quả |
|---|---|---|
| Tổng quan — `Views/Admin/Dashboard.cshtml` | Làm mới chỉ reload trang; các thẻ nhanh mở Đơn hàng, Khách hàng#customer-requests, Đánh giá, Kho. Chọn tháng trên chart chỉ đổi nội dung phía browser. | Số liệu dashboard được dựng từ SQL trong `AdminController`; chart không gọi API. |
| Sản phẩm — `Products.cshtml`, `ProductForm.cshtml` | Thêm/Sửa mở `CreateProduct`/`EditProduct`; form POST `SaveProduct`; Ngừng bán POST `DeleteProduct`; Ẩn/Hiện POST `ToggleProductVisibility`; Xuất CSV GET `ExportProducts`. | Đọc/ghi sản phẩm trong bảng xe (`dbo.XeMays`). Tìm/lọc chạy phía browser; toggle giữ vị trí cuộn trước khi redirect. |
| Kho hàng — `Inventory.cshtml` | Lập phiếu ở từng xe hoặc nút đầu trang mở `InventoryReceipts` kèm `motorcycleId` nếu có. Chi nhánh mở `Branches`. Tìm/lọc tồn chạy trong view. | Trang này xem tồn showroom chính; không còn nút cập nhật tồn trực tiếp. Nhập/xuất cần lập phiếu. |
| Chi nhánh — `Branches.cshtml` | GET `Branches`; thêm POST `SaveBranch`; bật/ngừng POST `ToggleBranchStatus`; link tới phiếu kho. | Thêm chi nhánh, quản lý địa chỉ và trạng thái. Không cho ngừng showroom chính; chi nhánh còn tồn dương phải xuất hết trước. Địa chỉ showroom chính lấy từ cài đặt cửa hàng nếu chi nhánh chưa có địa chỉ. |
| Phiếu nhập/xuất — `InventoryReceipts.cshtml` | Chọn loại phiếu/chi nhánh/sản phẩm; JavaScript gọi GET `Admin/InventoryStock?branchId=...&motorcycleId=...` để hiện tồn và giới hạn số xuất; submit POST `SaveInventoryReceipt`. Các thẻ số dư chọn chi nhánh; thanh công cụ tìm/lọc lịch sử chạy tại browser. | Ghi `InventoryMovements`. Phiếu showroom chính cập nhật số tồn sản phẩm; số dư chi nhánh khác tính từ sổ nhập/xuất. Server kiểm tra tồn lần cuối trước khi xuất. |
| Đơn hàng — `Orders.cshtml` | Select trạng thái POST `UpdateOrderStatus`; xóa POST `DeleteOrder`; tìm và các tab trạng thái dùng `admin.js`. | Đổi sang hủy trả tồn; mở lại đơn hủy kiểm tra/trừ tồn. Xóa đơn chưa hủy cũng hoàn tồn. |
| Đặt hàng tại quầy — `CounterOrder.cshtml` | Form POST `CreateCounterOrder`; chọn xe còn hàng, nhập thông tin khách và số lượng. JS chỉ tính tạm tính/hiển thị tồn từ option. | Server kiểm tra tồn, tạo/cập nhật khách theo email, tạo đơn trạng thái Processing với thanh toán tại quầy và trừ tồn. Sau đó chuyển về danh sách đơn. |
| Khách hàng — `Customers.cshtml`, `CustomerForm.cshtml` | Danh sách khách: thêm/sửa/xóa qua `CreateCustomer`, `EditCustomer`, `SaveCustomer`, `DeleteCustomer`. Cùng trang có phần Yêu cầu tư vấn xe: POST `MarkProductContactRequest` hoặc `DeleteProductContactRequest`. | Hồ sơ khách đọc/ghi `Customers`; chặn xóa khách có đơn. Yêu cầu tư vấn đọc `ProductContactRequests`; đánh dấu chỉ đổi cờ liên hệ, không gửi tin tự động. `ProductContactRequests` cũ chỉ redirect về `Customers#customer-requests`. |
| Khuyến mãi — `Promotions.cshtml`, `PromotionForm.cshtml` | GET `CreatePromotion`/`EditPromotion`; POST `SavePromotion`/`DeletePromotion`. | Đọc/ghi `Promotions`; checkout kiểm tra hiệu lực, giới hạn và cập nhật lượt dùng. |
| Đánh giá — `Reviews.cshtml` | POST `SaveReviewReply`, `ToggleReviewVisibility`, `DeleteReview`. | Lưu phản hồi, đổi hiển thị hoặc xóa trong `Reviews`; chỉ đánh giá được bật mới xuất hiện ở cửa hàng. |
| Báo cáo — `Reports.cshtml` | Lọc ngày GET `Reports`; xuất CSV GET `ExportReport`. | Chỉ đọc/tổng hợp dữ liệu đơn hàng, không thay đổi dữ liệu. |
| Nhân viên — `Staff.cshtml`, `StaffForm.cshtml` | GET `CreateStaff`/`EditStaff`; POST `SaveStaff`/`DeleteStaff`. Trường showroom là combobox từ các chi nhánh đang hoạt động. | Đọc/ghi `StaffMembers`; lưu chi nhánh theo tên. |
| Cài đặt — `Settings.cshtml` | POST `SaveSettings`. | Lưu `StoreSettings`; địa chỉ được dùng làm địa chỉ mặc định showroom chính. Cờ thanh toán được checkout đọc để bật/tắt lựa chọn. |
| Đăng xuất admin | Form trong `_AdminLayout.cshtml` POST `Admin/Logout`. | Xóa cookie và chuyển về login chung. |

## 4. JavaScript: thao tác local, lọc và request

- `site.js` lưu giỏ trong `localStorage` key `motospeed-cart`, yêu thích trong `motospeed-saved`; cập nhật badge, render cart/favorites, sửa số lượng và chuẩn bị JSON gửi checkout. Các bước này không ghi SQL cho tới khi submit checkout.
- `admin.js` mở/đóng sidebar mobile, reload trang, tìm bảng có `data-table-search`, lọc dropdown toolbar, lọc tab trạng thái đơn và cập nhật biểu đồ dashboard phía browser. Các `data-demo-action`, tab lọc chung không gắn với dữ liệu thật chỉ hiện toast; toast không có nghĩa là đã lưu.
- JavaScript inline trong `Inventory.cshtml`, `InventoryReceipts.cshtml`, `CounterOrder.cshtml` xử lý lọc tồn, tải tồn qua `fetch` tới `InventoryStock`, hoặc tính tạm tính. Ngoài endpoint tồn này, các thao tác ghi chính dùng MVC form POST, không phải API JSON.
- Bootstrap dropdown/collapse được xử lý bởi `bootstrap.bundle.min.js`. jQuery và unobtrusive validation không còn được dùng/nạp; validation quan trọng nằm ở server và một phần ở thuộc tính HTML như `required`/`min`.

## 5. Dữ liệu và schema

| File/nhóm | Vai trò |
|---|---|
| `Data/AppDbContext.cs` | DbSet và mapping EF Core. Xe dùng bảng `XeMays`; các bảng nghiệp vụ gồm Customers, Orders, OrderItems, Reviews, ProductContactRequests, Promotions, StoreSettings, StaffMembers, InventoryMovements, InventoryBranches. |
| `Data/Motorcycle.cs`, `Data/MotorcycleCatalog.cs`, `Data/MotorcycleImageCatalog.cs` | Entity/trạng thái xe, catalog và ánh xạ URL ảnh thay thế. |
| `Data/InventoryBranch.cs`, `Data/InventoryMovement.cs` | Chi nhánh và từng giao dịch nhập/xuất. |
| `Data/DatabaseInitializer.cs`, `Migrations/*.cs` | Áp migration khi app khởi động; migration mới dùng để thay schema/seed dữ liệu. |
| `Models/Admin/*`, `Models/User/*` | Input model và view model theo khu vực; validation phía server nằm trên input model/controller. |
| `Services/Admin/SharedAdminStore.cs` | Xác thực admin dùng chung với schema ASP.NET Identity hiện hữu và lệnh tạo/cập nhật tài khoản admin từ terminal. |

## 6. Cách lần theo hoặc bổ sung một nút

1. Tìm chữ nút, `asp-action`, `id`, class hoặc `data-*` bằng `rg` trong `Views` và `wwwroot/js`.
2. Với link, lần `asp-controller`/`asp-action`/`asp-route-*` tới action GET. Với form, xem `method` và action POST.
3. Với nút `type="button"` hoặc `data-*`, tìm listener trong `site.js`, `admin.js` hoặc `@section Scripts` của view. Xác định nó chỉ đổi DOM/localStorage hay có gọi `fetch`.
4. Để xác nhận có lưu SQL, kiểm tra action có ghi entity và gọi `SaveChangesAsync`; kiểm tra quyền, validation và anti-forgery cho POST.
5. Nếu cần dữ liệu mới, lần từ controller/view model → entity trong `Data` → mapping `AppDbContext` → migration.

Không thêm đường dẫn tuyệt đối theo máy cá nhân vào tài liệu. Khi chuyển view/controller hoặc xóa một màn hình, cập nhật đúng bảng luồng ở trên và xóa mọi mô tả cũ trùng lặp.
