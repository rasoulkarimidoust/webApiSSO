using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using webApiSSO.Data;
using webApiSSO.Models;

namespace webApiSSO.Services
{
    public class AuthService
    {
        private readonly AppDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthService(AppDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        // هش کردن رمز عبور با SHA256
        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }

        // بررسی اعتبار کاربر
        public async Task<User> AuthenticateAsync(string mobileNumber, string password)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.MobileNumber == mobileNumber);

            if (user == null || user.PasswordHash != HashPassword(password))
                return null;

            // بروزرسانی آخرین زمان ورود
            user.LastLoginAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return user;
        }

        // ثبت نام کاربر جدید
        public async Task<(bool Success, string Message, User User)> RegisterAsync(string fullName, string mobileNumber, string password)
        {
            // بررسی وجود شماره موبایل
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.MobileNumber == mobileNumber);

            if (existingUser != null)
                return (false, "این شماره موبایل قبلاً ثبت نام کرده است", null);

            var user = new User
            {
                FullName = fullName,
                MobileNumber = mobileNumber,
                PasswordHash = HashPassword(password),
                CreatedAt = DateTime.UtcNow
            };

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            return (true, "ثبت نام با موفقیت انجام شد", user);
        }

        // ایجاد کوکی احراز هویت
        public void CreateAuthCookie(User user, bool rememberMe)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = rememberMe ? DateTime.UtcNow.AddDays(30) : DateTime.UtcNow.AddHours(24)
            };

            // ذخیره اطلاعات کاربر در کوکی (رمزگذاری شده)
            var userData = $"{user.Id}|{user.FullName}|{user.MobileNumber}";
            var encryptedData = Convert.ToBase64String(Encoding.UTF8.GetBytes(userData));

            _httpContextAccessor.HttpContext.Response.Cookies.Append("SSOToken", encryptedData, cookieOptions);
        }

        // دریافت اطلاعات کاربر از کوکی
        public UserInfo GetUserFromCookie()
        {
            var cookie = _httpContextAccessor.HttpContext.Request.Cookies["SSOToken"];
            if (string.IsNullOrEmpty(cookie))
                return null;

            try
            {
                var decryptedData = Encoding.UTF8.GetString(Convert.FromBase64String(cookie));
                var parts = decryptedData.Split('|');

                if (parts.Length == 3)
                {
                    return new UserInfo
                    {
                        Id = int.Parse(parts[0]),
                        FullName = parts[1],
                        MobileNumber = parts[2]
                    };
                }
            }
            catch
            {
                return null;
            }

            return null;
        }

        // حذف کوکی (خروج از سیستم)
        public void RemoveAuthCookie()
        {
            _httpContextAccessor.HttpContext.Response.Cookies.Delete("SSOToken");
        }
    }
}