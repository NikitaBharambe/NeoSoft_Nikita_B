using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace Neosoft.DataAccess.Helper
{
    public class SqlHelper
    {
        private readonly string _conn;

        public SqlHelper(IConfiguration config)
        {
            _conn = config.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("DefaultConnection is not configured.");
        }

        public DataTable GetData(string sp, SqlParameter[]? param, CommandType commandType = CommandType.StoredProcedure)
        {
            using SqlConnection con = new SqlConnection(_conn);
            using SqlCommand cmd = new SqlCommand(sp, con);

            cmd.CommandType = commandType;

            if (param != null && param.Length > 0)
                cmd.Parameters.AddRange(param);

            using SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }

        public int Execute(string sp, SqlParameter[]? param, CommandType commandType = CommandType.StoredProcedure)
        {
            using SqlConnection con = new SqlConnection(_conn);
            using SqlCommand cmd = new SqlCommand(sp, con);

            cmd.CommandType = commandType;

            if (param != null && param.Length > 0)
                cmd.Parameters.AddRange(param);

            con.Open();
            return cmd.ExecuteNonQuery();
        }
    }
}
