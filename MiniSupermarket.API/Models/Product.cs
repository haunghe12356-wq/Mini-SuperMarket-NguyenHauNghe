using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models
{
    // Lớp biểu diễn thực thể Sản phẩm (ánh xạ bảng Products trong SQL Server)
    [Table("Products")]
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductId { get; set; }

        // Mã vạch quét tại quầy POS: duy nhất, tối đa 50 ký tự
        [Required(ErrorMessage = "Mã vạch sản phẩm không được trống")]
        [StringLength(50, ErrorMessage = "Mã vạch không vượt quá 50 ký tự!")]
        public string Barcode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
        [StringLength(150, ErrorMessage = "Tên sản phẩm không vượt quá 150 ký tự!")]
        public string ProductName { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá bán phải lớn hơn hoặc bằng 0!")]
        public decimal Price { get; set; } // Giá bán

        [Range(0, int.MaxValue, ErrorMessage = "Số lượng tồn kho không được âm!")]
        public int StockQuantity { get; set; } // Số lượng tồn kho

        // Khóa ngoại liên kết tới bảng Categories
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Category? Category { get; set; }

        // Các dòng hóa đơn có chứa sản phẩm này
        [JsonIgnore]
        public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

        // Bài tập 2: cảnh báo hàng sắp hết (tính toán, không lưu vào CSDL)
        [NotMapped]
        public bool IsLowStock => StockQuantity <= 20;
    }
}
