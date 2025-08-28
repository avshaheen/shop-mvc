using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Catalog;

public partial record VendorNavigationModel : BaseDoJoinModel
{
    public VendorNavigationModel()
    {
        Vendors = new List<VendorBriefInfoModel>();
    }

    public IList<VendorBriefInfoModel> Vendors { get; set; }

    public int TotalVendors { get; set; }
}

public partial record VendorBriefInfoModel : BaseDoJoinEntityModel
{
    public string Name { get; set; }

    public string SeName { get; set; }
}