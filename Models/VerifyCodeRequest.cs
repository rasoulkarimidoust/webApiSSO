namespace webApiSSO.Models
{
    public class VerifyCodeRequest
    {
        public string MobileNumber { get; set; }
        public string Code { get; set; }
    }
}
