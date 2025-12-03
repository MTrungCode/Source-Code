using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Text.RegularExpressions;
using VeryPrettie.Common;
using VeryPrettie.Models.Entities;

namespace VeryPrettie.Areas.Admin.Controllers
{
    [Route("admin/page-setting")]
    [Area("Admin")]
    public class PageSettingController : Controller
    {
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
            var query = context.ParameterGroups.Where(x => EF.Functions.Like(x.Name.ToLower(), "%" + k.ToLower() + "%"));
            var data = query.Skip(skip).Take(model.page_size).ToList();
            var total = query.Count();

            model.total_page = (int) Math.Ceiling((decimal) total / model.page_size);
            model.total_row = total;
            model.data = data;
            return View(model);
        }

        [HttpPost("create")]
        public IActionResult Create(ParameterGroup group)
        {
            VeryPrettieContext context = new VeryPrettieContext();
            using (var transaction = context.Database.BeginTransaction()) {
                ParameterGroup item = new ParameterGroup() {
                    Code = Regex.Replace(group.Code, @"\s+", ""),
                    Name = group.Name
                };
                try {
                    context.ParameterGroups.Add(item);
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
        public IActionResult Update(ParameterGroup group)
        {
            VeryPrettieContext context = new VeryPrettieContext();
            using (var transaction = context.Database.BeginTransaction()) {
                try {
                    ParameterGroup? item = context.ParameterGroups.FirstOrDefault(x => x.Id == group.Id);
                    if (item == null) {
                        throw new Exception("Data does not exist!");
                    }
                    item.Code = group.Code;
                    item.Name = group.Name;

                    context.ParameterGroups.Update(item);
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
                    var list = context.ParameterGroups.Where(x => ids.Contains(x.Id));
                    context.ParameterGroups.RemoveRange(list);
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

        [HttpGet("group/{id}/parameters")]
        public IActionResult ViewParameters(decimal id, string? keyword, int? page, int? size)
        {
            VeryPrettieContext context = new VeryPrettieContext();
            ParameterGroup? group = context.ParameterGroups.FirstOrDefault(x => x.Id == id);
            if (group == null) {
                return Redirect("not-found");
            }
            ViewData["parent"] = group;
            ViewData["errMsg"] = TempData["errMsg"];
            ResponsePageList model = new ResponsePageList() {
                current_page = page ?? 1,
                page_size = size ?? 10
            };

            string k = keyword ?? "";
            int skip = model.page_size * (model.current_page - 1);
            var query = context.Parameters.Where(x => x.ParamGroupId == id 
                                                      && EF.Functions.Like(x.Name.ToLower(), "%" + k.ToLower() + "%"));
            var data = query.Skip(skip).Take(model.page_size).ToList();
            var total = query.Count();

            model.total_page = (int) Math.Ceiling((decimal) total / model.page_size);
            model.total_row = total;
            model.data = data;
            return View(model);
        }

        [HttpPost("group/parameters/update")]
        public IActionResult UpdateParameters(List<Parameter> parameters, decimal ParamGroupId)
        {
            if (parameters.Count() == 0) {
                return RedirectToAction("Index");
            }
            VeryPrettieContext context = new VeryPrettieContext();
            ParameterGroup? group = context.ParameterGroups.FirstOrDefault(x => x.Id == ParamGroupId);
            using (var transaction = context.Database.BeginTransaction()) {
                try {
                    if (group == null) { throw new Exception("Data does not exist!"); }
                    foreach (Parameter parameter in parameters) {
                        if (parameter.Id == 0) {
                            group.Parameters.Add(new Parameter() {
                                Code = parameter.Code,
                                Name = parameter.Name,
                                Content = parameter.Content,
                                IsVisible = true,
                                Sorting = parameter.Sorting,
                                ParamGroupId = group.Id
                            });
                        } else {
                            Parameter? item = context.Parameters.FirstOrDefault(p => p.Id == parameter.Id && p.ParamGroupId == group.Id);
                            if (item == null) { throw new Exception("Data does not exist!"); }
                            item.Code = parameter.Code;
                            item.Name = parameter.Name;
                            item.Content = parameter.Content;
                            item.IsVisible = true;
                            item.Sorting = parameter.Sorting;
                            context.Parameters.Update(item);
                        }
                    }
                    bool isSuccess = context.SaveChanges() > 0;
                    if (!isSuccess) { throw new Exception("Something error, please try again later!"); }
                    transaction.Commit();
                } catch (Exception e) {
                    TempData["errMsg"] = e.Message;
                    transaction.Rollback();
                }
            }
            return RedirectToAction("ViewParameters", new { id = group?.Id });
        }

        [HttpPost("group/parameters/delete")]
        public IActionResult DeleteParameter(decimal Id)
        {
            VeryPrettieContext context = new VeryPrettieContext();
            var item = context.Parameters.FirstOrDefault(x => x.Id == Id);
            using (var transaction = context.Database.BeginTransaction()) {
                try {
                    if (item == null) { throw new Exception("Data does not exist!"); }

                    context.Parameters.Remove(item);
                    bool isSuccess = context.SaveChanges() > 0;
                    if (!isSuccess) { throw new Exception("Something error, please try again later!"); }
                    transaction.Commit();
                } catch (Exception e) {
                    TempData["errMsg"] = e.Message;
                    transaction.Rollback();
                }
            }
            return RedirectToAction("ViewParameters", new { id = item?.ParamGroupId });
        }
    }
}
