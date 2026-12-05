using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Models
{
    // Lớp biểu diễn thực thể Khách hàng thân thiết có gắn ràng buộc Data Annotations
    public class Customer
    {
        // Mã định danh khách hàng (Khóa chính)
        public int CustomerId { get; set; }

        // Họ và tên khách hàng (Bắt buộc, 2 - 100 ký tự)
        [Required(ErrorMessage = "Họ và tên khách hàng không được để trống!")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên khách hàng phải từ 2 đến 100 ký tự!")]
        public string CustomerName { get; set; } = string.Empty;

        // Số điện thoại liên hệ / tra cứu tích điểm (Bắt buộc, 10 chữ số, bắt đầu bằng số 0)
        [Required(ErrorMessage = "Số điện thoại không được để trống!")]
        [RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0!")]
        public string PhoneNumber { get; set; } = string.Empty;

        // Địa chỉ khách hàng (Có thể để trống, tối đa 250 ký tự)
        [StringLength(250, ErrorMessage = "Địa chỉ không được vượt quá 250 ký tự!")]
        public string? Address { get; set; }

        // Điểm tích lũy thành viên (Mặc định là 0, không âm)
        [Range(0, 1000000, ErrorMessage = "Điểm tích lũy phải là số nguyên không âm!")]
        public int RewardPoints { get; set; } = 0;

        // Hạng thẻ thành viên (Chuẩn, Bạc, Vàng, Bạch Kim)
        public string MembershipRank { get; set; } = "Chuẩn";
    }
}
