namespace webApiSSO.Models
{
    public class SSORedirectModel
    {
        public string ReturnUrl { get; set; }
        public string Token { get; set; }
        public UserInfo UserInfo { get; set; }
    }

    public class UserInfo
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string MobileNumber { get; set; }
    }
}