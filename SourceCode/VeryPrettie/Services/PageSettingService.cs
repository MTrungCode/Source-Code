using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Data.Common;
using System.Dynamic;
using VeryPrettie.Common;
using VeryPrettie.Models.Entities;

namespace VeryPrettie.Services
{
    public class PageSettingService
    {
        public ResponsePageList GetMenuPageable(List<SqlParameter> parameters, int page, int size)
        {
            var context = new SQLHelper();
            return context.GetPageList("GetMenuPageable", parameters, page, size);
        }
    }
}
