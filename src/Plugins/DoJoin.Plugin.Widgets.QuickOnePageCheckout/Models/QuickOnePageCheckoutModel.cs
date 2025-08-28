using DoJoin.Web.Framework.Models;
using DoJoin.Web.Models.Common;
using DoJoin.Web.Models.Customer;

namespace DoJoin.Plugin.Widgets.QuickOnePageCheckout.Models
{
    public partial record QuickOnePageCheckoutModel : BaseDoJoinModel
    {
        public QuickOnePageCheckoutModel()
        {
            DiscountBox = new DiscountBoxModel();
            GiftCardBox = new  GiftCardBoxModel();
        }
        public bool ShippingRequired { get; set; }
        public bool DisableBillingAddressCheckoutStep { get; set; }
        public CustomerAddressEditModel AddressModel { get; set; }
        public DiscountBoxModel DiscountBox { get; set; }
        public GiftCardBoxModel GiftCardBox { get; set; }
    }
    public partial record QopcAddressModel
    {

        public AddressModel Address { get; set; }
        public bool Selected { get; set; }
    }
    public partial record JsonModelError
    {

        public string Name { get; set; }
        public string Error { get; set; }
    }
    public partial record GiftCardBoxModel : BaseDoJoinModel
    {
        public GiftCardBoxModel()
        {
            GiftCards = new List<QopcGiftCard>();

        }
        public bool Display { get; set; }
        public string Message { get; set; }
        public bool IsApplied { get; set; }
        public IList<QopcGiftCard> GiftCards { get; set; }
    }

    public partial record DiscountBoxModel : BaseDoJoinModel
    {
        public DiscountBoxModel()
        {
            AppliedDiscountsWithCodes = new List<DiscountInfoModel>();
            Messages = new List<string>();
        }
          public string CurrentCode { get; set; }

        public List<DiscountInfoModel> AppliedDiscountsWithCodes { get; set; }
        public bool Display { get; set; }
        public List<string> Messages { get; set; }
        public bool IsApplied { get; set; }

        public record DiscountInfoModel : BaseDoJoinEntityModel
        {
            public string CouponCode { get; set; }
        }
    }

    public partial record QopcGiftCard : BaseDoJoinEntityModel
    {
        public string CouponCode { get; set; }
        public string Amount { get; set; }
        public string Remaining { get; set; }
    }

}