
namespace DoJoin.Web.Framework.Models;

/// <summary>
/// Represents base dojoinWeb entity model
/// </summary>
public partial record BaseDoJoinEntityModel : BaseDoJoinModel
{
    /// <summary>
    /// Gets or sets model identifier
    /// </summary>
    public virtual int Id { get; set; }
}