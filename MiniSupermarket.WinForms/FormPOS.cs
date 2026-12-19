using System.ComponentModel;
using System.Drawing;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms;

public sealed class CartLine
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public decimal Total => Price * Quantity;
}

public sealed class FormPOS : Form
{
    private readonly TextBox barcode = new() { Width = 250, PlaceholderText = "Quét hoặc nhập mã vạch, nhấn Enter" };
    private readonly NumericUpDown quantity = new() { Minimum = 1, Maximum = 10000, Value = 1, Width = 70 };
    private readonly DataGridView grid = RetailCatalog.CreateGrid();
    private readonly Label total = new() { AutoSize = true, Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.DarkGreen };
    private readonly TextBox cash = new() { Width = 160, PlaceholderText = "Tiền khách đưa" };
    private readonly TextBox phone = new() { Width = 160, PlaceholderText = "SĐT khách hàng" };
    private readonly Button checkout = new() { Text = "Thanh toán (F9)", AutoSize = true };
    private readonly Label change = new() { AutoSize = true };
    private readonly BindingList<CartLine> cart = new();
    private List<RetailProduct> products = new();

    public FormPOS()
    {
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 55, Padding = new Padding(10) };
        var add = new Button { Text = "Thêm vào giỏ", AutoSize = true };
        bar.Controls.AddRange(new Control[] { barcode, quantity, add });
        var footer = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom, Height = 110, Padding = new Padding(12), WrapContents = true
        };
        var clear = new Button { Text = "Hủy giỏ hàng", AutoSize = true };
        var remove = new Button { Text = "Bỏ dòng đã chọn", AutoSize = true };
        footer.Controls.AddRange(new Control[] { total, phone, cash, change, checkout, remove, clear });
        RetailCatalog.AddColumn(grid, nameof(CartLine.ProductId), "Mã SP");
        RetailCatalog.AddColumn(grid, nameof(CartLine.ProductName), "Tên sản phẩm");
        RetailCatalog.AddColumn(grid, nameof(CartLine.Price), "Đơn giá", "N0");
        RetailCatalog.AddColumn(grid, nameof(CartLine.Quantity), "SL");
        RetailCatalog.AddColumn(grid, nameof(CartLine.Total), "Thành tiền", "N0");
        grid.DataSource = cart;
        Controls.Add(grid);
        Controls.Add(footer);
        Controls.Add(bar);
        add.Click += (_, _) => AddLine();
        barcode.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; AddLine(); }
        };
        cash.TextChanged += (_, _) => UpdateTotals();
        checkout.Click += async (_, _) => await CheckoutAsync();
        KeyPreview = true;
        KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.F9) { e.SuppressKeyPress = true; await CheckoutAsync(); }
        };
        clear.Click += (_, _) => { cart.Clear(); cash.Clear(); UpdateTotals(); };
        remove.Click += (_, _) =>
        {
            if (grid.CurrentRow?.DataBoundItem is CartLine line) cart.Remove(line);
            UpdateTotals();
        };
        Shown += async (_, _) =>
        {
            try { products = await RetailCatalog.LoadAsync(); barcode.Focus(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Không tải được danh mục"); }
        };
        UpdateTotals();
    }

    private async Task CheckoutAsync()
    {
        if (!checkout.Enabled) return;
        if (cart.Count == 0 || string.IsNullOrWhiteSpace(phone.Text))
        {
            MessageBox.Show("Vui lòng lập giỏ hàng và nhập số điện thoại khách hàng đã đăng ký.");
            return;
        }
        if (!decimal.TryParse(cash.Text, out var received) || received < cart.Sum(c => c.Total))
        {
            MessageBox.Show("Tiền khách đưa chưa đủ.");
            return;
        }
        checkout.Enabled = false;
        try
        {
            using var client = FormCategoryManagement.GetAuthenticatedClient();
            var response = await client.PostAsJsonAsync("products/checkout", new
            {
                PhoneNumber = phone.Text.Trim(), CashReceived = received,
                Items = cart.Select(c => new { c.ProductId, c.Quantity }).ToList()
            });
            if (!response.IsSuccessStatusCode)
            {
                MessageBox.Show(await ApiErrorHelper.DescribeAsync(response, "Thanh toán thất bại."));
                return;
            }
            using var result = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            string code = result.RootElement.GetProperty("orderCode").GetString() ?? "";
            MessageBox.Show($"Đã lưu hóa đơn {code}. Tồn kho đã cập nhật.");
            cart.Clear();
            cash.Clear();
            phone.Clear();
            UpdateTotals();
            products = await RetailCatalog.LoadAsync();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi xử lý thanh toán"); }
        finally { checkout.Enabled = true; }
    }

    private void AddLine()
    {
        var product = products.FirstOrDefault(p => p.Barcode == barcode.Text.Trim());
        if (product == null) { MessageBox.Show("Không tìm thấy mã vạch."); return; }
        var line = cart.FirstOrDefault(c => c.ProductId == product.ProductId);
        int count = (int)quantity.Value;
        if ((line?.Quantity ?? 0) + count > product.StockQuantity)
        {
            MessageBox.Show("Số lượng vượt tồn kho hiện có.");
            return;
        }
        if (line == null)
            cart.Add(new CartLine { ProductId = product.ProductId, ProductName = product.ProductName, Price = product.Price, Quantity = count });
        else
        {
            line.Quantity += count;
            cart.ResetItem(cart.IndexOf(line));
        }
        barcode.Clear();
        quantity.Value = 1;
        barcode.Focus();
        UpdateTotals();
    }

    private void UpdateTotals()
    {
        decimal amount = cart.Sum(c => c.Total);
        total.Text = $"Tổng: {amount:N0} đ";
        change.Text = decimal.TryParse(cash.Text, out var received) && received >= amount
            ? $"Tiền thừa: {received - amount:N0} đ" : "Tiền thừa: —";
    }
}
