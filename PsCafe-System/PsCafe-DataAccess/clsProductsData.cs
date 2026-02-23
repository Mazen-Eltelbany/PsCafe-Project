using PsCafe_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsCafe_Bussiness
{
    public class clsProductsData
    {
        public static bool FindByID(int ProductID,ref string ProductName,ref float ProductPrice,ref bool IsStock,ref string imgpath)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = @"SELECT * FROM Products WHERE PRODUCTID=@PID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@PID",ProductID);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    ProductName = reader["ProductName"].ToString();
                    ProductPrice = Convert.ToInt32(reader["ProductPrice"]);
                    IsStock = Convert.ToBoolean(reader["Stock"]);
                    imgpath = reader["ImagePath"] != null ? reader["ImagePath"].ToString() : "";
                    isfound = true;
                }
            }
            catch (Exception ex) { clsDataAccessHelper.AddErrorToEventLog(ex); }
            finally { connection.Close(); }
            return isfound;
        }
        public static DataTable GetAllProducts()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = "SELECT * FROM Products";
            SqlCommand cmd = new SqlCommand(query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
            }
            catch (Exception ex) { clsDataAccessHelper.AddErrorToEventLog(ex); }
            finally { connection.Close(); }
            return dt;
        }
        public static int AddNewProduct(string productname,float productprice, bool stock,string imgpath)
        {
            int NewUserID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = @"INSERT INTO Products VALUES(@PN,@PP,@S,@imgp); SELECT SCOPE_IDENTITY();";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@PN",productname);
            cmd.Parameters.AddWithValue("@PP",productprice);
            cmd.Parameters.AddWithValue("@S", stock);
            if (string.IsNullOrEmpty(imgpath)) 
            {
                cmd.Parameters.AddWithValue("@imgp", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@imgp", imgpath);
            }
            try
            {
                connection.Open();
                object res = cmd.ExecuteScalar();
                if (res != null && int.TryParse(res.ToString(), out int insertedid))
                {
                    NewUserID = insertedid;
                }
            }
            catch (Exception ex) { clsDataAccessHelper.AddErrorToEventLog(ex); }
            finally { connection.Close(); }
            return NewUserID;
        }
        public static bool UpdateProduct(int productid, string productname, float productprice, bool stock,string imgpath)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = @"UPDATE PRODUCTS SET ProductName=@PN,ProductPrice=@PP,Stock=@S,ImagePath=@imgpath WHERE ProductID=@PID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@PN", productname);
            cmd.Parameters.AddWithValue("@PP", productprice);
            cmd.Parameters.AddWithValue("@S", stock);
            cmd.Parameters.AddWithValue("@PID", productid);
            if (string.IsNullOrEmpty(imgpath))
            {
                cmd.Parameters.AddWithValue("@imgpath", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@imgpath", imgpath);
            }
            try
            {
                connection.Open();
                RowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { clsDataAccessHelper.AddErrorToEventLog(ex); }
            finally { connection.Close(); }
            return RowsAffected > 0;
        }
        public static bool DeleteProduct(int ProductID)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = @"Delete From ProductS WHERE ProductID=@PID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@PID", ProductID);
            try
            {
                connection.Open();
                RowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { clsDataAccessHelper.AddErrorToEventLog(ex); }
            finally { connection.Close(); }
            return RowsAffected > 0;
        }
    }
}
