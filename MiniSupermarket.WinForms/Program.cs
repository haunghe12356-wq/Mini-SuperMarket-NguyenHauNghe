namespace MiniSupermarket.WinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            // Form khởi chạy đầu tiên là FormLogin (đăng nhập xong mới vào FormMain)
            Application.Run(new FormLogin());
        }
    }
}
