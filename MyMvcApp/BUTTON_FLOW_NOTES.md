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

## 7. Tra cứu nút: bấm nút nào, làm gì, nằm ở file nào

Các đường dẫn trong cột **File chứa nút** tính từ `MyMvcApp`. Với nút gửi form, cột **Nơi xử lý** chỉ action nhận dữ liệu; với nút phía trình duyệt, cột này chỉ JavaScript xử lý. Các liên kết điều hướng là thẻ `<a>` nhưng được liệt kê chung để dễ tra menu.

### Cửa hàng

| Nút / thao tác | Khi bấm | File chứa nút | Nơi xử lý / đích |
|---|---|---|---|
| Menu Trang chủ, Xe mô tô, Bộ sưu tập, Ưu đãi, Tạp chí, Showroom, Liên hệ | Mở trang tương ứng | `Views/Shared/_Layout.cshtml` | `HomeController` hoặc `MotorController` theo `asp-controller`/`asp-action` |
| Menu tài khoản: Đăng nhập, Tạo tài khoản | Mở trang xác thực | `Views/Shared/_Layout.cshtml` | `AccountController.Login`, `AccountController.Register` |
| Menu tài khoản: Hồ sơ, Đơn hàng, Xe yêu thích, Đánh giá của tôi | Mở khu vực tương ứng của khách đã đăng nhập | `Views/Shared/_Layout.cshtml`; các trang trong `Views/User/Account/` | `AccountController.Profile`, `Orders`, `Saved`, `Reviews` |
| Đăng xuất khách/admin | Gửi POST đăng xuất, xóa cookie | `Views/Shared/_Layout.cshtml` | `AccountController.Logout` hoặc `AdminController.Logout` |
| Menu trên điện thoại | Mở/đóng điều hướng chính | `Views/Shared/_Layout.cshtml` | Bootstrap `bootstrap.bundle.min.js` |
| Thêm vào giỏ | Thêm xe hoặc tăng số lượng trong giỏ localStorage; cập nhật badge | `Views/User/Motor/Index.cshtml`, `Details.cshtml`; nút được dựng thêm trong `wwwroot/js/site.js` | `wwwroot/js/site.js`, key `motospeed-cart` |
| Yêu thích / bỏ yêu thích | Lưu hoặc bỏ xe trong danh sách yêu thích trên trình duyệt | Nút được dựng trong `wwwroot/js/site.js` dựa trên card/chi tiết xe | `wwwroot/js/site.js`, key `motospeed-saved` |
| Tăng/giảm số lượng, xóa dòng, Xóa tất cả | Cập nhật giỏ và tổng tiền trên trình duyệt | `Views/User/Shopping/Cart.cshtml` | `wwwroot/js/site.js`; dữ liệu giỏ nằm trong localStorage |
| Tiếp tục chọn xe / Khám phá bộ sưu tập | Mở danh sách xe | `Views/User/Shopping/Cart.cshtml`, `Views/User/Account/Saved.cshtml`, `Orders.cshtml` | `MotorController.Index` |
| Tiến hành đặt hàng | Mở trang checkout | `Views/User/Shopping/Cart.cshtml` | `ShoppingController.Checkout` GET |
| Gửi đơn đặt xe | Gửi thông tin checkout và `cartJson`; server kiểm tra giỏ, giá, tồn rồi tạo đơn | `Views/User/Shopping/Checkout.cshtml` | `ShoppingController.Checkout` POST; `wwwroot/js/site.js` chuẩn bị JSON và xóa giỏ sau khi đặt thành công |
| Áp dụng bộ lọc / Xóa bộ lọc | Lọc hoặc khôi phục danh sách xe đang hiển thị | `Views/User/Motor/Index.cshtml` | JavaScript trong `Index.cshtml`; không ghi SQL |
| Ảnh/tên xe, xem chi tiết | Mở trang chi tiết mẫu xe | `Views/User/Motor/Index.cshtml`, `ByCategory.cshtml` | `MotorController.Details` |
| Để lại thông tin / Gửi thông tin liên hệ | Gửi yêu cầu tư vấn mẫu xe đang nhập | `Views/User/Motor/Index.cshtml` (link) và `Details.cshtml` (form) | `MotorController.RequestIncomingProduct` POST; lưu `ProductContactRequests` |
| Gọi tư vấn / Đặt lịch lái thử | Mở trang liên hệ | `Views/User/Motor/Details.cshtml` | `HomeController.Contact` GET |
| Gửi đánh giá | Gửi nhận xét về xe | `Views/User/Motor/Details.cshtml`, `Views/User/Account/Reviews.cshtml` | `MotorController.SubmitReview` POST; lưu `Reviews` |
| Lưu thay đổi hồ sơ | Gửi tên, điện thoại, địa chỉ để cập nhật tài khoản | `Views/User/Account/Profile.cshtml` | `AccountController.Profile` POST |
| Hiện/ẩn mật khẩu | Chuyển input giữa `password` và `text` | `Views/User/Account/Login.cshtml`, `Register.cshtml` | `wwwroot/js/password-toggle.js` |
| Đăng nhập / Tạo tài khoản | Gửi thông tin xác thực hoặc đăng ký | `Views/User/Account/Login.cshtml`, `Register.cshtml` | `AccountController.Login`, `Register` POST |
| Quên mật khẩu / Gửi hướng dẫn | Gửi email tới form hướng dẫn khôi phục | `Views/User/Account/Login.cshtml`, `ForgotPassword.cshtml` | `AccountController.ForgotPassword`; hiện chỉ hiện hướng dẫn, chưa gửi email/reset mật khẩu |
| Gửi liên hệ | Gửi form liên hệ và hiện thông báo | `Views/User/Home/Contact.cshtml` | `HomeController.Contact` POST; hiện chưa lưu SQL hoặc gửi email |

### Quản trị

| Nút / thao tác | Khi bấm | File chứa nút | Nơi xử lý / đích |
|---|---|---|---|
| Các mục menu Tổng quan, Sản phẩm, Đơn hàng, Khách hàng, Kho hàng, Đặt hàng tại quầy, Khuyến mãi, Đánh giá, Báo cáo, Nhân viên, Cài đặt | Mở trang quản trị tương ứng | `Views/Shared/_AdminLayout.cshtml` | Các action tương ứng trong `AdminController` |
| Mở menu quản trị trên điện thoại | Đóng/mở sidebar | `Views/Shared/_AdminLayout.cshtml` | `wwwroot/js/admin.js` |
| Về trang cửa hàng | Mở trang chủ cửa hàng | `Views/Shared/_AdminLayout.cshtml` | `HomeController.Index` |
| Đăng xuất admin | Gửi POST đăng xuất | `Views/Shared/_AdminLayout.cshtml` | `AdminController.Logout` |
| Làm mới | Tải lại dashboard | `Views/Admin/Dashboard.cshtml` | `wwwroot/js/admin.js`, reload trang |
| Thẻ công việc cần xử lý | Mở danh sách đơn, khách hàng (neo yêu cầu tư vấn), đánh giá hoặc kho | `Views/Admin/Dashboard.cshtml` | `AdminController.Orders`, `Customers#customer-requests`, `Reviews`, `Inventory` |
| Tháng trên biểu đồ | Chọn tháng để xem số doanh thu của tháng đó | `Views/Admin/Dashboard.cshtml` | `wwwroot/js/admin.js`; chỉ cập nhật giao diện |
| Thêm sản phẩm / Sửa / Quay lại / Hủy / Lưu sản phẩm | Mở form hoặc lưu xe | `Views/Admin/Products.cshtml`, `ProductForm.cshtml` | `AdminController.CreateProduct`, `EditProduct`, `SaveProduct` |
| Ngừng bán | Ngừng kinh doanh xe; giữ lại lịch sử đơn | `Views/Admin/Products.cshtml` | `AdminController.DeleteProduct` POST |
| Ẩn / Hiện | Đổi việc xe có xuất hiện ở cửa hàng hay không | `Views/Admin/Products.cshtml` | `AdminController.ToggleProductVisibility` POST |
| Tìm kiếm / lọc dòng xe | Lọc hàng trong bảng sản phẩm | `Views/Admin/Products.cshtml` | `wwwroot/js/admin.js`; phía trình duyệt |
| Xuất CSV sản phẩm | Tải danh sách xe dạng CSV | `Views/Admin/Products.cshtml` | `AdminController.ExportProducts` GET |
| Chi nhánh / Lập phiếu kho / Nhập-xuất | Mở quản lý chi nhánh hoặc form giao dịch kho | `Views/Admin/Inventory.cshtml` | `AdminController.Branches`, `InventoryReceipts` |
| Nhập tồn hiện tại cho sản phẩm | Mở form phiếu và chọn trước xe tương ứng | `Views/Admin/Inventory.cshtml` | `AdminController.InventoryReceipts` GET |
| Tạo chi nhánh / Ngừng / Kích hoạt | Tạo chi nhánh hoặc đổi trạng thái hoạt động | `Views/Admin/Branches.cshtml` | `AdminController.SaveBranch`, `ToggleBranchStatus` POST |
| Xem phiếu kho / Tồn showroom chính | Chuyển qua lịch sử phiếu hoặc trang tồn chính | `Views/Admin/Branches.cshtml`, `InventoryReceipts.cshtml` | `AdminController.InventoryReceipts`, `Inventory` GET |
| Lập phiếu | Tạo phiếu nhập/xuất cho chi nhánh và xe đã chọn | `Views/Admin/InventoryReceipts.cshtml` | `AdminController.SaveInventoryReceipt` POST; tra tồn qua `InventoryStock` GET |
| Chọn thẻ số dư chi nhánh | Chọn chi nhánh để xem số dư và lịch sử phiếu | `Views/Admin/InventoryReceipts.cshtml` | `AdminController.InventoryReceipts` GET |
| Thêm sản phẩm từ trạng thái kho trống | Mở form tạo xe | `Views/Admin/Inventory.cshtml`, `InventoryReceipts.cshtml` | `AdminController.CreateProduct` GET |
| Lọc trạng thái đơn | Chỉ hiện đơn thuộc trạng thái được chọn | `Views/Admin/Orders.cshtml` | `wwwroot/js/admin.js`; lọc ở trình duyệt |
| Đổi trạng thái đơn | Gửi trạng thái mới; hủy/xóa có xử lý hoàn tồn | `Views/Admin/Orders.cshtml` | `AdminController.UpdateOrderStatus` POST |
| Xóa đơn | Xóa đơn sau xác nhận; đơn chưa hủy được hoàn tồn | `Views/Admin/Orders.cshtml` | `AdminController.DeleteOrder` POST |
| Tạo đơn tại quầy | Tạo đơn từ xe còn hàng và thông tin khách | `Views/Admin/CounterOrder.cshtml` | `AdminController.CreateCounterOrder` POST |
| Danh sách đơn hàng / Mở phiếu nhập kho | Điều hướng tới danh sách đơn hoặc phiếu nhập | `Views/Admin/CounterOrder.cshtml` | `AdminController.Orders`, `InventoryReceipts` GET |
| Thêm khách hàng / Sửa / Lưu / Hủy | Tạo hoặc cập nhật hồ sơ khách | `Views/Admin/Customers.cshtml`, `CustomerForm.cshtml` | `AdminController.CreateCustomer`, `EditCustomer`, `SaveCustomer` |
| Xóa khách hàng | Xóa hồ sơ nếu không bị ràng buộc bởi đơn | `Views/Admin/Customers.cshtml` | `AdminController.DeleteCustomer` POST |
| Đánh dấu đã gọi / Mở lại | Đổi trạng thái đã liên hệ của yêu cầu tư vấn | `Views/Admin/Customers.cshtml` | `AdminController.MarkProductContactRequest` POST |
| Xóa yêu cầu | Xóa yêu cầu tư vấn xe | `Views/Admin/Customers.cshtml` | `AdminController.DeleteProductContactRequest` POST |
| Tạo chương trình / Sửa / Lưu / Hủy / Xóa | Quản lý chương trình khuyến mãi | `Views/Admin/Promotions.cshtml`, `PromotionForm.cshtml` | `AdminController.CreatePromotion`, `EditPromotion`, `SavePromotion`, `DeletePromotion` |
| Lưu phản hồi | Lưu nội dung phản hồi đánh giá | `Views/Admin/Reviews.cshtml` | `AdminController.SaveReviewReply` POST |
| Ẩn đánh giá / Hiện đánh giá | Đổi trạng thái hiển thị đánh giá ở cửa hàng | `Views/Admin/Reviews.cshtml` | `AdminController.ToggleReviewVisibility` POST |
| Xóa đánh giá | Xóa đánh giá sau xác nhận | `Views/Admin/Reviews.cshtml` | `AdminController.DeleteReview` POST |
| Áp dụng / Xóa lọc báo cáo | Tải lại báo cáo theo khoảng ngày hoặc bỏ lọc | `Views/Admin/Reports.cshtml` | `AdminController.Reports` GET |
| Xuất CSV báo cáo | Tải dữ liệu báo cáo theo khoảng ngày | `Views/Admin/Reports.cshtml` | `AdminController.ExportReport` GET |
| Thêm nhân viên / Sửa / Lưu / Hủy / Xóa | Quản lý hồ sơ nhân viên và chi nhánh | `Views/Admin/Staff.cshtml`, `StaffForm.cshtml` | `AdminController.CreateStaff`, `EditStaff`, `SaveStaff`, `DeleteStaff` |
| Lưu thay đổi cài đặt | Lưu thông tin cửa hàng và các cờ cài đặt | `Views/Admin/Settings.cshtml` | `AdminController.SaveSettings` POST |

Các nút tìm kiếm chung, tab lọc chung và `data-demo-action` trong admin được xử lý bởi `wwwroot/js/admin.js`; một số tab/nút demo chỉ hiện thông báo, không lưu dữ liệu. Nút submit form đi theo action ghi ở cột cuối, không được xem là đã lưu nếu form bị validation từ chối.
