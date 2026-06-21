using System.ComponentModel.DataAnnotations;

namespace webApiSSO.Models
{
    public class RegisterRequest
    {
        [Required(ErrorMessage = "نام کامل الزامی است")]
        [MinLength(3, ErrorMessage = "نام باید حداقل 3 کاراکتر باشد")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "شماره موبایل الزامی است")]
        [Phone(ErrorMessage = "شماره موبایل نامعتبر است")]
        [RegularExpression(@"^09[0-9]{9}$", ErrorMessage = "شماره موبایل باید با 09 شروع شود و 11 رقم باشد")]
        public string MobileNumber { get; set; }

        [Required(ErrorMessage = "رمز عبور الزامی است")]
        [MinLength(6, ErrorMessage = "رمز عبور باید حداقل 6 کاراکتر باشد")]
        public string Password { get; set; }

        [Compare("Password", ErrorMessage = "رمز عبور و تکرار آن مطابقت ندارند")]
        public string ConfirmPassword { get; set; }

        public string ReturnUrl { get; set; }
    }
}