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
    public class clsOrderItemsData
    {
        public static bool FindByID(int OIID,ref int OID,ref int PID,ref double UnitPrice,ref int Quantity)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = @"SELECT * FROM OrderItems WHERE OrderItemID=@OIID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@OIID", OIID);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    OID = Convert.ToInt32(reader["OrderID"]);
                    PID = Convert.ToInt32(reader["ProductID"]);
                    UnitPrice = Convert.ToDouble(reader["UnitPrice"]);
                    Quantity = Convert.ToInt32(reader["Quantity"]);
                    isfound = true;
                }
            }
            catch (Exception ex) { clsDataAccessHelper.AddErrorToEventLog(ex); }
            finally { connection.Close(); }
            return isfound;
        }
        public static DataTable GetAllOrdersItems()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = "SELECT * FROM OrderItems";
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
        public static DataTable GetAllOrderItemsbyOrderID(int oid)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = @"SELECT P.ProductName,OI.Quantity,OI.UnitPrice  FROM OrderItems OI INNER JOIN Products P ON P.ProductID=OI.ProductID WHERE OI.OrderID=@OID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@OID", oid);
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
        public static int AddNewOrderItem(int OID,int PID,double UnitPrice,int Quantity)
        {
            int NewOrderItemID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = @"INSERT INTO OrderItems VALUES(@OID,@PID,@UP,@Q); SELECT SCOPE_IDENTITY();";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@OID",OID);
            cmd.Parameters.AddWithValue("@PID",PID);
            cmd.Parameters.AddWithValue("@UP",UnitPrice);
            cmd.Parameters.AddWithValue("@Q",Quantity);
            try
            {
                connection.Open();
                object res = cmd.ExecuteScalar();
                if (res != null && int.TryParse(res.ToString(), out int insertedid))
                {
                    NewOrderItemID = insertedid;
                }
            }
            catch (Exception ex) { clsDataAccessHelper.AddErrorToEventLog(ex); }
            finally { connection.Close(); }
            return NewOrderItemID;
        }
        public static bool UpdateOrderItem(int OIID,int OID, int PID, double UnitPrice, int Quantity)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = @"UPDATE OrderItems SET OrderID=@OID,ProductID=@PID,UnitPrice=@UP,Quantity=@Q WHERE OrderItemID=@OIID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@OID", OID);
            cmd.Parameters.AddWithValue("@PID", PID);
            cmd.Parameters.AddWithValue("@UP", UnitPrice);
            cmd.Parameters.AddWithValue("@Q", Quantity);
            cmd.Parameters.AddWithValue("@OIID", OIID);
            try
            {
                connection.Open();
                RowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { clsDataAccessHelper.AddErrorToEventLog(ex); }
            finally { connection.Close(); }
            return RowsAffected > 0;
        }
        public static bool DeleteOrderItem(int orderItemid)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = @"Delete From OrderItems WHERE OrderItemID=@OIID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@OIID", orderItemid);
            try
            {
                connection.Open();
                RowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { clsDataAccessHelper.AddErrorToEventLog(ex); }
            finally { connection.Close(); }
            return RowsAffected > 0;
        }
        public static DataTable GetOrderItemsForRooms(int roomid)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = @" SELECT O.OrderID,R.RoomID,R.RoomNo,P.ProductName 
                             FROM OrderItems OI INNER JOIN Orders O ON O.OrderID=OI.OrderID 
                             INNER JOIN Products P ON P.ProductID=OI.ProductID
                             INNER JOIN Rooms R ON R.RoomID=O.RoomID
                             WHERE
                             R.RoomID=@RID
                            ";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@RID", roomid);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
            }
            catch (Exception ex)
            {
                clsDataAccessHelper.AddErrorToEventLog(ex);
            }
            finally { connection.Close(); }
            return dt;
        }

    }
}
