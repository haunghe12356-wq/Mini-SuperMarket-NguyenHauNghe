using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/products
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class ProductsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public ProductsController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. READ: Lấy toàn bộ sản phẩm (GET /api/products)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.Products.AsNoTracking().OrderBy(p => p.ProductId).ToListAsync();
            return Ok(list);
        }

        // 2. Bài tập 1: Sản phẩm kèm tên nhóm hàng - Eager Loading (GET /api/products/with-category)
        [HttpGet("with-category")]
        public async Task<IActionResult> GetWithCategory([FromQuery] int? categoryId)
        {
            var query = _context.Products.AsNoTracking().Include(p => p.Category).AsQueryable();
            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            var result = await query
                .OrderBy(p => p.CategoryId).ThenBy(p => p.ProductId)
                .Select(p => new
                {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.Price,
                    p.StockQuantity,
                    p.CategoryId,
                    CategoryName = p.Category!.CategoryName,
                    p.IsLowStock
                })
                .ToListAsync();

            return Ok(result);
        }

        // 3. Bài tập 2: Sản phẩm sắp hết hàng, mặc định tồn <= 20 (GET /api/products/low-stock?threshold=20)
        [HttpGet("low-stock")]
        public async Task<IActionResult> GetLowStock([FromQuery] int threshold = 20)
        {
            var result = await _context.Products.AsNoTracking()
                .Where(p => p.StockQuantity <= threshold)
                .OrderBy(p => p.StockQuantity)
                .ToListAsync();
            return Ok(result);
        }

        // 4. Tra cứu theo mã vạch tại quầy POS (GET /api/products/barcode/{barcode})
        [HttpGet("barcode/{barcode}")]
        public async Task<IActionResult> GetByBarcode(string barcode)
        {
            var product = await _context.Products.AsNoTracking()
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Barcode == barcode);
            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm có mã vạch này!" });
            }
            return Ok(product);
        }

        // 5. READ: Chi tiết một sản phẩm (GET /api/products/{id})
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _context.Products.Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.ProductId == id);
            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm!" });
            }
            return Ok(product);
        }

        // 6. SEARCH: Tìm theo tên hoặc mã vạch (GET /api/products/search?keyword=...)
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "Vui lòng nhập tên hoặc mã vạch cần tìm!" });
            }

            var result = await _context.Products.AsNoTracking()
                .Where(p => p.ProductName.Contains(keyword) || p.Barcode.Contains(keyword))
                .ToListAsync();
            return Ok(result);
        }

        // 7. CREATE: Thêm sản phẩm (POST /api/products) - chỉ Admin
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] Product newProduct)
        {
            if (!await _context.Categories.AnyAsync(c => c.CategoryId == newProduct.CategoryId))
            {
                return BadRequest(new { message = "Nhóm hàng không tồn tại!" });
            }
            if (await _context.Products.AnyAsync(p => p.Barcode == newProduct.Barcode))
            {
                return Conflict(new { message = "Mã vạch này đã tồn tại!" });
            }

            newProduct.ProductId = 0; // ID do SQL Server tự tăng
            newProduct.Category = null;
            _context.Products.Add(newProduct);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = newProduct.ProductId }, newProduct);
        }

        // 8. UPDATE: Cập nhật sản phẩm (PUT /api/products/{id}) - chỉ Admin
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] Product updateProduct)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm cần sửa!" });
            }
            if (!await _context.Categories.AnyAsync(c => c.CategoryId == updateProduct.CategoryId))
            {
                return BadRequest(new { message = "Nhóm hàng không tồn tại!" });
            }
            if (await _context.Products.AnyAsync(p => p.Barcode == updateProduct.Barcode && p.ProductId != id))
            {
                return Conflict(new { message = "Mã vạch này đã tồn tại!" });
            }

            product.Barcode = updateProduct.Barcode;
            product.ProductName = updateProduct.ProductName;
            product.Price = updateProduct.Price;
            product.StockQuantity = updateProduct.StockQuantity;
            product.CategoryId = updateProduct.CategoryId;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 9. DELETE: Xóa sản phẩm (DELETE /api/products/{id}) - chỉ Admin
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm cần xóa!" });
            }

            _context.Products.Remove(product);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(new { message = "Không thể xóa sản phẩm vì đã phát sinh trong hóa đơn!" });
            }

            return NoContent();
        }
    }
}
