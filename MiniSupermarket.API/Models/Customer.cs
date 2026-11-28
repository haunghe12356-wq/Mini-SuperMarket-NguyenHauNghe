namespace MiniSupermarket.API.Models
{
    // Lớp biểu diễn thực thể Khách hàng thân thiết trong siêu thị mini
    public class Customer
    {
        // Mã định danh khách hàng (Khóa chính)
        public int CustomerId { get; set; }

        // Họ và tên khách hàng (Bắt buộc)
        public string CustomerName { get; set; } = string.Empty;

        // Số điện thoại liên hệ / tra cứu tích điểm (Bắt buộc)
        public string PhoneNumber { get; set; } = string.Empty;

        // Địa chỉ khách hàng (Có thể để trống)
        public string? Address { get; set; }

        // Điểm tích lũy thành viên (Mặc định là 0)
        public int RewardPoints { get; set; } = 0;

        // Hạng thẻ thành viên (Chuẩn, Bạc, Vàng, Bạch Kim)
        public string MembershipRank { get; set; } = "Chuẩn";
    }
}
