using System.ComponentModel.DataAnnotations;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Models.Catalog;

public partial record ProductEmailAFriendModel : BaseDoJoinModel
{
    public int ProductId { get; set; }

    public string ProductName { get; set; }

    public string ProductSeName { get; set; }

    [DataType(DataType.EmailAddress)]
    [DoJoinResourceDisplayName("Products.EmailAFriend.FriendEmail")]
    public string FriendEmail { get; set; }

    [DataType(DataType.EmailAddress)]
    [DoJoinResourceDisplayName("Products.EmailAFriend.YourEmailAddress")]
    public string YourEmailAddress { get; set; }

    [DoJoinResourceDisplayName("Products.EmailAFriend.PersonalMessage")]
    public string PersonalMessage { get; set; }

    public bool SuccessfullySent { get; set; }
    public string Result { get; set; }

    public bool DisplayCaptcha { get; set; }
}