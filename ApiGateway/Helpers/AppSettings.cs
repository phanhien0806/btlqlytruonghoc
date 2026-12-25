namespace ApiGateway.Helpers
{
    public class AppSettings
    {
        public string Secret { get; set; } = string.Empty;
        public string Issuer { get; set; } = "QuanLyTruongHoc";
        public string Audience { get; set; } = "QuanLyTruongHocClient";
        public int ExpireHours { get; set; } = 8;
    }
}
