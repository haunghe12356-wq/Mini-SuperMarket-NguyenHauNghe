using System.Drawing;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

public sealed class FormStockMovement : Form
{
    private readonly ComboBox product = new() { Width = 380, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox direction = new() { Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown quantity = new() { Minimum = 1, Maximum = 1000000, Value = 1, Width = 140 };
    private readonly Label stock = new() { AutoSize = true, Padding = new Padding(0, 8, 0, 8) };
    private readonly Button save = new() { Text = "Cập nhật tồn kho", AutoSize = true };
    private readonly Button refresh = new() { Text = "Tải lại", AutoSize = true };

    private sealed record ProductOption(int Id, string Name, int Stock)
    {
        public override string ToString() => Name;
    }

    public FormStockMovement()
    {
        direction.Items.AddRange(new object[] { "Nhập kho", "Xuất kho" });
        direction.SelectedIndex = 0;
        var layout = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown,
            WrapContents = false, AutoScroll = true, Padding = new Padding(24)
        };
        layout.Controls.Add(new Label
        {
            Text = "Điều chỉnh số lượng tồn", AutoSize = true,
            Font = new Font("Segoe UI", 16, FontStyle.Bold)
        });
        layout.Controls.Add(new Label { Text = "Sản phẩm", AutoSize = true });
        layout.Controls.Add(product);
        layout.Controls.Add(stock);
        layout.Controls.Add(new Label { Text = "Loại giao dịch", AutoSize = true });
        layout.Controls.Add(direction);
        layout.Controls.Add(new Label { Text = "Số lượng", AutoSize = true });
        layout.Controls.Add(quantity);
        layout.Controls.Add(save);
        layout.Controls.Add(refresh);
        Controls.Add(layout);
        product.SelectedIndexChanged += (_, _) => ShowStock();
        refresh.Click += async (_, _) => await LoadProducts();
        save.Click += async (_, _) => await SaveMovement();
        Shown += async (_, _) => await LoadProducts();
    }

    private async Task LoadProducts(int? selectedId = null)
    {
        save.Enabled = false;
        try
        {
            var products = await RetailCatalog.LoadAsync();
            var options = products.Select(p => new ProductOption(p.ProductId,
                $"{p.Barcode} - {p.ProductName}", p.StockQuantity)).ToList();
            product.DataSource = options;
            if (selectedId.HasValue)
            {
                int index = options.FindIndex(p => p.Id == selectedId.Value);
                if (index >= 0) product.SelectedIndex = index;
            }
            ShowStock();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Không tải được tồn kho"); }
        finally { save.Enabled = product.SelectedItem is ProductOption; }
    }

    private void ShowStock()
    {
        stock.Text = product.SelectedItem is ProductOption p ? $"Tồn hiện tại: {p.Stock:N0}" : "Chưa có sản phẩm";
    }

    private async Task SaveMovement()
    {
        if (!save.Enabled || product.SelectedItem is not ProductOption p) return;
        bool incoming = direction.SelectedIndex == 0;
        int count = (int)quantity.Value;
        if (!incoming && count > p.Stock)
        {
            MessageBox.Show("Số lượng xuất vượt tồn kho đã tải. Vui lòng tải lại.");
            return;
        }
        save.Enabled = false;
        try
        {
            using var client = FormCategoryManagement.GetAuthenticatedClient();
            var response = await client.PostAsJsonAsync("products/stock-adjustment", new
            {
                ProductId = p.Id, Type = incoming ? "in" : "out", Quantity = count
            });
            if (!response.IsSuccessStatusCode)
            {
                MessageBox.Show(await ApiErrorHelper.DescribeAsync(response, "Không cập nhật được tồn kho."));
                return;
            }
            MessageBox.Show("Đã cập nhật tồn kho.");
            quantity.Value = 1;
            await LoadProducts(p.Id);
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi nhập xuất kho"); }
        finally { save.Enabled = product.SelectedItem is ProductOption; }
    }
}
