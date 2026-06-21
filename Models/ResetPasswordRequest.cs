namespace webApiSSO.Models
{
    public class ResetPasswordRequest
    {
        public string MobileNumber { get; set; }
        public string NewPassword { get; set; }
    }
}
