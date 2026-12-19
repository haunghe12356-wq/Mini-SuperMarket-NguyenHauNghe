using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models
{
    // Lớp biểu diễn thực thể Khách hàng thân thiết (ánh xạ bảng Customers trong SQL Server) có gắn ràng buộc Data Annotations
    [Table("Customers")]
    public class Customer
    {
        // Mã định danh khách hàng (Khóa chính, tự động tăng Identity 1,1)
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CustomerId { get; set; }

        // Họ và tên khách hàng (Bắt buộc, 2 - 100 ký tự) -> NVARCHAR(100)
        [Required(ErrorMessage = "Họ và tên khách hàng không được để trống!")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên khách hàng phải từ 2 đến 100 ký tự!")]
        public string CustomerName { get; set; } = string.Empty;

        // Số điện thoại liên hệ / tra cứu tích điểm (Bắt buộc, 10 chữ số, bắt đầu bằng số 0) -> VARCHAR(15)
        [Required(ErrorMessage = "Số điện thoại không được để trống!")]
        [RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0!")]
        [Column(TypeName = "varchar(15)")]
        public string PhoneNumber { get; set; } = string.Empty;

        // Địa chỉ khách hàng (Có thể để trống, tối đa 200 ký tự) -> NVARCHAR(200)
        [StringLength(200, ErrorMessage = "Địa chỉ không được vượt quá 200 ký tự!")]
        public string? Address { get; set; }

        // Điểm tích lũy thành viên (Mặc định là 0, không âm)
        [Range(0, 1000000, ErrorMessage = "Điểm tích lũy phải là số nguyên không âm!")]
        public int RewardPoints { get; set; } = 0;

        // Hạng thẻ thành viên (Chuẩn, Bạc, Vàng, Bạch Kim) -> NVARCHAR(50), mặc định 'Chuẩn'
        [StringLength(50, ErrorMessage = "Hạng thẻ không được vượt quá 50 ký tự!")]
        public string MembershipRank { get; set; } = "Chuẩn";

        // Quan hệ 1 - N: một khách hàng có nhiều hóa đơn
        [JsonIgnore]
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
