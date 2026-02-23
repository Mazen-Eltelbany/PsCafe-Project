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
    public class clsDevicesData
    {
        public static bool Find(int DeviceID,ref string devname)
        {
            bool isfound=false;
            SqlConnection connection=new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = @"SELECT * FROM DEVICES WHERE DEVICEID=@DID";
            SqlCommand cmd=new SqlCommand(query,connection);
            cmd.Parameters.AddWithValue("DID", DeviceID);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    devname = reader["DeviceName"].ToString();
                    isfound = true;
                }
            }
            catch (Exception ex)
            { 
                clsDataAccessHelper.AddErrorToEventLog(ex); 
            }
            finally { connection.Close(); }
            return isfound;
        }
        public static bool FindByName(ref int DeviceID,string devname)
        {
            bool isfound=false;
            SqlConnection connection=new SqlConnection();
            string query = @"SELECT * FROM DEVICES WHERE DEVICENAME=@DNAME";
            SqlCommand cmd=new SqlCommand(query,connection);
            cmd.Parameters.AddWithValue("DNAME", devname);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    DeviceID = Convert.ToInt32(reader["DeviceID"]);
                    isfound= true;
                }
            }
            catch (Exception ex) { clsDataAccessHelper.AddErrorToEventLog(ex); }
            finally { connection.Close(); }
            return isfound;
        }
        public static DataTable GetAllDevices()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = "SELECT * FROM DEVICES";
            SqlCommand cmd = new SqlCommand(query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader= cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
            }
            catch (Exception ex) { clsDataAccessHelper.AddErrorToEventLog(ex); }
            finally { connection.Close(); }
            return dt;
        }
    }
}
