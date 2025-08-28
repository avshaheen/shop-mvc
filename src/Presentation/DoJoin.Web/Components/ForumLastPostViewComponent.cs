using Microsoft.AspNetCore.Mvc;
using DoJoin.Services.Forums;
using DoJoin.Web.Factories;
using DoJoin.Web.Framework.Components;

namespace DoJoin.Web.Components;

public partial class ForumLastPostViewComponent : DoJoinViewComponent
{
    protected readonly IForumModelFactory _forumModelFactory;
    protected readonly IForumService _forumService;

    public ForumLastPostViewComponent(IForumModelFactory forumModelFactory, IForumService forumService)
    {
        _forumModelFactory = forumModelFactory;
        _forumService = forumService;
    }

    public async Task<IViewComponentResult> InvokeAsync(int forumPostId, bool showTopic)
    {
        var forumPost = await _forumService.GetPostByIdAsync(forumPostId);
        var model = await _forumModelFactory.PrepareLastPostModelAsync(forumPost, showTopic);

        return View(model);
    }
}