using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    // Lớp tĩnh lưu trữ phiên làm việc (Token & Vai trò) dùng chung cho toàn bộ các Form
    public static class SessionManager
    {
        // Lưu trữ JWT Token nhận từ Server sau khi đăng nhập thành công
        public static string JwtToken { get; set; } = string.Empty;

        // Lưu trữ vai trò người dùng (Admin / Cashier) để phân quyền giao diện
        public static string CurrentRole { get; set; } = string.Empty;

        // Đăng xuất: xóa Token và Role khỏi phiên làm việc
        public static void Clear()
        {
            JwtToken = string.Empty;
            CurrentRole = string.Empty;
        }
    }

    // Lớp dịch vụ hỗ trợ gọi API đăng nhập và gọi dữ liệu có gắn kèm Bearer Token
    public static class ApiClientService
    {
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7123/api/") // Nhớ chỉnh số Port khớp với API của bạn
        };

        // Hàm gọi API đăng nhập lấy Token
        public static async Task<bool> LoginAsync(string username, string password)
        {
            var loginObj = new { Username = username, Password = password };
            var response = await _client.PostAsJsonAsync("auth/login", loginObj);

            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(jsonString);
                SessionManager.JwtToken = doc.RootElement.GetProperty("token").GetString() ?? string.Empty;
                SessionManager.CurrentRole = doc.RootElement.GetProperty("role").GetString() ?? string.Empty;
                return true;
            }
            return false;
        }

        // Hàm gọi API lấy dữ liệu có gắn kèm Bearer Token bảo mật
        public static async Task<string> GetDataWithTokenAsync(string endpoint)
        {
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            var response = await _client.GetAsync(endpoint);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }
            else if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                throw new Exception("Phiên làm việc hết hạn hoặc chưa đăng nhập!");
            }

            throw new Exception("Lỗi khi gọi dữ liệu từ Server.");
        }
    }

    // Lớp phụ trợ: đọc thông báo lỗi (401, 403, 400 validation, 409...) từ phản hồi của API để hiển thị cho người dùng
    public static class ApiErrorHelper
    {
        public static async Task<string> DescribeAsync(HttpResponseMessage response, string defaultMessage)
        {
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return "Phiên làm việc hết hạn hoặc chưa đăng nhập! (401)";
            }
            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                return "Bạn không có quyền thực hiện thao tác này! (403)";
            }

            try
            {
                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                if (root.ValueKind == JsonValueKind.Object)
                {
                    // Lỗi Data Annotations (400 BadRequest): { "errors": { "PhoneNumber": [ "..." ] } }
                    if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
                    {
                        var messages = new List<string>();
                        foreach (var prop in errors.EnumerateObject())
                        {
                            if (prop.Value.ValueKind != JsonValueKind.Array) continue;
                            foreach (var m in prop.Value.EnumerateArray())
                            {
                                var text = m.GetString();
                                if (!string.IsNullOrWhiteSpace(text)) messages.Add("- " + text);
                            }
                        }
                        if (messages.Count > 0) return string.Join(Environment.NewLine, messages);
                    }

                    // Lỗi nghiệp vụ dạng { "message": "..." } (400, 404, 409...)
                    if (root.TryGetProperty("message", out var msg) && msg.ValueKind == JsonValueKind.String)
                    {
                        return msg.GetString() ?? defaultMessage;
                    }
                }
            }
            catch
            {
                // Nội dung phản hồi không phải JSON -> dùng thông báo mặc định
            }

            return defaultMessage;
        }
    }
}
