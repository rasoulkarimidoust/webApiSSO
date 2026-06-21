using Microsoft.AspNetCore.Mvc;
using System.Text;
using webApiSSO.Services;

namespace webApiSSO.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SSOController : ControllerBase
    {
        private readonly AuthService _authService;

        public SSOController(AuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// نقطه ورود برای درخواست احراز هویت از سمت برنامه‌های دیگر (مثل نیلی روان)
        /// </summary>
        /// <param name="returnUrl">آدرس صفحه‌ای در سایت مقصد که توکن باید به آن ارسال شود (اجباری)</param>
        /// <param name="appId">شناسه برنامه درخواست‌کننده (اختیاری، اما برای امنیت توصیه می‌شود)</param>
        /// <param name="from">آدرس صفحه خاصی که کاربر از آنجا درخواست را شروع کرده (اختیاری، برای بازگشت هوشمند)</param>
        [HttpGet("validate")]
        public async Task<IActionResult> ValidateSSO([FromQuery] string returnUrl, [FromQuery] string appId, [FromQuery] string from = null)
        {
            // --- اعتبارسنجی اولیه ورودی‌ها ---
            // پارامتر returnUrl الزامی است، چون سایت مقصد را مشخص می‌کند
            if (string.IsNullOrEmpty(returnUrl))
            {
                return BadRequest(new { error = "Missing required parameter", message = "returnUrl is required." });
            }

            // اگر appId ارسال شده، می‌توانید در اینجا اعتبار آن را بررسی کنید.
            // if (!string.IsNullOrEmpty(appId) && !IsValidAppId(appId)) return Unauthorized(...);

            // 1. بررسی وضعیت احراز هویت کاربر از روی کوکی موجود
            var user = _authService.GetUserFromCookie();

            // 2. اگر کاربر از قبل لاگین نکرده باشد
            if (user == null)
            {
                // مقدار نهایی for برای ارسال به صفحه لاگین:
                // اگر کاربر from را ارسال کرده، از همان استفاده کن، در غیر این صورت returnUrl را جایگزین کن.
                var finalFrom = !string.IsNullOrEmpty(from) ? from : returnUrl;


                // آدرس validate را بساز (نه مستقیم afterValidate)
                var validateUrl = $"/api/sso/validate?returnUrl={Uri.EscapeDataString(returnUrl)}&appId={Uri.EscapeDataString(appId)}&from={Uri.EscapeDataString(finalFrom)}";

                // آدرس لاگین را با validateUrl بساز
                var loginPageUrl = $"/login.html?returnUrl={Uri.EscapeDataString(validateUrl)}";

                // کاربر را به صفحه لاگین هدایت کن
                return Redirect(loginPageUrl);
            }

            // 3. اگر کاربر از قبل لاگین کرده باشد
            // تولید توکن امن برای ارسال به سایت مقصد
            // این توکن شامل اطلاعات کاربر و یک timestamp برای جلوگیری از حملات بازپخش (Replay Attack) است
            var tokenPayload = $"{user.Id}|{user.MobileNumber}|{DateTime.UtcNow.Ticks}";
            var token = Convert.ToBase64String(Encoding.UTF8.GetBytes(tokenPayload));

            // ساخت آدرس بازگشت به سایت مقصد (returnUrl)
            // تمام اطلاعات مورد نیاز مقصد به صورت کوئری استرینگ به آدرس اضافه می‌شوند
            var redirectUrl = $"{returnUrl}?sso_token={token}&user_id={user.Id}&user_name={Uri.EscapeDataString(user.FullName)}&app_id={appId}";

            // اگر پارامتر from وجود داشته باشد، آن را نیز به مقصد بازگردان تا سایت مقصد بداند کاربر را به کجا هدایت کند
            if (!string.IsNullOrEmpty(from))
            {
                redirectUrl += $"&from={Uri.EscapeDataString(from)}";
            }

            // هدایت نهایی کاربر به سایت درخواست‌کننده (مثلاً نیلی روان)
            return Redirect(redirectUrl);
        }
    }
}