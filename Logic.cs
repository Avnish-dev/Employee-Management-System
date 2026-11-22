using EmpCRUD.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace EmpCRUD
{
    public class Logic
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Employee"].ToString());

        public void InsertEmployee(InsertEmp InsertEmpobj)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("InsertEmp_Sp", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmpName", InsertEmpobj.EmpName);
                cmd.Parameters.AddWithValue("@EmpAddress", InsertEmpobj.EmpAddress);
                cmd.Parameters.AddWithValue("@EmpAge", InsertEmpobj.EmpAge);
                cmd.Parameters.AddWithValue("@EmpSalary", InsertEmpobj.EmpSalary);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public List<ListofEmp> ListofEmployee()
        {
            List<ListofEmp> listempobj = new List<ListofEmp>();
            try
            {
                SqlCommand cmd = new SqlCommand("ListofEmp_Sp", con);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                foreach (DataRow dr in dt.Rows)
                {
                    ListofEmp listofEmpobj = new ListofEmp()
                    {
                        EmpID = Convert.ToInt32(dr["EmpID"]),
                        EmpName = Convert.ToString(dr["EmpName"]),
                        EmpAddress = Convert.ToString(dr["EmpAddress"]),
                        EmpAge = Convert.ToString(dr["EmpAge"]),
                        EmpSalary = Convert.ToDecimal(dr["EmpSalary"]),

                    };
                    listempobj.Add(listofEmpobj);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return listempobj;
        }


        public void UpdateEmployee(UpdateEmp updateEmpobj)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("UpdateEmp_Sp", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmpID", updateEmpobj.EmpID);
                cmd.Parameters.AddWithValue("@EmpName", updateEmpobj.EmpName);
                cmd.Parameters.AddWithValue("@EmpAddress", updateEmpobj.EmpAddress);
                cmd.Parameters.AddWithValue("@EmpAge", updateEmpobj.EmpAge);
                cmd.Parameters.AddWithValue("@EmpSalary", updateEmpobj.EmpSalary);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void DeleteEmployee(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("DeleteEmp_Sp", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmpID", id);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
    }
}
