using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Messages;

public partial record TestMessageTemplateModel : BaseDoJoinEntityModel
{
    public TestMessageTemplateModel()
    {
        Tokens = new List<string>();
    }

    public int LanguageId { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.MessageTemplates.Test.Tokens")]
    public List<string> Tokens { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.MessageTemplates.Test.SendTo")]
    public string SendTo { get; set; }
}