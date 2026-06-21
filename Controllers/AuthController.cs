using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using SkiaSharp;
using webApiSSO.Data;
using webApiSSO.Models;
using webApiSSO.Services;
using System.Security.Cryptography;
using System.Text;

namespace webApiSSO.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        private readonly IMemoryCache _cache;
        private readonly AppDbContext _context;


        public AuthController(AuthService authService, AppDbContext context, IMemoryCache cache)
        {
            _authService = authService;
            _context = context;
            _cache = cache;
        }
        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();

            var hashedBytes =
                sha256.ComputeHash(
                    Encoding.UTF8.GetBytes(password));

            return Convert.ToBase64String(hashedBytes);
        }

        [HttpPost("forgot-password")]
        public IActionResult ForgotPassword(ForgotPasswordRequest request)
        {
            var user = _context.Users
                .FirstOrDefault(x => x.MobileNumber == request.MobileNumber);

            if (user == null)
            {
                return BadRequest("کاربر یافت نشد");
            }

            var random = new Random();
            var code = random.Next(10000, 99999).ToString();

            _cache.Set(
                $"reset_code_{request.MobileNumber}",
                code,
                TimeSpan.FromMinutes(5));

            return Ok(new
            {
                code = code,
                message = "کد ایجاد شد"
            });
        }
        [HttpPost("verify-reset-code")]
        public IActionResult VerifyResetCode(VerifyCodeRequest request)
        {
            if (!_cache.TryGetValue(
                $"reset_code_{request.MobileNumber}",
                out string savedCode))
            {
                return BadRequest("کد منقضی شده");
            }

            if (savedCode != request.Code)
            {
                return BadRequest("کد اشتباه است");
            }

            _cache.Set(
                $"reset_verified_{request.MobileNumber}",
                true,
                TimeSpan.FromMinutes(10));

            return Ok(new
            {
                success = true
            });
        }
        [HttpPost("reset-password")]
        public IActionResult ResetPassword(
          ResetPasswordRequest request)
        {
            if (!_cache.TryGetValue(
                $"reset_verified_{request.MobileNumber}",
                out bool verified))
            {
                return BadRequest("تایید انجام نشده");
            }

            var user = _context.Users
                .FirstOrDefault(x =>
                    x.MobileNumber == request.MobileNumber);

            if (user == null)
            {
                return BadRequest("کاربر یافت نشد");
            }

            user.PasswordHash =
                HashPassword(request.NewPassword);

            _context.SaveChanges();

            _cache.Remove(
                $"reset_verified_{request.MobileNumber}");

            _cache.Remove(
                $"reset_code_{request.MobileNumber}");

            return Ok(new
            {
                message = "رمز عبور تغییر کرد"
            });
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            // بررسی CAPTCHA
            var userCaptcha = Request.Headers["X-Captcha-Code"].FirstOrDefault();
            if (string.IsNullOrEmpty(userCaptcha))
            {
                return BadRequest(new { success = false, message = "کد امنیتی را وارد کنید" });
            }

            var sessionCaptcha = HttpContext.Session.GetString("CaptchaCode");
            if (sessionCaptcha == null || userCaptcha != sessionCaptcha)
            {
                return BadRequest(new { success = false, message = "کد امنیتی اشتباه است" });
            }

            // پاک کردن کد از Session (یکبار مصرف)
            HttpContext.Session.Remove("CaptchaCode");

            if (!ModelState.IsValid)
                return BadRequest(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)) });

            var user = await _authService.AuthenticateAsync(request.MobileNumber, request.Password);

            if (user == null)
                return Unauthorized(new { success = false, message = "شماره موبایل یا رمز عبور اشتباه است" });

            // ایجاد کوکی
            _authService.CreateAuthCookie(user, request.RememberMe);

            return Ok(new
            {
                success = true,
                message = "ورود موفقیت آمیز بود",
                returnUrl = request.ReturnUrl,
                user = new { user.Id, user.FullName, user.MobileNumber }
            });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)) });

            var (success, message, user) = await _authService.RegisterAsync(request.FullName, request.MobileNumber, request.Password);

            if (!success)
                return BadRequest(new { success = false, message });

            // بعد از ثبت نام، کاربر را وارد سیستم می‌کنیم
            _authService.CreateAuthCookie(user, false);

            return Ok(new
            {
                success = true,
                message = message,
                returnUrl = request.ReturnUrl,
                user = new { user.Id, user.FullName, user.MobileNumber }
            });
        }

        [HttpPost("logout")]
        public IActionResult Logout([FromBody] string returnUrl = null)
        {
            _authService.RemoveAuthCookie();
            return Ok(new { success = true, message = "خروج از سیستم با موفقیت انجام شد", returnUrl = returnUrl });
        }

        [HttpGet("check")]
        public IActionResult CheckAuth()
        {
            var user = _authService.GetUserFromCookie();
            if (user == null)
                return Unauthorized(new { isAuthenticated = false });

            return Ok(new { isAuthenticated = true, user = user });
        }

        [HttpGet("captcha")]
        public IActionResult GetCaptcha()
        {
            try
            {
                var random = new Random();
                var code = random.Next(10000, 99999).ToString();

                // ذخیره در Session
                HttpContext.Session.SetString("CaptchaCode", code);

                // ایجاد تصویر با SkiaSharp
                using (var bitmap = new SKBitmap(150, 50))
                using (var canvas = new SKCanvas(bitmap))
                {
                    // پس‌زمینه سفید
                    canvas.Clear(SKColors.WhiteSmoke);

                    // فونت
                    using (var paint = new SKPaint())
                    {
                        paint.Color = SKColors.DarkBlue;
                        paint.TextSize = 24;
                        paint.IsAntialias = true;

                        // نوشتن متن
                        canvas.DrawText(code, 10, 35, paint);

                        // اضافه کردن نویز (خطوط)
                        paint.Color = SKColors.Gray;
                        paint.StrokeWidth = 1;
                        for (int i = 0; i < 20; i++)
                        {
                            canvas.DrawLine(random.Next(150), random.Next(50), random.Next(150), random.Next(50), paint);
                        }

                        // نقطه‌های نویز
                        paint.Color = SKColors.Black;
                        for (int i = 0; i < 100; i++)
                        {
                            canvas.DrawPoint(random.Next(150), random.Next(50), paint);
                        }
                    }

                    // تبدیل به PNG
                    using (var image = SKImage.FromBitmap(bitmap))
                    using (var data = image.Encode(SKEncodedImageFormat.Png, 80))
                    {
                        return File(data.ToArray(), "image/png");
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}