namespace MiniSupermarket.WinForms
{
    // Form chính: mở các phân hệ quản lý của hệ thống
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            // Hiển thị vai trò đang đăng nhập trên tiêu đề
            this.Text += $" - Quyền: {SessionManager.CurrentRole}";
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            new FormCategoryManagement().Show();
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            new FormCustomerManagement().Show();
        }
    }
}
