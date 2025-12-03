using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Linq;
using VeryPrettie.Common;
using VeryPrettie.Models.Entities;
using VeryPrettie.Services;

namespace VeryPrettie.Areas.Admin.Controllers
{
    [Route("admin/menu-setting")]
    [Area("Admin")]
    public class MenuSettingController : Controller
    {
        private readonly PageSettingService service = new PageSettingService();

        public IActionResult Index(string? keyword, int? page, int? size)
        {
            VeryPrettieContext context = new VeryPrettieContext();
            ViewData["errMsg"] = TempData["errMsg"];
            ViewData["keyword"] = keyword;
            ViewData["parentMenu"] = context.Menus.Where(x => x.Status == Common.StatusCode.Using).ToList();

            List<SqlParameter> parameters = new List<SqlParameter>();
            parameters.Add(new SqlParameter("@keyword", SqlDbType.NVarChar) { Value = keyword ?? "" });
            parameters.Add(new SqlParameter("@parentId", SqlDbType.Int) { Value = 0 });
            ResponsePageList rs = service.GetMenuPageable(parameters, page ?? 1, size ?? 10);
            return View(rs);
        }

        [HttpPost("create")]
        public IActionResult Create(Menu menu)
        {
            VeryPrettieContext context = new VeryPrettieContext();
            using (var transaction = context.Database.BeginTransaction()) {
                Menu item = new Menu() {
                    Name = menu.Name,
                    ParentId = menu.ParentId,
                    Status = menu.Status ?? "1",
                    Url = menu.Url,
                    Icon = menu.Icon,
                    Sorting = menu.Sorting,
                    IsVisible = true,
                    CanDelete = true
                };
                try {
                    context.Menus.Add(item);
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
        public IActionResult Update(Menu menu)
        {
            VeryPrettieContext context = new VeryPrettieContext();
            using (var transaction = context.Database.BeginTransaction()) {
                try {
                    Menu? item = context.Menus.FirstOrDefault(x => x.Id == menu.Id);
                    if (item == null) {
                        throw new Exception("Data does not exist!");
                    }
                    item.Name = menu.Name;
                    item.ParentId = menu.ParentId;
                    item.Url = menu.Url;
                    item.Sorting = menu.Sorting;
                    item.IsVisible = menu.IsVisible;

                    context.Menus.Update(item);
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

        [HttpPost("delete")]
        public IActionResult Delete(int[] ids)
        {
            VeryPrettieContext context = new VeryPrettieContext();
            using (var transaction = context.Database.BeginTransaction()) {
                try {
                    var list = context.Menus.Where(x => ids.Contains(x.Id));
                    var exceptList = list.Where(x => x.CanDelete == false);
                    if (exceptList.Count() > 0) {
                        string msg = string.Join(", ", exceptList.Select(x => x.Name));
                        throw new Exception("The selected items contain data cannot be deleted: " + msg);
                    }
                    context.Menus.RemoveRange(list);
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
