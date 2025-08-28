namespace DoJoin.Web.Extend.Models.Requests;

public record InquiryRequestBodyModel
{
    public int PackageId { get; set; }

    public string Name { get; set; }

    public string PhoneCode { get; set; }

    public string PhoneNumber { get; set; }

    public string Description { get; set; }

    public bool B2B { get; set; }

    public IEnumerable<InquiryRequestUnitModel> Units { get; set; }



    public record InquiryRequestUnitModel
    {
        public int UnitId { get; set; }

        public int Quantity { get; set; }
    }
}