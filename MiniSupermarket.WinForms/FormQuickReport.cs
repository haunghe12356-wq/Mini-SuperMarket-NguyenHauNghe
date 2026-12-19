using System.Drawing;
using System.Text.Json;

namespace MiniSupermarket.WinForms;

public sealed class FormQuickReport : Form
{
    private readonly DateTimePicker date = new() { Format = DateTimePickerFormat.Short };
    private readonly Button run = new() { Text = "Xem báo cáo", AutoSize = true };
    private readonly Label orders = MakeCard("Số hóa đơn: —");
    private readonly Label revenue = MakeCard("Doanh thu: —");
    private readonly Label best = MakeCard("Bán chạy nhất: —");

    public FormQuickReport()
    {
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 55, Padding = new Padding(10) };
        bar.Controls.AddRange(new Control[] { date, run });
        var cards = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(15), WrapContents = true };
        cards.Controls.AddRange(new Control[] { orders, revenue, best });
        Controls.Add(cards);
        Controls.Add(bar);
        run.Click += async (_, _) => await LoadReport();
        Shown += async (_, _) => await LoadReport();
    }

    private static Label MakeCard(string text) => new()
    {
        Text = text, Width = 245, Height = 95, Padding = new Padding(10),
        Font = new Font("Segoe UI", 12, FontStyle.Bold), BackColor = Color.White,
        TextAlign = ContentAlignment.MiddleLeft
    };

    private async Task LoadReport()
    {
        run.Enabled = false;
        try
        {
            var json = await ApiClientService.GetDataWithTokenAsync($"products/daily-sales?date={date.Value:yyyy-MM-dd}");
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            orders.Text = $"Số hóa đơn: {root.GetProperty("totalOrders").GetInt32()}";
            revenue.Text = $"Doanh thu: {root.GetProperty("totalRevenue").GetDecimal():N0} đ";
            best.Text = $"Bán chạy nhất: {root.GetProperty("bestSeller").GetString() ?? "—"}";
        }
        catch (Exception ex)
        {
            orders.Text = "Số hóa đơn: —";
            revenue.Text = "Doanh thu: —";
            best.Text = "Bán chạy nhất: —";
            MessageBox.Show(ex.Message, "Không tải được báo cáo");
        }
        finally { run.Enabled = true; }
    }
}
