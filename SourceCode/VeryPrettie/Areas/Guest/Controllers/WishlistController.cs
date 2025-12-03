using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Linq;
using VeryPrettie.Common;
using VeryPrettie.Models;
using VeryPrettie.Models.Entities;

namespace VeryPrettie.Areas.Guest.Controllers
{
    [Route("wishlist")]
    [Area("Guest")]
    public class WishlistController : Controller
    {
        public IActionResult Index(int? page, int? size)
        {
            VeryPrettieContext context = new VeryPrettieContext();
            List<WishlistModel> wishlistItems = new List<WishlistModel>();
            // Retrieve cookie
            var wishlistCookie = Request.Cookies[CookieCode.WISHLIST];
            if (!string.IsNullOrEmpty(wishlistCookie)) {
                wishlistItems = JsonConvert.DeserializeObject<List<WishlistModel>>(wishlistCookie) ?? new List<WishlistModel>();
            }

            var listID = wishlistItems.Select(x => x.ProductId).ToList();
            ResponsePageList model = new ResponsePageList() {
                current_page = page ?? 1,
                page_size = size ?? 5
            };
            int skip = model.page_size * (model.current_page - 1);
            var query = context.Products.Include(x => x.ProductImages).Where(x => listID.Contains(x.Id));
            var data = query.Skip(skip).Take(model.page_size).ToList();

            var total = query.Count();
            model.total_page = (int) Math.Ceiling((decimal) total / model.page_size);
            model.total_row = total;
            model.data = data;
            return View(model);
        }

        [HttpPost("delete")]
        public IActionResult Delete(decimal id)
        {
            try {
                List<WishlistModel> wishlistItems = new List<WishlistModel>();
                // Retrieve cookie
                var wishlistCookie = Request.Cookies[CookieCode.WISHLIST];
                if (!string.IsNullOrEmpty(wishlistCookie)) {
                    wishlistItems = JsonConvert.DeserializeObject<List<WishlistModel>>(wishlistCookie) ?? new List<WishlistModel>();
                }

                var item = wishlistItems.FirstOrDefault(x => x.ProductId == id);
                if (item != null) {
                    wishlistItems.Remove(item);
                    var cartCookieOptions = new CookieOptions {
                        HttpOnly = true
                    };
                    // Add to cookie
                    var wishlistCookieValue = JsonConvert.SerializeObject(wishlistItems);
                    Response.Cookies.Append(CookieCode.WISHLIST, wishlistCookieValue, cartCookieOptions);
                }
            } catch (Exception e) {
                Console.WriteLine(e.Message);
            }
            return RedirectToAction("Index");
        }
    }
}
