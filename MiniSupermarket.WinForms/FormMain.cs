using System.Drawing;

namespace MiniSupermarket.WinForms;

public partial class FormMain : Form
{
    private readonly Panel content = new() { Dock = DockStyle.Fill, BackColor = Color.FromArgb(244, 245, 247) };
    private readonly Panel sidebar = new() { Dock = DockStyle.Left, Width = 230, BackColor = Color.FromArgb(24, 30, 48) };
    private readonly Label title = new() { AutoSize = true, Font = new Font("Segoe UI", 14, FontStyle.Bold), Location = new Point(20, 17) };
    private readonly List<Button> navigation = new();
    private Form? activeForm;

    public FormMain()
    {
        Text = "Daiso Mini - Quản lý bán lẻ";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(1280, 720);
        MinimumSize = new Size(900, 560);

        var workspace = new Panel { Dock = DockStyle.Fill };
        var header = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.White };
        var user = new Label
        {
            AutoSize = true, Text = $"Vai trò: {SessionManager.CurrentRole}",
            Font = new Font("Segoe UI", 10), Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        header.Controls.Add(title);
        header.Controls.Add(user);
        header.Resize += (_, _) => user.Location = new Point(Math.Max(0, header.ClientSize.Width - user.Width - 20), 20);
        workspace.Controls.Add(content);
        workspace.Controls.Add(header);

        var logo = new Label
        {
            Text = "DAISO MINI", ForeColor = Color.White, Font = new Font("Segoe UI", 17, FontStyle.Bold),
            Dock = DockStyle.Top, Height = 75, TextAlign = ContentAlignment.MiddleCenter
        };
        var menu = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false,
            Padding = new Padding(0, 8, 0, 0)
        };
        var footer = new Panel { Dock = DockStyle.Bottom, Height = 60 };
        var logout = MakeButton("Đăng xuất");
        logout.Dock = DockStyle.Fill;
        logout.Click += (_, _) => Logout();
        footer.Controls.Add(logout);
        sidebar.Controls.Add(menu);
        sidebar.Controls.Add(footer);
        sidebar.Controls.Add(logo);
        AddNavigation(menu, "Bán hàng (POS)", "QUẦY BÁN HÀNG", () => new FormPOS());
        AddNavigation(menu, "Sản phẩm và tồn kho", "SẢN PHẨM VÀ TỒN KHO", () => new FormProductManagement());
        AddNavigation(menu, "Nhóm hàng", "QUẢN LÝ NHÓM HÀNG", () => new FormCategoryManagement());
        AddNavigation(menu, "Khách hàng", "QUẢN LÝ KHÁCH HÀNG", () => new FormCustomerManagement());
        AddNavigation(menu, "Báo cáo doanh thu", "BÁO CÁO DOANH THU", () => new FormQuickReport());
        AddNavigation(menu, "Nhập xuất kho", "NHẬP XUẤT KHO", () => new FormStockMovement());

        Controls.Add(workspace);
        Controls.Add(sidebar);
        Shown += (_, _) => navigation[0].PerformClick();
    }

    private static Button MakeButton(string text) => new()
    {
        Text = text, Width = 230, Height = 45, Margin = Padding.Empty,
        FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(24, 30, 48),
        ForeColor = Color.White, TextAlign = ContentAlignment.MiddleLeft,
        Padding = new Padding(16, 0, 0, 0), Font = new Font("Segoe UI", 10)
    };

    private void AddNavigation(FlowLayoutPanel menu, string text, string heading, Func<Form> create)
    {
        var button = MakeButton(text);
        button.Click += (_, _) =>
        {
            if (button == navigation.FirstOrDefault(b => b.BackColor == Color.FromArgb(41, 100, 180))) return;
            var child = create();
            if (activeForm != null)
            {
                content.Controls.Remove(activeForm);
                activeForm.Dispose();
            }
            activeForm = child;
            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;
            content.Controls.Add(child);
            title.Text = heading;
            foreach (var item in navigation) item.BackColor = Color.FromArgb(24, 30, 48);
            button.BackColor = Color.FromArgb(41, 100, 180);
            child.Show();
        };
        navigation.Add(button);
        menu.Controls.Add(button);
    }

    private void Logout()
    {
        if (MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) != DialogResult.Yes) return;
        SessionManager.Clear();
        DialogResult = DialogResult.Retry;
    }
}
