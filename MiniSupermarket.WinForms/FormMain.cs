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

        // Đăng xuất: xóa phiên làm việc, đóng các form quản lý đang mở và quay về màn hình đăng nhập
        private void btnLogout_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            // Đóng các form quản lý đang mở để không còn thao tác bằng Token cũ
            var openedForms = Application.OpenForms.Cast<Form>()
                .Where(f => f is FormCategoryManagement || f is FormCustomerManagement)
                .ToList();
            foreach (var f in openedForms)
            {
                f.Close();
            }

            // Xóa Token và Role của phiên hiện tại
            SessionManager.Clear();

            // Retry = "đăng xuất" -> FormLogin sẽ hiện lại thay vì thoát ứng dụng
            this.DialogResult = DialogResult.Retry;
        }
    }
}
