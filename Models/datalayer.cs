using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace machine_test_04.Models
{
    public class datalayer
    {
        SqlConnection _connection;

        public datalayer()
        {
            _connection = new SqlConnection("Data Source=INBOOK_X1;Initial Catalog=db_srnet;User ID=sa; Password=tmt_321;Integrated Security=True");
        }
        public int DML(string query, SqlParameter[] param)
        {
            SqlCommand cmd = new SqlCommand(query, _connection);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddRange(param);
            _connection.Open();
            int res = cmd.ExecuteNonQuery();
            _connection.Close();
            return res;
        }

        public DataTable selectalldata(string query, SqlParameter[] param)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand(query, _connection);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddRange(param);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            return dt;
        }
       
    }
}