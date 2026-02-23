using PsCafe_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace PsCafe_Bussiness
{
    public class clsUsersData
    {
        public static bool FindByID(int userid, ref string username, ref string password, ref int privilege,ref bool IsActive)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = @"SELECT * FROM USERS WHERE USERID=@USERID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@USERID", userid);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    username = reader["UserName"].ToString();
                    password = reader["Password"].ToString();
                    privilege = Convert.ToInt32(reader["Privilege"]);
                    IsActive = Convert.ToBoolean(reader["IsActive"]);
                    isfound = true;
                }
            }
            catch (Exception ex) { clsDataAccessHelper.AddErrorToEventLog(ex); }
            finally { connection.Close(); }
            return isfound;
        }
        public static bool FindByUserNameAndPassword(ref int userid, string username, string password, ref int privilege,ref bool IsActive)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = @"SELECT * FROM USERS WHERE UserName=@USN AND PASSWORD=@PASS";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@USN", username);
            cmd.Parameters.AddWithValue("@PASS", password);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    userid = Convert.ToInt32(reader["UserID"]);
                    privilege = Convert.ToInt32(reader["Privilege"]);
                    IsActive = Convert.ToBoolean(reader["IsActive"]);
                    isfound = true;
                }
            }
            catch (Exception ex) { clsDataAccessHelper.AddErrorToEventLog(ex); }
            finally { connection.Close(); }
            return isfound;
        }
        public static DataTable GetAllUsers()
        {
            DataTable dt = new DataTable();
            SqlConnection connection=new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = "SELECT * FROM USERS";
            SqlCommand cmd= new SqlCommand(query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader=cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
            }
            catch(Exception ex) { clsDataAccessHelper.AddErrorToEventLog(ex); }
            finally { connection.Close(); }
            return dt;
        }
        public static int AddNewUser(string username,string pass,int privilage)
        {
            int NewUserID = -1;
            SqlConnection connection= new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = @"INSERT INTO USERS VALUES(@USN,@PASS,@PRIV,1); SELECT SCOPE_IDENTITY();";
            SqlCommand cmd=new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@USN", username);
            cmd.Parameters.AddWithValue("@PASS", pass);
            cmd.Parameters.AddWithValue("@PRIV",privilage);
            try
            {
                connection.Open();
                object res=cmd.ExecuteScalar();
                if (res != null && int.TryParse(res.ToString(), out int insertedid))
                {
                    NewUserID = insertedid;
                }
            }catch(Exception ex) { clsDataAccessHelper.AddErrorToEventLog(ex);}
            finally { connection.Close(); }
            return NewUserID;
        }
        public static bool UpdateUser(int userid,string username,string pass,int privilage,bool IsActive)
        {
            int RowsAffected = 0;
            SqlConnection connection= new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = @"UPDATE USERS SET USERNAME=@USN,PASSWORD=@PASS,PRIVILEGE=@PRIV,ISACTIVE=@ISA WHERE USERID=@UID";
            SqlCommand cmd=new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@USN", username);
            cmd.Parameters.AddWithValue("@PASS", pass);
            cmd.Parameters.AddWithValue("@PRIV",privilage);
            cmd.Parameters.AddWithValue("@ISA",IsActive);
            cmd.Parameters.AddWithValue("@UID",userid);
            try
            {
                connection.Open();
                RowsAffected = cmd.ExecuteNonQuery();
            }catch(Exception ex) { clsDataAccessHelper.AddErrorToEventLog(ex);}
            finally { connection.Close(); }
            return RowsAffected>0;
        }
        public static bool DeleteUser(int userid)
        {
            int RowsAffected = 0;
            SqlConnection connection= new SqlConnection(clsDataAccessHelper.ConnectionString);
            string query = @"Delete From USERS WHERE USERID=@UID";
            SqlCommand cmd=new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@UID",userid);
            try
            {
                connection.Open();
                RowsAffected = cmd.ExecuteNonQuery();
            }catch(Exception ex) { clsDataAccessHelper.AddErrorToEventLog(ex);}
            finally { connection.Close(); }
            return RowsAffected>0;
        }
    }
}
