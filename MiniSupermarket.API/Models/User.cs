using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSupermarket.API.Models
{
    // Thực thể tài khoản nhân viên và phân quyền (ánh xạ bảng Users trong SQL Server)
    [Table("Users")]
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }

        // Tên đăng nhập: bắt buộc, tối đa 50 ký tự, không trùng (Unique Index trong DbContext)
        [Required(ErrorMessage = "Tên tài khoản không được để trống!")]
        [StringLength(50, ErrorMessage = "Tên tài khoản không vượt quá 50 ký tự!")]
        public string Username { get; set; } = string.Empty;

        // Chuỗi mật khẩu (băm) của tài khoản
        [Required(ErrorMessage = "Mật khẩu không được để trống!")]
        public string PasswordHash { get; set; } = string.Empty;

        [Required(ErrorMessage = "Họ tên không được để trống!")]
        [StringLength(100, ErrorMessage = "Họ tên không vượt quá 100 ký tự!")]
        public string FullName { get; set; } = string.Empty;

        // Vai trò: Admin, Cashier (Thu ngân), Warehouse (Thủ kho)
        [Required(ErrorMessage = "Vai trò không được để trống!")]
        [StringLength(50)]
        public string Role { get; set; } = string.Empty;

        // true = đang hoạt động, false = bị khóa
        public bool IsActive { get; set; } = true;
    }
}
