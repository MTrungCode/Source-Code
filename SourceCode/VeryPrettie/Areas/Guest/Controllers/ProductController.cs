using Microsoft.AspNetCore.Mvc;
using VeryPrettie.Models.Entities;
using VeryPrettie.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Resources;
using Newtonsoft.Json;
using VeryPrettie.Models;

namespace VeryPrettie.Areas.Guest.Controllers
{
    [Area("Guest")]
    public class ProductController : Controller
    {
        [HttpGet("category")]
        public IActionResult Index(string s, string? k, int? page, int? size, int? sort)
        {
            VeryPrettieContext context = new VeryPrettieContext();
            ProductCategory? category = context.ProductCategories.FirstOrDefault(x => x.Slug == s && x.IsVisible);
            if (category == null) {
                return Redirect("not-found");
            }

            ResponsePageList model = new ResponsePageList() {
                current_page = page ?? 1,
                page_size = size ?? 10
            };

            string keyword = k ?? "";
            int skip = model.page_size * (model.current_page - 1);
            var query = context.Products.Include(x => x.ProductImages)
                                        .Where(x => (x.CategoryId == category.Id)
                                                    && EF.Functions.Like(x.Name.ToLower(), "%" + keyword.ToLower() + "%"));
            var data = new List<Product>();
            switch (sort ?? 0) {
                case 0: data = query.OrderByDescending(x => x.ViewCount).Skip(skip).Take(model.page_size).ToList(); break;
                case 1: data = query.OrderByDescending(x => x.CreatedDate).Skip(skip).Take(model.page_size).ToList(); break;
                case 2: data = query.OrderBy(x => x.Price).Skip(skip).Take(model.page_size).ToList(); break;
                case 3: data = query.OrderByDescending(x => x.Price).Skip(skip).Take(model.page_size).ToList(); break;
                default: data = query.Skip(skip).Take(model.page_size).ToList(); break;
            }
            var total = query.Count();

            model.total_page = (int) Math.Ceiling((decimal) total / model.page_size);
            model.total_row = total;
            model.data = data;
            ViewData["category"] = category;
            ViewData["k"] = keyword;
            ViewData["sort"] = sort;
            return View(model);
        }

        [HttpGet("product")]
        public IActionResult ProductDetail(string s)
        {
            VeryPrettieContext context = new VeryPrettieContext();
            Product? product = context.Products.Include(x => x.ProductImages)
                                               .FirstOrDefault(x => x.Slug == s && x.IsVisible);
            if (product == null) {
                return Redirect("not-found");
            }
            // Retrieve wishlist cookie
            List<WishlistModel> wishlistItems = new List<WishlistModel>();
            var wishlistCookie = Request.Cookies[CookieCode.WISHLIST];
            if (!string.IsNullOrEmpty(wishlistCookie)) {
                wishlistItems = JsonConvert.DeserializeObject<List<WishlistModel>>(wishlistCookie) ?? new List<WishlistModel>();
            }
            bool isExisted = wishlistItems.FirstOrDefault(x => x.ProductId == product.Id) != null;
            ViewData["canAddWishlist"] = !isExisted;

            // Retrieve cart cookie
            List<CartModel> cartItems = new List<CartModel>();
            var cartCookie = Request.Cookies[CookieCode.CART];
            if (!string.IsNullOrEmpty(cartCookie)) {
                cartItems = JsonConvert.DeserializeObject<List<CartModel>>(cartCookie) ?? new List<CartModel>();
            }
            isExisted = cartItems.FirstOrDefault(x => x.ProductId == product.Id) != null;
            ViewData["canAddToCart"] = !isExisted;

            return View(product);
        }

        [HttpPost("product/increase-view-count")]
        public JsonResult IncreaseViewCount(decimal id)
        {
            VeryPrettieContext context = new VeryPrettieContext();
            Product? product = context.Products.FirstOrDefault(x => x.Id == id && x.IsVisible);
            if (product == null) {
                return Json(new { error = true, msg = "Data does not exist!" });
            }
            product.ViewCount += 1;
            using (var transaction = context.Database.BeginTransaction()) {
                try {
                    context.Products.Update(product);
                    if (context.SaveChanges() == 0) { throw new Exception("Something error, please try again later!"); }
                    transaction.Commit();
                } catch (Exception e) {
                    transaction.Rollback();
                    return Json(new { error = true, msg = e.Message });
                }
            }
            return Json(new { error = false, msg = "Success" });
        }

        [HttpPost("product/add-to-wishlist")]
        public JsonResult AddToWishlist(decimal id)
        {
            VeryPrettieContext context = new VeryPrettieContext();
            Product? product = context.Products.FirstOrDefault(x => x.Id == id && x.IsVisible);
            if (product == null) {
                return Json(new { error = true, msg = "Data does not exist!" });
            }
            List<WishlistModel> wishlistItems = new List<WishlistModel>();
            try {
                // Retrieve cookie
                var wishlistCookie = Request.Cookies[CookieCode.WISHLIST];
                if (!string.IsNullOrEmpty(wishlistCookie)) {
                    wishlistItems = JsonConvert.DeserializeObject<List<WishlistModel>>(wishlistCookie) ?? new List<WishlistModel>();
                }
                bool isExisted = wishlistItems.FirstOrDefault(x => x.ProductId == id) != null;
                if (isExisted) { throw new Exception("The product already exists in the wishlist!"); }

                wishlistItems.Add(new WishlistModel() {
                    ProductId = product.Id,
                    ProductName = product.Name
                });
                var cartCookieOptions = new CookieOptions {
                    HttpOnly = true
                };
                // Add to cookie
                var wishlistCookieValue = JsonConvert.SerializeObject(wishlistItems);
                Response.Cookies.Append(CookieCode.WISHLIST, wishlistCookieValue, cartCookieOptions);
            } catch (Exception e) {
                return Json(new { error = true, msg = e.Message });
            }
            return Json(new { error = false, msg = wishlistItems.Count() });
        }

        [HttpPost("product/add-to-cart")]
        public JsonResult AddToCart(decimal id, int quantity)
        {
            VeryPrettieContext context = new VeryPrettieContext();
            Product? product = context.Products.FirstOrDefault(x => x.Id == id && x.IsVisible);
            if (product == null) {
                return Json(new { error = true, msg = "Data does not exist!" });
            }
            List<CartModel> cartItems = new List<CartModel>();
            try {
                // Retrieve cookie
                var cartCookie = Request.Cookies[CookieCode.CART];
                if (!string.IsNullOrEmpty(cartCookie)) {
                    cartItems = JsonConvert.DeserializeObject<List<CartModel>>(cartCookie) ?? new List<CartModel>();
                }
                bool isExisted = cartItems.FirstOrDefault(x => x.ProductId == id) != null;
                if (isExisted) { throw new Exception("The product already exists in the shopping cart!"); }

                cartItems.Add(new CartModel() {
                    ProductId = product.Id,
                    Quantity = quantity
                });
                var cookieOptions = new CookieOptions {
                    HttpOnly = true
                };
                // Add to cookie
                var cartCookieValue = JsonConvert.SerializeObject(cartItems);
                Response.Cookies.Append(CookieCode.CART, cartCookieValue, cookieOptions);
            } catch (Exception e) {
                return Json(new { error = true, msg = e.Message });
            }
            return Json(new { error = false, msg = cartItems.Count() });
        }
    }
}
