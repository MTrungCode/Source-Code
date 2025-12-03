using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Text;
using VeryPrettie.Common;
using VeryPrettie.Models;
using VeryPrettie.Models.Entities;

namespace VeryPrettie.Views.Shared.Components.HomeMenu
{
    public class HomeMenuViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            VeryPrettieContext context = new VeryPrettieContext();
            List<Menu> menus = context.Menus.Where(x => x.IsVisible)
                                    .OrderBy(x => x.Sorting)
                                    .ToList();
            var currentRoute = HttpContext.Request.Path.Value + HttpContext.Request.QueryString;
            var model = GenerateMenu(currentRoute ?? "", menus);

            // Wishlist cookie
            var wishlistCookie = Request.Cookies[CookieCode.WISHLIST];
            List<WishlistModel> wishlistItems = new List<WishlistModel>();
            if (!string.IsNullOrEmpty(wishlistCookie)) {
                wishlistItems = JsonConvert.DeserializeObject<List<WishlistModel>>(wishlistCookie) ?? new List<WishlistModel>();
            }
            ViewData["wishlist"] = (wishlistItems.Count() == 0) ? "" : wishlistItems.Count();

            // Cart cookie
            var cartCookie = Request.Cookies[CookieCode.CART];
            List<CartModel> cartItems = new List<CartModel>();
            if (!string.IsNullOrEmpty(cartCookie)) {
                cartItems = JsonConvert.DeserializeObject<List<CartModel>>(cartCookie) ?? new List<CartModel>();
            }
            ViewData["cart"] = (cartItems.Count() == 0) ? "" : cartItems.Count();
            return View("Default", model);
        }

        private string GenerateMenu(string currentRoute, List<Menu> menuItems, int? parentId = null)
        {
            var items = menuItems.Where(x => x.ParentId == parentId && x.IsVisible).OrderBy(x => x.Sorting);

            if (!items.Any()) {
                return string.Empty;
            }

            var sb = new StringBuilder();
            sb.Append("<ul>");
            foreach (var item in items) {
                var li = new StringBuilder();
                var a = new StringBuilder();

                a.AppendFormat("<a href='{0}'>{1}</a>", item.Url, item.Name);
                var subMenu = GenerateMenu(currentRoute, menuItems, item.Id);

                bool isActive = item.Url != null && item.Url.Equals(currentRoute);
                bool hasNoChild = string.IsNullOrEmpty(subMenu);
                if (hasNoChild) {
                    li.Append(isActive ? "<li class=\"active\">" : "<li>");
                } else {
                    li.Append(isActive ? "<li class=\"drop-down active\">" : "<li class=\"drop-down\">");
                }
                li.Append(a.ToString());
                li.Append(subMenu);

                li.Append("</li>");
                sb.Append(li.ToString());
            }
            sb.Append("</ul>");
            return sb.ToString();
        }
    }
}
