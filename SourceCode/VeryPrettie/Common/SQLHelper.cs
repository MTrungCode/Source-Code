using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Data.Common;
using System.Dynamic;
using VeryPrettie.Models.Entities;

namespace VeryPrettie.Common
{
    public class SQLHelper : IDisposable
    {
        public ResponseSingle GetSingle(string store, List<SqlParameter> parameters) {
            ResponseSingle response = new ResponseSingle();
            var rs = GetList(store, parameters);
            if (rs.success && rs.data != null) {
                response.data = rs.data.First();
            } else{
                response.success = false;
                response.message = "Lấy dữ liệu thất bại";
            }
            return response;
        }

        public ResponseList GetList(string store, List<SqlParameter> parameters) {
            ResponseList response = new ResponseList() { data = new List<dynamic>() };
            VeryPrettieContext context = new VeryPrettieContext();
            try {
                using (DbConnection connection = context.Database.GetDbConnection()) {
                    DbCommand command = connection.CreateCommand();
                    command.CommandText = store;
                    command.CommandType = CommandType.StoredProcedure;
                    foreach (SqlParameter parameter in parameters) {
                        command.Parameters.Add(parameter);
                    }

                    connection.Open();
                    DbDataReader reader = command.ExecuteReader();
                    List<dynamic> data = new List<dynamic>();
                    while (reader.Read()) {
                        dynamic item = new ExpandoObject();
                        var dict = item as IDictionary<string, object>;
                        for (int i = 0; i < reader.FieldCount; i++) {
                            dict.Add(reader.GetName(i), reader.GetValue(i));
                        }
                        data.Add(item);
                    }
                    response.data = data;
                    reader.Close();
                }
            } catch (Exception e) {
                response.success = false;
                response.message = e.Message;
            }
            return response;
        }

        public ResponsePageList GetPageList(string store, List<SqlParameter> parameters, int page, int size) {
            ResponsePageList response = new ResponsePageList() { 
                data = new List<dynamic>(),
                total_row = 0,
                total_page = 0,
                current_page = page,
                page_size = size
            };
            VeryPrettieContext context = new VeryPrettieContext();
            try {
                using (DbConnection connection = context.Database.GetDbConnection()) {
                    DbCommand command = connection.CreateCommand();
                    command.CommandText = store;
                    command.CommandType = CommandType.StoredProcedure;
                    foreach (SqlParameter parameter in parameters) {
                        command.Parameters.Add(parameter);
                    }
                    command.Parameters.Add(new SqlParameter("@page", SqlDbType.Int) { Value = page });
                    command.Parameters.Add(new SqlParameter("@size", SqlDbType.Int) { Value = size });

                    connection.Open();
                    DbDataReader reader = command.ExecuteReader();
                    List<dynamic> data = new List<dynamic>();
                    while (reader.Read()) {
                        dynamic item = new ExpandoObject();
                        var dict = item as IDictionary<string, object>;
                        for (int i = 0; i < reader.FieldCount; i++) {
                            dict.Add(reader.GetName(i), reader.GetValue(i));
                        }
                        data.Add(item);
                    }
                    response.data = data;
                    int totalRow = (data.Count() == 0) ? 0 : data.First().TOTAL_ROW;
                    response.total_page = (int) Math.Ceiling((decimal) totalRow / size);
                    response.total_row = totalRow;
                    reader.Close();
                }
            } catch (Exception e) {
                response.success = false;
                response.message = e.Message;
            }
            return response;
        }

        public void Dispose() {
        }
    }
}
