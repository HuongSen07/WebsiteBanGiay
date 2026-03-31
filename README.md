# Website Bán Giày

## Giới thiệu
Đây là dự án website bán giày trực tuyến được phát triển bằng **ASP.NET Core MVC**, **Entity Framework Core** và **SQL Server**, đồng thời tích hợp các tính năng AI như **gợi ý sản phẩm** và **tìm kiếm sản phẩm bằng hình ảnh**.

Hệ thống hỗ trợ hai nhóm người dùng:
- **Khách hàng**: mua sắm, tìm kiếm, đặt hàng, thanh toán
- **Quản trị viên**: quản lý sản phẩm, kho, đơn hàng, người dùng và thống kê

## Chức năng chính

### Khách hàng
- Đăng ký, đăng nhập, đăng xuất
- Đăng nhập bằng Google
- Xác minh email, quên mật khẩu
- Xem danh sách và chi tiết sản phẩm
- Tìm kiếm và lọc sản phẩm
- Thêm, sửa, xóa sản phẩm trong giỏ hàng
- Đặt hàng và thanh toán qua MoMo
- Xem lịch sử đơn hàng
- Đánh giá sản phẩm
- Lưu sản phẩm yêu thích
- Nhận gợi ý sản phẩm
- Tìm kiếm sản phẩm bằng hình ảnh

### Quản trị viên
- Quản lý sản phẩm
- Quản lý danh mục, thương hiệu, nhóm sản phẩm
- Quản lý kho theo size và biến thể
- Quản lý giảm giá / khuyến mãi
- Quản lý đơn hàng
- Quản lý người dùng và phân quyền
- Xem thống kê doanh thu, đơn hàng, sản phẩm bán chạy

## Công nghệ sử dụng
- **Backend:** ASP.NET Core MVC, Entity Framework Core, ASP.NET Identity
- **Database:** SQL Server
- **AI Service:** Python, FastAPI, TensorFlow / Keras, OpenCV, NumPy, Pandas, Pillow
- **Tích hợp:** Google Authentication, Cloudinary, MoMo Payment
- **Công cụ:** Visual Studio 2022, Visual Studio Code, SSMS, GitHub

## Kiến trúc hệ thống
Dự án gồm 2 thành phần chính:

- **ASP.NET Core MVC Web Application:** xử lý giao diện, nghiệp vụ và dữ liệu
- **Python FastAPI Service:** xử lý AI cho tìm kiếm sản phẩm bằng hình ảnh

Hai thành phần giao tiếp với nhau qua API nội bộ.

## Vai trò của tôi trong dự án
**Vị trí đảm nhiệm:** Phụ trách xây dựng tài liệu **phân tích thiết kế hệ thống** và tham gia phát triển các module nghiệp vụ chính.

### Công việc thực hiện
- Phân tích yêu cầu hệ thống
- Xây dựng tài liệu thiết kế hệ thống
- Thực hiện các sơ đồ:
  - Use Case Diagram
  - Activity Diagram
  - Sequence Diagram
  - ERD
- Tham gia phát triển các module:
  - Quản lý sản phẩm
  - Giỏ hàng
  - Đơn hàng
- Hỗ trợ xử lý logic nghiệp vụ
- Hỗ trợ thao tác với cơ sở dữ liệu SQL Server
- Phối hợp tích hợp các tính năng AI:
  - Gợi ý sản phẩm
  - Tìm kiếm sản phẩm bằng hình ảnh

## Quy mô nhóm
- **3 thành viên**
  - 1 thành viên phụ trách AI
  - Tôi phụ trách phân tích thiết kế hệ thống và tham gia phát triển các module chính
  - 1 thành viên phụ trách các chức năng còn lại của dự án

## Yêu cầu hệ thống
- Windows 10/11
- Visual Studio 2022
- .NET 8.0 SDK
- Python 3.10+
- SQL Server Express 2019+

## Hướng dẫn cài đặt
- Trong file HUONG_DAN_CAI_DAT.TXT
