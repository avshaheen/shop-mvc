namespace DoJoin.Services.Extend.Models
{
    public enum LogSource
    {
        // Activity detail
        Activity_Explore = 100,
        Activity_ActivitiesList,
        Activity_Category,
        Activity_Collection,
        Activity_Search,
        Activity_DeepLink,
        Activity_Popup,
        Activity_ActivityDescription,
        Activity_Related,
        Activity_Cart,
        Activity_Deals,
        Activity_Wishlist,
        Activity_Suggestion,
        Activity_PushNotification,
        Activity_OrderDetail,
        Activity_Combo,
        Activity_RefundRequest,

        // Reviews
        Review_ActivityDetail = 200,
        Review_SeeAll,

        // Activity list
        List_Explore = 300,
        List_Popup,
        List_Search,
        List_Cart,
        List_ActivitiesList,
        List_ActivityDetail,
        List_Wishlist,
        List_Orders,
        List_DeepLink,
        List_PushNotification,

        // Cart
        Cart_Explore = 400,
        Cart_ActivitiesList,
        Cart_AddToCart,
        Cart_Orders,
        Cart_DeepLink,

        // Checkout
        Checkout_Cart = 500,
        Checkout_Confirm
    }

    public static class LogType
    {
        public static string Source => "_src";

        public static string RefName  = "_ref";
    }

}
