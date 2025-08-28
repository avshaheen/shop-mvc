namespace DoJoin.Services.Extend.Models.Identity.B2B
{
    public partial record B2BUploadDocumentAM
    {
        public int UserId { get; set; }
        public string LicenseFileName { get; set; }
        public string PassportFileName { get; set; }
        public string VatCertFileName { get; set; }
    }
}
