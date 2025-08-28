using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace DoJoin.Web.Extend.Models.Profile
{
    public partial record ProfileModel : BaseDoJoinEntityModel
    {
        public ProfileModel() {
             AvailableGenderList = new List<SelectListItem>();
        }   
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string CountryPhoneCode { get; set; }
        public string FirstName { get; set; }
        public bool IsDefaultAvatar { get; set; }
        public string LastName { get; set; }
        [DataType(DataType.EmailAddress)]
        [NoTrim]
        public string VerifiedEmail { get; set; }
        [DataType(DataType.EmailAddress)]
        [NoTrim]
        public string UnverifiedEmail { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public string Zip { get; set; }
        public int Gender { get; set; }
        public DateTime? Birthdate { get; set; }
        public string AvatarUrl { get; set; }
        public List<SelectListItem> AvailableGenderList { get; set; }

        [DataType(DataType.Password)]
        [NoTrim]
        public string OldPassword { get; set; }
        [DataType(DataType.Password)]
        [NoTrim]
        public string NewPassword { get; set; }
        public string RedirectToUrl { get; set; }
    }
}
