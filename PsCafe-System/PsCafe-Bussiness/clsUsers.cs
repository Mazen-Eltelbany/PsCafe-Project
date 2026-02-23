using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsCafe_Bussiness
{
    public class clsUsers
    {
        public enum enMode { AddNew=0, Update=1}
        public enum enPrivalege {Admin=-1,User=1 }
        public enMode Mode { get; set; }
        public int UserID {  get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }  
        public enPrivalege Privalege { get; set; }
        public bool IsActive {  get; set; }
        public clsUsers()
        {
            UserID = -1;
            UserName = "";
            Password = "";
            Privalege = enPrivalege.User;
            IsActive = false;
            Mode = enMode.AddNew;
        }
        private clsUsers(int UserID,string UserName, string Password,enPrivalege privalege,bool isactive)
        {
            this.UserID = UserID;
            this.UserName = UserName;
            this.Password = Password;
            this.Privalege = privalege;
            this.IsActive = isactive;
            Mode= enMode.Update;
        }
        public static clsUsers FindByID(int userid)
        {
            string username="",password="";
            int privelege = 0;
            bool isactive = false;
            if (clsUsersData.FindByID(userid, ref username, ref password, ref privelege,ref isactive))
            {
                return new clsUsers(userid,username,password,(enPrivalege)privelege,isactive);
            }
            else
            {
                return null;
            }
        }
        public static clsUsers FindByUserNameAndPassword(string userName, string password)
        {
            int userid = 0, pri = 0;
            bool isactive = false;
            if (clsUsersData.FindByUserNameAndPassword(ref userid,userName,password,ref pri,ref isactive))
            {
                return new clsUsers(userid, userName, password, (enPrivalege)pri, isactive);
            }
            else
            {
                return null;
            }
        }
        public static DataTable GetAllUsers()
        {
            return clsUsersData.GetAllUsers();
        }
        private bool _AddUser()
        {
            this.UserID = clsUsersData.AddNewUser(this.UserName, this.Password, (int)this.Privalege);
            return this.UserID != -1;
        }
        private bool _UpdateUser()
        {
            return clsUsersData.UpdateUser(this.UserID, this.UserName, this.Password, (int)this.Privalege, this.IsActive);
        }
        public bool Save()
        {
            switch (Mode) 
            {
                case enMode.AddNew:
                    if (_AddUser()) 
                    {
                        Mode= enMode.AddNew;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _UpdateUser();
            }
            return false;
        }
        public static bool DeleteUser(int userid)
        {
            return clsUsersData.DeleteUser(userid);
        }

    }
}
