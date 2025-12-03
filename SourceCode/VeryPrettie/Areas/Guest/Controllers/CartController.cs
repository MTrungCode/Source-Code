using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using VeryPrettie.Common;
using VeryPrettie.Models;
using VeryPrettie.Models.Entities;

namespace VeryPrettie.Areas.Guest.Controllers
{
    [Route("shopping/cart")]
    [Area("Guest")]
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            VeryPrettieContext context = new VeryPrettieContext();
            List<CartModel> cartItems = new List<CartModel>();
            // Retrieve cookie
            var cartCookie = Request.Cookies[CookieCode.CART];
            if (!string.IsNullOrEmpty(cartCookie)) {
                cartItems = JsonConvert.DeserializeObject<List<CartModel>>(cartCookie) ?? new List<CartModel>();
            }

            cartItems.ForEach((item) => {
                Product? product = context.Products.Include(x => x.ProductImages).FirstOrDefault(x => x.Id == item.ProductId && x.IsVisible);
                item.IsAvailable = !(product == null);
                if (!(product == null)) {
                    item.ProductName = product.Name;
                    item.Slug = product.Slug;
                    item.ProductImages = product.ProductImages.ToList();

                    double discount = product.Discount ?? 0;
                    double price = product.Price;
                    int compare = DateTime.Compare(product.PromotionEnd ?? DateTime.Today.AddDays(-1), DateTime.Now);
                    item.Price = price;
                    item.NewPrice = (discount == 0 || compare < 0) ? price : (price - discount);
                }
            });

            return View(cartItems);
        }
    }
}
