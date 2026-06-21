using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace webApiSSO.Controllers
{
    [ApiController]
    public class HomeController : ControllerBase
    {
        // این متد به درخواست‌های GET به آدرس ریشه (مثلاً https://sso.ijk.ir) پاسخ می‌دهد
        [HttpGet("/")]
        public IActionResult Index([FromQuery] string returnUrl, [FromQuery] string appId, [FromQuery] string from)
        {
            // بررسی کنید که آیا پارامتر returnUrl وجود دارد
            if (string.IsNullOrEmpty(returnUrl))
            {
                // اگر پارامتری وجود نداشت، شاید بخواهید صفحه اصلی یا لاگین را نشان دهید
                return Redirect("/login.html");
            }

            // ساخت آدرس جدید با همان پارامترها اما برای مسیر /api/sso/validate
            var queryParams = new Dictionary<string, string>
            {
                ["returnUrl"] = returnUrl,
                ["appId"] = appId,
                ["from"] = from
            };

            var redirectUrl = QueryHelpers.AddQueryString("/api/sso/validate", queryParams);

            // هدایت به کنترلر Validate
            return Redirect(redirectUrl);
        }
    }
}