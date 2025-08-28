
using DoJoin.Web.Framework.Models;
namespace DoJoin.Web.Extend.Models.Account
{
    public partial record SignUpModel : BaseDoJoinEntityModel
    {
        public int NewUserPoint { get; set; }
        public string newUserPointValue { get; set; }
    }
}
