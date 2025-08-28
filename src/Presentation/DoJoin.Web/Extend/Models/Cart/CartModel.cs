using DoJoin.Web.Framework.Models;
using DoJoin.Services.Extend.Models.Core.Cart;

namespace DoJoin.Web.Extend.Models
{
    public record CartModel : BaseDoJoinEntityModel
    {
        public CartModel() {

            CartItems = new List<CartItemAM>();
        }
        public List<CartItemAM> CartItems { get; set; }
    }
}
