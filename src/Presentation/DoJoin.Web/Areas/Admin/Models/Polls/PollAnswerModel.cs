using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Polls;

/// <summary>
/// Represents a poll answer model
/// </summary>
public partial record PollAnswerModel : BaseDoJoinEntityModel
{
    #region Properties

    public int PollId { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.Polls.Answers.Fields.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.Polls.Answers.Fields.NumberOfVotes")]
    public int NumberOfVotes { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.Polls.Answers.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    #endregion
}