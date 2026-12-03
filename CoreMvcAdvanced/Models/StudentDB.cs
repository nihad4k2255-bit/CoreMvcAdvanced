using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace CoreMvcAdvanced.Models
{
    public class StudentDB
    {
        SqlConnection con = new SqlConnection(@"server=LAPTOP-HJH692TE\SQLEXPRESS;database=CoreMvcAdvancedDB;Integrated Security=true;");

        public string InsertFN(InsertCls objcls)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_insertNewTab", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@stid", objcls.stId);//get
                cmd.Parameters.AddWithValue("@did", objcls.dId);//get
                cmd.Parameters.AddWithValue("@sna", objcls.sname);//get
                cmd.Parameters.AddWithValue("@sag", objcls.sage);
                cmd.Parameters.AddWithValue("@sgen", objcls.Gender);
                cmd.Parameters.AddWithValue("@squal", objcls.Qual);
                cmd.Parameters.AddWithValue("@sph", objcls.sphoto);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                return ("Inserted successfully");
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                return ex.Message;
            }
        }

        public List<Stclass> Selectstaes()
        {
            var getdata = new List<Stclass>();
            try
            {
                SqlCommand cmd = new SqlCommand("@sp_state", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                while (sdr.Read())
                {
                    var ob = new Stclass
                    {
                        stId = Convert.ToInt32(sdr["StateId"]),
                        stName = sdr["StateName"].ToString()
                    };
                    getdata.Add(ob);
                }
                con.Close();
                return getdata;
            }
            catch (Exception)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                throw;
            }
        }

        public List<Dclass> Selectdistricts(int stateId)
        {
            var getdata = new List<Dclass>();
            try
            {
                SqlCommand cmd = new SqlCommand("@sp_districts", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@stid", stateId);
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                while (sdr.Read())
                {
                    var o = new Dclass
                    {
                        dId = Convert.ToInt32(sdr["Dis"]),
                        dName = sdr["DName"].ToString()
                    };
                    getdata.Add(o);
                }
                con.Close();
                return getdata;
            }
            catch (Exception)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                throw;
            }
        }

        internal string InsertFn(InsertCls obcls)
        {
            throw new NotImplementedException();
        }

        public List<InsertCls> DisplayAll()
        {
            var getalldata = new List<InsertCls>();
            try
            {
                SqlCommand cmd = new SqlCommand("sp_SelectallNew", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                while (sdr.Read())
                {
                    var o = new InsertCls
                    {
                        sname = sdr["Sname"].ToString(),
                        stName = sdr["StateName"].ToString(),
                        dName = sdr["DName"].ToString(),
                        sage = Convert.ToInt32(sdr["Sage"].ToString()),
                        Gender = sdr["Sgender"].ToString(),
                        Qual = sdr["SQual"].ToString(),
                        sphoto = sdr["SPhoto"].ToString(),
                    };
                    getalldata.Add(o);
                }
                con.Close();
                return getalldata;
            }
            catch (Exception)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                throw;
            }
        }

    }
}
