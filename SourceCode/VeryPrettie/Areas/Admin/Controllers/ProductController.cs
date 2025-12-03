using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NuGet.Packaging;
using System;
using System.Data;
using System.Text.RegularExpressions;
using VeryPrettie.Common;
using VeryPrettie.Models.Entities;

namespace VeryPrettie.Areas.Admin.Controllers
{
    [Route("admin")]
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly IWebHostEnvironment environment;
        public ProductController(IWebHostEnvironment webHostEnvironment) {
            environment = webHostEnvironment;
        }

        [HttpGet("category")]
        public IActionResult Index(string? keyword, int? page, int? size)
        {
            VeryPrettieContext context = new VeryPrettieContext();
            ViewData["errMsg"] = TempData["errMsg"];
            ResponsePageList model = new ResponsePageList() {
                current_page = page ?? 1,
                page_size = size ?? 10
            };

            string k = keyword ?? "";
            int skip = model.page_size * (model.current_page - 1);
            var query = context.ProductCategories.Where(x => EF.Functions.Like(x.Name.ToLower(), "%" + k.ToLower() + "%"));
            var data = query.Skip(skip).Take(model.page_size).ToList();
            var total = query.Count();

            model.total_page = (int) Math.Ceiling((decimal) total / model.page_size);
            model.total_row = total;
            model.data = data;
            return View(model);
        }

        [HttpPost("category/create")]
        public IActionResult Create(ProductCategory category)
        {
            VeryPrettieContext context = new VeryPrettieContext();
            using (var transaction = context.Database.BeginTransaction()) {
                ProductCategory item = new ProductCategory() {
                    Code = category.Code,
                    Name = category.Name,
                    Slug = SlugGenerator.SlugGenerator.GenerateSlug(category.Name),
                    Description = category.Description,
                    Sorting = category.Sorting,
                    IsVisible = true
                };
                try {
                    context.ProductCategories.Add(item);
                    bool isSuccess = context.SaveChanges() > 0;
                    if (!isSuccess) { throw new Exception("Something error, please try again later!"); }
                    transaction.Commit();
                } catch (Exception e) {
                    TempData["errMsg"] = e.Message;
                    transaction.Rollback();
                }
            }
            return RedirectToAction("Index");
        }

        [HttpPost("category/update")]
        public IActionResult Update(ProductCategory category)
        {
            VeryPrettieContext context = new VeryPrettieContext();
            using (var transaction = context.Database.BeginTransaction()) {
                try {
                    ProductCategory? item = context.ProductCategories.FirstOrDefault(x => x.Id == category.Id);
                    if (item == null) {
                        throw new Exception("Data does not exist!");
                    }
                    item.Code = category.Code;
                    item.Name = category.Name;
                    item.Slug = SlugGenerator.SlugGenerator.GenerateSlug(category.Name);
                    item.Description = category.Description;
                    item.Sorting = category.Sorting;
                    item.IsVisible = category.IsVisible;

                    context.ProductCategories.Update(item);
                    bool isSuccess = context.SaveChanges() > 0;
                    if (!isSuccess) { throw new Exception("Something error, please try again later!"); }
                    transaction.Commit();
                } catch (Exception e) {
                    TempData["errMsg"] = e.Message;
                    transaction.Rollback();
                }
            }
            return RedirectToAction("Index");
        }

        [HttpPost("category/delete")]
        public IActionResult Delete(int[] ids)
        {
            VeryPrettieContext context = new VeryPrettieContext();
            using (var transaction = context.Database.BeginTransaction()) {
                try {
                    var list = context.ProductCategories.Where(x => ids.Contains(x.Id));

                    context.ProductCategories.RemoveRange(list);
                    bool isSuccess = context.SaveChanges() > 0;
                    if (!isSuccess) { throw new Exception("Something error, please try again later!"); }
                    transaction.Commit();
                } catch (Exception e) {
                    TempData["errMsg"] = e.Message;
                    transaction.Rollback();
                }
            }
            return RedirectToAction("Index");
        }

        [HttpGet("category/{id}/product")]
        public IActionResult ViewProducts(decimal id, string? keyword, int? page, int? size)
        {
            VeryPrettieContext context = new VeryPrettieContext();
            ProductCategory? category = context.ProductCategories.FirstOrDefault(x => x.Id == id);
            if (category == null) {
                return Redirect("not-found");
            }
            ViewData["category"] = category;
            ViewData["errMsg"] = TempData["errMsg"];
            ResponsePageList model = new ResponsePageList() {
                current_page = page ?? 1,
                page_size = size ?? 10
            };

            string k = keyword ?? "";
            int skip = model.page_size * (model.current_page - 1);
            var query = context.Products.Where(x => x.CategoryId == id 
                                                    && EF.Functions.Like(x.Name.ToLower(), "%" + k.ToLower() + "%"));
            var data = query.Skip(skip).Take(model.page_size).ToList();
            var total = query.Count();

            model.total_page = (int) Math.Ceiling((decimal) total / model.page_size);
            model.total_row = total;
            model.data = data;
            return View(model);
        }

        [HttpPost("category/{id}/product/create")]
        public IActionResult CreateProduct(decimal id, Product product, List<IFormFile> Images)
        {
            VeryPrettieContext context = new VeryPrettieContext();
            ProductCategory? category = context.ProductCategories.FirstOrDefault(x => x.Id == id);
            using (var transaction = context.Database.BeginTransaction()) {
                try {
                    if (category == null) {
                        throw new Exception("Data does not exist!");
                    }
                    if (Images.Count() > 5) {
                        throw new Exception("Please upload maximum 5 files!");
                    }
                    Product item = new Product() {
                        Code = product.Code,
                        Name = product.Name,
                        Slug = SlugGenerator.SlugGenerator.GenerateSlug(product.Name),
                        Introduce = product.Introduce,
                        Content = product.Content,
                        Quantity = product.Quantity,
                        Price = product.Price,
                        Discount = product.Discount,
                        PromotionEnd = product.PromotionEnd,
                        CreatedDate = DateTime.Now,
                        ViewCount = product.ViewCount,
                        IsVisible = true
                    };

                    ResponseList rs = UploadImage(item, Images);
                    if (rs.data != null) {
                        rs.data.ToList().ForEach((x) => { item.ProductImages.Add(x); });
                    }
                    category.Products.Add(item);
                    bool isSuccess = context.SaveChanges() > 0;
                    if (!isSuccess) { throw new Exception("Something error, please try again later!"); }
                    transaction.Commit();
                } catch (Exception e) {
                    TempData["errMsg"] = e.Message;
                    transaction.Rollback();
                }
            }
            return RedirectToAction("ViewProducts", new { id = id });
        }

        [HttpGet("product/{id}")]
        public IActionResult UpdateProduct(decimal id)
        {
            VeryPrettieContext context = new VeryPrettieContext();
            Product? item = context.Products.Include(x => x.Category).Include(x => x.ProductImages)
                                            .FirstOrDefault(x => x.Id == id);
            if (item == null) {
                return Redirect("not-found");
            }
            ViewData["errMsg"] = TempData["errMsg"];
            ViewData["msg"] = TempData["msg"];
            return View(item);
        }

        [HttpPost("product/{id}/update")]
        public IActionResult UpdateProduct(decimal id, Product product, List<IFormFile>? Images)
        {
            VeryPrettieContext context = new VeryPrettieContext();
            Product? item = context.Products.Include(x => x.Category).Include(x => x.ProductImages)
                                            .FirstOrDefault(x => x.Id == id);
            using (var transaction = context.Database.BeginTransaction()) {
                try {
                    if (item == null) {
                        throw new Exception("Data does not exist!");
                    }
                    int remainingImg = 5 - item.ProductImages.Count();
                    if (Images != null && Images.Count() > remainingImg) {
                        throw new Exception("You can choose only " + remainingImg + " image(s).");
                    }
                    item.Code = product.Code;
                    item.Name = product.Name;
                    item.Slug = SlugGenerator.SlugGenerator.GenerateSlug(product.Name);
                    item.Introduce = product.Introduce;
                    item.Content = product.Content;
                    item.Quantity = product.Quantity;
                    item.Price = product.Price;
                    item.Discount = product.Discount;
                    item.PromotionEnd = product.PromotionEnd;
                    item.IsVisible = product.IsVisible;

                    ResponseList rs = UploadImage(item, Images);
                    if (rs.success && rs.data != null) {
                        rs.data.ToList().ForEach((x) => { item.ProductImages.Add(x); });
                    }
                    context.Products.Update(item);
                    bool isSuccess = context.SaveChanges() > 0;
                    if (!isSuccess) { throw new Exception("Something error, please try again later!"); }
                    transaction.Commit();
                    TempData["msg"] = "Update success";
                } catch (Exception e) {
                    TempData["errMsg"] = e.Message;
                    transaction.Rollback();
                }
            }
            return Redirect("/admin/product/" + id);
        }

        private ResponseList UploadImage(Product product, List<IFormFile>? images)
        {
            ResponseList rs = new ResponseList() { success = true };
            if (images == null) { return rs; }
            string filePath = "media/Images/Product/" + product.Code;
            if (!Directory.Exists(filePath)) {
                Directory.CreateDirectory(filePath);
            }

            List<ProductImage> productImgs = new List<ProductImage>();
            int index = 0;
            foreach (var file in images) {
                string path = filePath + "/" + DateTime.Now.Ticks + ".jpg";
                string absolutePath = Path.Combine(environment.ContentRootPath, path);
                try {
                    var stream = new FileStream(absolutePath, FileMode.Create);
                    file.CopyTo(stream);
                    stream.Close();
                    productImgs.Add(new ProductImage() {
                        Sorting = ++index,
                        Url = path, 
                    });
                } catch (Exception e) {
                    string msg = e.Message.Trim();
                    rs.success = false;
                    rs.message = string.IsNullOrEmpty(msg) ? "Error occurred try again later" : msg;
                    return rs;
                }
            }
            rs.data = productImgs;
            rs.success = true;
            return rs;
        }

        [HttpPost("category/{categoryId}/product/delete")]
        public IActionResult DeleteProduct(decimal categoryId, int[] ids)
        {
            VeryPrettieContext context = new VeryPrettieContext();
            using (var transaction = context.Database.BeginTransaction()) {
                try {
                    var list = context.Products.Include(x => x.ProductImages).Where(x => ids.Contains(x.Id));
                    foreach (var item in list) {
                        string filePath = "media/Images/Product/" + item.Code;
                        string absolutePath = Path.Combine(environment.ContentRootPath, filePath);
                        if (!string.IsNullOrEmpty(absolutePath) && Directory.Exists(absolutePath)) {
                            Directory.Delete(absolutePath, true);
                        }
                        context.ProductImages.RemoveRange(item.ProductImages);
                    }
                    context.Products.RemoveRange(list);
                    bool isSuccess = context.SaveChanges() > 0;
                    if (!isSuccess) { throw new Exception("Something error, please try again later!"); }
                    transaction.Commit();
                } catch (Exception e) {
                    TempData["errMsg"] = e.Message;
                    transaction.Rollback();
                }
            }
            return Redirect("/admin/category/" + categoryId + "/product");
        }

        [HttpPost("product/{productId}/images/delete")]
        public IActionResult DeleteProductImage(decimal productId, int Id)
        {
            VeryPrettieContext context = new VeryPrettieContext();
            using (var transaction = context.Database.BeginTransaction()) {
                try {
                    ProductImage? image = context.ProductImages.FirstOrDefault(x => x.Id == Id);
                    if (image == null) { throw new Exception("Data does not exist!"); }
                    string absolutePath = Path.Combine(environment.ContentRootPath, image.Url);
                    if (!string.IsNullOrEmpty(absolutePath) && System.IO.File.Exists(absolutePath)) {
                        System.IO.File.Delete(absolutePath);
                    }
                    context.ProductImages.Remove(image);
                    bool isSuccess = context.SaveChanges() > 0;
                    if (!isSuccess) { throw new Exception("Something error, please try again later!"); }
                    transaction.Commit();
                } catch (Exception e) {
                    TempData["errMsg"] = e.Message;
                    transaction.Rollback();
                }
            }
            return Redirect("/admin/product/" + productId);
        }
    }
}
