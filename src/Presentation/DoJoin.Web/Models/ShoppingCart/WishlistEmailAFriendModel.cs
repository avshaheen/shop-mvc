using System.ComponentModel.DataAnnotations;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Models.ShoppingCart;

public partial record WishlistEmailAFriendModel : BaseDoJoinModel
{
    [DataType(DataType.EmailAddress)]
    [DoJoinResourceDisplayName("Wishlist.EmailAFriend.FriendEmail")]
    public string FriendEmail { get; set; }

    [DataType(DataType.EmailAddress)]
    [DoJoinResourceDisplayName("Wishlist.EmailAFriend.YourEmailAddress")]
    public string YourEmailAddress { get; set; }

    [DoJoinResourceDisplayName("Wishlist.EmailAFriend.PersonalMessage")]
    public string PersonalMessage { get; set; }

    public bool SuccessfullySent { get; set; }
    public string Result { get; set; }

    public bool DisplayCaptcha { get; set; }
}