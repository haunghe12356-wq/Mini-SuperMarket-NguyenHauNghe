using System.Drawing;
using System.Text.Json;

namespace MiniSupermarket.WinForms;

public sealed class RetailProduct
{
    public int ProductId { get; set; }
    public string Barcode { get; set; } = "";
    public string ProductName { get; set; } = "";
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string? CategoryName { get; set; }
}

internal static class RetailCatalog
{
    public static async Task<List<RetailProduct>> LoadAsync()
    {
        var json = await ApiClientService.GetDataWithTokenAsync("products/with-category");
        return JsonSerializer.Deserialize<List<RetailProduct>>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
    }

    public static DataGridView CreateGrid() => new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
        AllowUserToDeleteRows = false, AutoGenerateColumns = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        RowHeadersVisible = false, BackgroundColor = Color.White
    };

    public static void AddColumn(DataGridView grid, string property, string header, string? format = null)
    {
        var column = new DataGridViewTextBoxColumn { DataPropertyName = property, HeaderText = header };
        if (format != null) column.DefaultCellStyle.Format = format;
        grid.Columns.Add(column);
    }
}

public sealed class FormProductManagement : Form
{
    private readonly DataGridView grid = RetailCatalog.CreateGrid();
    private readonly TextBox search = new() { Width = 240, PlaceholderText = "Tên hoặc mã vạch" };
    private readonly CheckBox low = new() { Text = "Chỉ hàng tồn ≤ 20", AutoSize = true };
    private readonly Label summary = new() { AutoSize = true, Padding = new Padding(8) };
    private List<RetailProduct> products = new();

    public FormProductManagement()
    {
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(10) };
        var refresh = new Button { Text = "Tải lại", AutoSize = true };
        bar.Controls.Add(search);
        bar.Controls.Add(low);
        bar.Controls.Add(refresh);
        bar.Controls.Add(summary);
        RetailCatalog.AddColumn(grid, nameof(RetailProduct.Barcode), "Mã vạch");
        RetailCatalog.AddColumn(grid, nameof(RetailProduct.ProductName), "Sản phẩm");
        RetailCatalog.AddColumn(grid, nameof(RetailProduct.CategoryName), "Nhóm hàng");
        RetailCatalog.AddColumn(grid, nameof(RetailProduct.Price), "Giá bán", "N0");
        RetailCatalog.AddColumn(grid, nameof(RetailProduct.StockQuantity), "Tồn kho");
        grid.CellFormatting += (_, e) =>
        {
            if (e.CellStyle != null && e.RowIndex >= 0 && grid.Rows[e.RowIndex].DataBoundItem is RetailProduct p && p.StockQuantity <= 20)
                e.CellStyle.BackColor = Color.MistyRose;
        };
        Controls.Add(grid);
        Controls.Add(bar);
        search.TextChanged += (_, _) => Filter();
        low.CheckedChanged += (_, _) => Filter();
        refresh.Click += async (_, _) => await LoadProducts();
        Shown += async (_, _) => await LoadProducts();
    }

    private async Task LoadProducts()
    {
        try { products = await RetailCatalog.LoadAsync(); Filter(); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Không tải được sản phẩm"); }
    }

    private void Filter()
    {
        var filtered = products.Where(p =>
            (p.ProductName.Contains(search.Text.Trim(), StringComparison.OrdinalIgnoreCase) ||
             p.Barcode.Contains(search.Text.Trim(), StringComparison.OrdinalIgnoreCase)) &&
            (!low.Checked || p.StockQuantity <= 20)).ToList();
        grid.DataSource = filtered;
        summary.Text = $"{filtered.Count} sản phẩm";
    }
}
