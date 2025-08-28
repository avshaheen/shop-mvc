using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Core.Domain.Catalog;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Common;

public partial record AddressModel : BaseDoJoinEntityModel
{
    public string Latitude { get; set; }

    public string Longitude { get; set; }
}