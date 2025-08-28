using Microsoft.AspNetCore.Mvc;
using DoJoin.Web.Factories;
using DoJoin.Web.Framework.Components;

namespace DoJoin.Web.Components;

public partial class PrivateMessagesSentItemsViewComponent : DoJoinViewComponent
{
    protected readonly IPrivateMessagesModelFactory _privateMessagesModelFactory;

    public PrivateMessagesSentItemsViewComponent(IPrivateMessagesModelFactory privateMessagesModelFactory)
    {
        _privateMessagesModelFactory = privateMessagesModelFactory;
    }

    public async Task<IViewComponentResult> InvokeAsync(int pageNumber, string tab)
    {
        var model = await _privateMessagesModelFactory.PrepareSentModelAsync(pageNumber, tab);
        return View(model);
    }
}