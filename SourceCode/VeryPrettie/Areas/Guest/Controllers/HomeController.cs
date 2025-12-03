using Microsoft.AspNetCore.Mvc;
using VeryPrettie.Models.Entities;
using VeryPrettie.Common;
using Microsoft.EntityFrameworkCore;

namespace VeryPrettie.Areas.Guest.Controllers
{
    [Route("home")]
    [Area("Guest")]
    public class HomeController : Controller
    {
        public IActionResult Index(decimal? cid, string? k, int? page, int? size, int? sort)
        {
            VeryPrettieContext context = new VeryPrettieContext();
            ViewData["slides"] = context.SlideCarousels.Where(x => x.Status == Common.StatusCode.Using).ToList();
            List<ProductCategory> categories = context.ProductCategories.Where(x => x.IsVisible).OrderBy(x => x.Sorting).ToList();
            ViewData["categories"] = categories;
            var activeCategory = categories.FirstOrDefault(x => x.Id == cid);
            ViewData["activeCategory"] = (activeCategory == null) ? "All categories" : activeCategory.Name;

            ResponsePageList model = new ResponsePageList() {
                current_page = page ?? 1,
                page_size = size ?? 10
            };

            string keyword = k ?? "";
            int skip = model.page_size * (model.current_page - 1);
            var query = context.Products.Include(x => x.ProductImages)
                                        .Where(x => (x.CategoryId == cid || cid == null)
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
            ViewData["k"] = keyword;
            ViewData["cid"] = cid;
            ViewData["sort"] = sort;
            return View(model);
        }
    }
}
