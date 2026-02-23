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
    public class clsRoomsData
    {
        public static bool FindByID(int RoomID, ref string RoomNumber,ref string RoomType, ref double RoomHourPrice, ref int Status,ref int RoomDeviceID)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = @"SELECT * FROM Rooms WHERE ROOMID=@RID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@RID", RoomID);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    RoomNumber = reader["RoomNo"].ToString();
                    RoomType =reader["RoomType"].ToString();
                    RoomHourPrice = Convert.ToDouble(reader["RoomHourPrice"]);
                    Status = Convert.ToInt32(reader["Status"]);
                    RoomDeviceID = Convert.ToInt32(reader["RoomDeviceID"]);
                    isfound = true;
                }
            }
            catch (Exception ex) { clsDataAccessHelper.AddErrorToEventLog(ex); }
            finally { connection.Close(); }
            return isfound;
        }
        public static bool FindByNumber(ref int RoomID,string RoomNumber,ref string RoomType, ref double RoomHourPrice, ref int Status,ref int RoomDeviceID)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = @"SELECT * FROM Rooms WHERE ROOMNo=@RNO";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@RNO", RoomNumber);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    RoomID= Convert.ToInt32(reader["RoomID"]);
                    RoomType =reader["RoomType"].ToString();
                    RoomHourPrice = Convert.ToDouble(reader["RoomHourPrice"]);
                    Status = Convert.ToInt32(reader["Status"]);
                    RoomDeviceID = Convert.ToInt32(reader["RoomDeviceID"]);
                    isfound = true;
                }
            }
            catch (Exception ex) { clsDataAccessHelper.AddErrorToEventLog(ex); }
            finally { connection.Close(); }
            return isfound;
        }
        public static DataTable GetAllRooms()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = "SELECT r.RoomID,R.RoomNo,R.RoomHourPrice,D.DeviceName,CASE R.STATUS WHEN 1 THEN 'Open To Reserve' when 2 Then 'Reserved' When 3 Then 'In Mantainence' end as Room_Status  FROM ROOMS R\r\n INNER JOIN Devices D ON D.DeviceID=R.RoomDeviceID";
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
        public static int AddNewRoom(string RoomNumber,string RoomType,double RoomHourPrice, int Status,int RoomDeviceID)
        {
            int NewRoomID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = @"INSERT INTO Rooms VALUES(@RNO,@RT,@RHP,@ST,@RDID); SELECT SCOPE_IDENTITY();";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@RNO", RoomNumber);
            cmd.Parameters.AddWithValue("@RT", RoomType);
            cmd.Parameters.AddWithValue("@RHP", RoomHourPrice);
            cmd.Parameters.AddWithValue("@ST", Status);
            cmd.Parameters.AddWithValue("@RDID", RoomDeviceID);
            try
            {
                connection.Open();
                object res = cmd.ExecuteScalar();
                if (res != null && int.TryParse(res.ToString(), out int insertedid))
                {
                    NewRoomID = insertedid;
                }
            }
            catch (Exception ex) { clsDataAccessHelper.AddErrorToEventLog(ex); }
            finally { connection.Close(); }
            return NewRoomID;
        }
        public static bool UpdateRoom(int RoomID,string RoomNumber, string RoomType, double RoomHourPrice, int Status, int RoomDeviceID)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = @"UPDATE Rooms SET RoomNo=@RNO,RoomType=@RT,RoomHourPrice=@RHP,Status=@RS,RoomDeviceID=@RDID WHERE RoomID=@RID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@RNO", RoomNumber);
            cmd.Parameters.AddWithValue("@RT", RoomType);
            cmd.Parameters.AddWithValue("@RHP", RoomHourPrice);
            cmd.Parameters.AddWithValue("@RS", Status);
            cmd.Parameters.AddWithValue("@RDID", RoomDeviceID);
            cmd.Parameters.AddWithValue("@RID", RoomID);
            try
            {
                connection.Open();
                RowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { clsDataAccessHelper.AddErrorToEventLog(ex); }
            finally { connection.Close(); }
            return RowsAffected > 0;
        }
        public static bool DeleteRoom(int RoomID)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = @"Delete From ROOMS WHERE RoomID=@RID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@RID", RoomID);
            try
            {
                connection.Open();
                RowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { clsDataAccessHelper.AddErrorToEventLog(ex); }
            finally { connection.Close(); }
            return RowsAffected > 0;
        }
        public static bool UpdateExpiredRoomsStatus()
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = @"UPDATE Rooms
                            SET Status = 1
                            WHERE RoomID NOT IN (
                                SELECT RoomID
                                FROM Orders
                                WHERE EndTime > GETDATE()
                            );";
            SqlCommand cmd = new SqlCommand(query, connection);
            try
            {
                connection.Open();
                int reader = cmd.ExecuteNonQuery();
                if (reader>0)
                {
                    isfound = true;
                }
            }
            catch (Exception ex)
            {
                clsDataAccessHelper.AddErrorToEventLog(ex);
                isfound = false;
            } 
            finally { connection.Close(); }
            return isfound;
        }
    }
}
