namespace VeryPrettie.Common
{
    /// <summary>
    /// 1: Hoạt động, 0: Khoá, -1: Xoá
    /// </summary>
    public class StatusCode
    {
        public static string Deleted = "-1";
        public static string Blocking = "0";
        public static string Using = "1";
    }

    public class CookieCode
    {
        public static string WISHLIST = "VERY_PRETTIE_WISH_LIST";
        public static string CART = "VERY_PRETTIE_SHOPPING_CART";
    }
}
