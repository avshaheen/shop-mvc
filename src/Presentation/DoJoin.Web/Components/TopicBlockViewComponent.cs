using Microsoft.AspNetCore.Mvc;
using DoJoin.Web.Factories;
using DoJoin.Web.Framework.Components;

namespace DoJoin.Web.Components;

public partial class TopicBlockViewComponent : DoJoinViewComponent
{
    protected readonly ITopicModelFactory _topicModelFactory;

    public TopicBlockViewComponent(ITopicModelFactory topicModelFactory)
    {
        _topicModelFactory = topicModelFactory;
    }

    public async Task<IViewComponentResult> InvokeAsync(string systemName)
    {
        var model = await _topicModelFactory.PrepareTopicModelBySystemNameAsync(systemName);
        if (model == null)
            return Content("");
        return View(model);
    }
}