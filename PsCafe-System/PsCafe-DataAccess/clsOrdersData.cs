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
    public class clsOrdersData
    {
        public static bool FindByID(int OID, ref int RID, ref DateTime StartTime,ref DateTime EndTime,ref int cuid,ref bool isfinished)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = @"SELECT * FROM Orders WHERE OrderID=@OID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@OID", OID);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    RID = Convert.ToInt32(reader["RoomID"]);
                    StartTime = Convert.ToDateTime(reader["StartTime"]);
                    EndTime = reader["EndTime"]==DBNull.Value?DateTime.Now: Convert.ToDateTime(reader["EndTime"]);
                    cuid = Convert.ToInt32(reader["CreatedByUserID"]);
                    isfinished = Convert.ToBoolean(reader["IsFinished"]);
                    isfound = true;
                }
            }
            catch (Exception ex) { clsDataAccessHelper.AddErrorToEventLog(ex); }
            finally { connection.Close(); }
            return isfound;
        }
        public static bool FindByRoomID(ref int OID, int RID, ref DateTime StartTime,ref DateTime EndTime,ref int cuid,ref bool isfinished)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = @"SELECT * FROM Orders WHERE RoomID=@RID AND ISFINISHED=0";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@RID", RID);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    OID = Convert.ToInt32(reader["OrderID"]);
                    StartTime = Convert.ToDateTime(reader["StartTime"]);
                    EndTime = reader["EndTime"]==DBNull.Value?DateTime.Now: Convert.ToDateTime(reader["EndTime"]);
                    cuid = Convert.ToInt32(reader["CreatedByUserID"]);
                    isfinished = Convert.ToBoolean(reader["IsFinished"]);
                    isfound = true;
                }
            }
            catch (Exception ex) { clsDataAccessHelper.AddErrorToEventLog(ex); }
            finally { connection.Close(); }
            return isfound;
        }
        public static DataTable GetAllOrders()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = "SELECT * FROM Orders";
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
        public static DataTable GetAllOrdersToday()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = "SELECT * FROM OrderView WHERE StartTime >= CAST(GETDATE() AS DATE) AND EndTime<DATEADD(DAY, 1, CAST(GETDATE() AS DATE));";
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
        public static int AddOrder(int roomid,DateTime starttime,DateTime endtime,int cuid)
        {
            int NewOrderID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = @"
                            INSERT INTO Orders
                            (RoomID, StartTime, EndTime, CreatedByUserID,ISFINISHED)
                            VALUES
                            (@RID, @ST, @ET, @CUID,0);
                            SELECT SCOPE_IDENTITY(); Update Rooms Set Status=2 where RoomID=@RID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@RID", roomid);
            cmd.Parameters.AddWithValue("@ST", starttime);
            object etValue = (endtime == DateTime.MinValue) ? (object)DBNull.Value : endtime;
            cmd.Parameters.AddWithValue("@ET", etValue);
            cmd.Parameters.AddWithValue("@CUID",cuid);
            try
            {
                connection.Open();
                object res = cmd.ExecuteScalar();
                if (res != null && int.TryParse(res.ToString(), out int insertedid))
                {
                    NewOrderID = insertedid;
                }
            }
            catch (Exception ex) { clsDataAccessHelper.AddErrorToEventLog(ex); }
            finally { connection.Close(); }
            return NewOrderID;
        }
        public static bool UpdateOrder(int orderid,int roomid, DateTime starttime, DateTime endtime, int cuid,bool isFinished)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = @"UPDATE OrderS SET RoomID=@RID,StartTime=@ST,EndTime=@ET,CreatedByUserID=@CUID,ISFINISHED=@ISF WHERE OrderID=@OID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@RID", roomid);
            cmd.Parameters.AddWithValue("@ST", starttime);
            cmd.Parameters.AddWithValue("@ET", endtime);
            cmd.Parameters.AddWithValue("@CUID", cuid);
            cmd.Parameters.AddWithValue("@OID", orderid);
            cmd.Parameters.AddWithValue("@ISF", isFinished);

            try
            {
                connection.Open();
                RowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { clsDataAccessHelper.AddErrorToEventLog(ex); }
            finally { connection.Close(); }
            return RowsAffected > 0;
        }
        public static int GetLastOrderIdForRoom(int roomid)
        {
            int orderid=-1;
            SqlConnection connection=new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = @"SELECT TOP 1 OrderID FROM Orders WHERE ROOMID =@RID And IsFinished=0  ORDER BY OrderID DESC;";
            SqlCommand cmd=new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@RID", roomid);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read()) 
                {
                    orderid = Convert.ToInt32(reader["OrderID"]);
                }
                reader.Close();
            }
            catch(Exception ex)
            {
                clsDataAccessHelper.AddErrorToEventLog(ex);
            }
            finally { connection.Close(); }
            return orderid;
        }
        public static bool DeleteOrder(int OrderID)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = @"Delete From ProductS WHERE ProductID=@OID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@OID", OrderID);
            try
            {
                connection.Open();
                RowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { clsDataAccessHelper.AddErrorToEventLog(ex); }
            finally { connection.Close(); }
            return RowsAffected > 0;
        }
        public static DataTable GetAllOrderWithTotalPrice()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = @" SELECT * FROM ORDERVIEW ";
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
            catch (Exception ex)
            {
                clsDataAccessHelper.AddErrorToEventLog(ex);
            }
            finally { connection.Close(); }
            return dt;
        }
        public static double GetTotalPriceOfRoom(int roomid)
        {
            double totalPrice = 0;  
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = @" SELECT Top 1 TotalPrice FROM OrderView where RoomID=@RID Order by OrderID Desc ";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@RID", roomid);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    totalPrice = Convert.ToDouble(reader["TotalPrice"]);
                }
            }
            catch (Exception ex)
            {
                clsDataAccessHelper.AddErrorToEventLog(ex);
            }
            finally { connection.Close(); }
            return totalPrice;
        }
        public static double GetTotalPriceOfOrder(int orderid)
        {
            double totalPrice = 0;  
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = @" SELECT Top 1 TotalPrice FROM OrderView where OrderID=@OID Order by OrderID Desc ";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@OID", orderid);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    totalPrice = Convert.ToDouble(reader["TotalPrice"]);
                }
            }
            catch (Exception ex)
            {
                clsDataAccessHelper.AddErrorToEventLog(ex);
            }
            finally { connection.Close(); }
            return totalPrice;
        }
        public static double GetTotalProfitLastMonth()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessHelper.ConnectionString))
                {
                    connection.Open();
                    string query = @"SELECT SUM(TotalPrice) AS TOT_PER_MONTH
                                FROM OrderView
                                WHERE YEAR(StartTime)  = YEAR(DATEADD(MONTH, -1, GETDATE()))
                                AND MONTH(StartTime) = MONTH(DATEADD(MONTH, -1, GETDATE()))";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    object scalar=cmd.ExecuteScalar();
                    if (scalar == null || scalar == DBNull.Value)
                        return 0;

                    return Convert.ToDouble(scalar);
                }
            }
            catch (Exception ex)
            {
                clsDataAccessHelper.AddErrorToEventLog(ex);
            }
            return 0;
        }
    }
}
