using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using VeryPrettie.Common;
using VeryPrettie.Models.Entities;

namespace VeryPrettie.Areas.Admin.Controllers
{
    [Route("admin/carousel-slider")]
    [Area("Admin")]
    public class CarouselSliderController : Controller
    {
        private readonly IWebHostEnvironment environment;
        public CarouselSliderController(IWebHostEnvironment webHostEnvironment) {
            environment = webHostEnvironment;
        }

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
            var query = context.SlideCarousels.Where(x => x.Status == Common.StatusCode.Using
                                && EF.Functions.Like(x.Name.ToLower(), "%" + k.ToLower() + "%"));
            var data = query.Skip(skip).Take(model.page_size).ToList();
            data.ForEach(x => x.FilePath = string.IsNullOrEmpty(x.FilePath) ? "" 
                                    : (x.FilePath + "?" + DateTime.Now.Ticks.ToString()));
            var total = query.Count();

            model.total_page = (int) Math.Ceiling((decimal) total / model.page_size);
            model.total_row = total;
            model.data = data;
            return View(model);
        }

        [HttpPost("create")]
        public IActionResult Create(SlideCarousel slide, IFormFile? file)
        {
            VeryPrettieContext context = new VeryPrettieContext();
            using (var transaction = context.Database.BeginTransaction()) {
                SlideCarousel item = new SlideCarousel() {
                    Name = slide.Name,
                    Title = slide.Title,
                    Content = slide.Content,
                    Status = slide.Status ?? "1",
                    Url = slide.Url,
                    Sorting = slide.Sorting,
                    FilePath = slide.FilePath
                };
                try {
                    // upload image first
                    var rs = UploadImage(item, file);
                    if (rs.success) {
                        item.FilePath = rs.message;
                    } else {
                        throw new Exception(rs.message);
                    }
                    context.SlideCarousels.Add(item);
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

        [HttpPost("update")]
        public IActionResult Update(SlideCarousel slide, IFormFile? file)
        {
            VeryPrettieContext context = new VeryPrettieContext();
            using (var transaction = context.Database.BeginTransaction()) {
                try {
                    SlideCarousel? item = context.SlideCarousels.FirstOrDefault(x => x.Id == slide.Id);
                    if (item == null) {
                        throw new Exception("Data does not exist!");
                    }
                    item.Name = slide.Name;
                    item.Title = slide.Title;
                    item.Content = slide.Content;
                    item.Url = slide.Url;
                    item.Sorting = slide.Sorting;

                    // upload image first
                    var rs = UploadImage(item, file);
                    if (rs.success) {
                        item.FilePath = string.IsNullOrEmpty(rs.message) ? item.FilePath : rs.message;
                    } else {
                        throw new Exception(rs.message);
                    }
                    context.SlideCarousels.Update(item);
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

        private ResponseExecute UploadImage(SlideCarousel slide, IFormFile? file)
        {
            ResponseExecute rs = new ResponseExecute() { success = true };
            if (file == null) { // if file = null, do nothing
                return rs;
            }

            string filePath = "media/Images/Slider/";
            if (!Directory.Exists(filePath)) {
                Directory.CreateDirectory(filePath);
            }
            // if has file upload, then remove old file
            string absolutePath = (!string.IsNullOrEmpty(slide.FilePath)) 
                                        ? Path.Combine(environment.ContentRootPath, slide.FilePath) : "";
            if (!string.IsNullOrEmpty(absolutePath) && System.IO.File.Exists(absolutePath)) {
                System.IO.File.Delete(absolutePath);
            }
            // and upload new file, db
            string newPath = filePath + slide.Name + ".jpg";
            absolutePath = Path.Combine(environment.ContentRootPath, newPath);
            try {
                var stream = new FileStream(absolutePath, FileMode.Create);
                file.CopyTo(stream);
                stream.Close();
                rs.message = newPath;
            } catch (Exception e) {
                string msg = e.Message.Trim();
                rs.success = false;
                rs.message = string.IsNullOrEmpty(msg) ? "Error occurred try again later" : msg;
                return rs;
            }
            rs.success = true;
            return rs;
        }

        [HttpPost("delete")]
        public IActionResult Delete(int[] ids)
        {
            VeryPrettieContext context = new VeryPrettieContext();
            using (var transaction = context.Database.BeginTransaction()) {
                try {
                    var list = context.SlideCarousels.Where(x => ids.Contains(x.Id));
                    // Clean up media files first
                    foreach (var slide in list) {
                        if (string.IsNullOrEmpty(slide.FilePath)) { continue; }
                        string absolutePath = Path.Combine(environment.ContentRootPath, slide.FilePath);
                        if (!string.IsNullOrEmpty(absolutePath) && System.IO.File.Exists(absolutePath)) {
                            System.IO.File.Delete(absolutePath);
                        }
                    }
                    context.SlideCarousels.RemoveRange(list);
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
    }
}
