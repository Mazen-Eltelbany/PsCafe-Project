using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsCafe_Bussiness
{
    public class clsRooms
    {
        public enum enMode {Add=0,Update=1};
        public enum enRoomStatus { OpenToReserve=1,Reserved=2,InMentainance=3};
        public enMode Mode { get; set; }
        public int RoomID {  get; set; }
        public string RoomNumber {  get; set; }
        public string RoomType {  get; set; }
        public double RoomHourPrice {  get; set; }
        public enRoomStatus RoomStatus { get; set; }
        public int RoomDeviceID {  get; set; }
        public clsDevices DeviceInfo {  get; set; }
        public clsRooms() 
        {
            RoomID = -1;
            RoomNumber = "";
            RoomType = "";
            RoomHourPrice = 0;
            RoomStatus = enRoomStatus.OpenToReserve;
            RoomDeviceID = 0;
            Mode = enMode.Add;
        }
        public clsRooms(int roomid,string roomnumber,string roomtype,double roomhourprice,enRoomStatus roomstatus,int roomdeviceid)
        {
            this.RoomID = roomid;
            this.RoomNumber = roomnumber;
            this.RoomType = roomtype;
            this.RoomHourPrice = roomhourprice;
            this.RoomStatus = roomstatus;
            this.RoomDeviceID = roomdeviceid;
            this.DeviceInfo = clsDevices.Find(this.RoomDeviceID);
            Mode = enMode.Update;
        }
        public static clsRooms Find(int roomid)
        {
            string roomnum = "", roomtype = "";
            double rhp = 0;
            int status = 0;
            int roomdevid = 0;
            if (clsRoomsData.FindByID(roomid,ref roomnum,ref roomtype,ref rhp,ref status,ref roomdevid))
            {
                return new clsRooms(roomid, roomnum, roomtype, rhp,(enRoomStatus) status, roomdevid);
            }
            else
            {
                return null;
            }
        }
        public static clsRooms FindByRoomNum(string roomnumber)
        {

            string roomtype = "";
            double rhp = 0;
            int status = 0;
            int roomdevid = 0,roomid=0;
            if (clsRoomsData.FindByNumber(ref roomid,roomnumber,ref roomtype,ref rhp,ref status,ref roomdevid))
            {
                return new clsRooms(roomid,roomnumber,roomtype,rhp,(enRoomStatus) status,roomdevid);
            }
            else
            {
                return null;
            }
        }
        public static DataTable GetAllRooms()
        {
            return clsRoomsData.GetAllRooms();
        }
        private bool _AddRoom()
        {
           this.RoomID= clsRoomsData.AddNewRoom(this.RoomNumber, this.RoomType,this.RoomHourPrice,(int)this.RoomStatus,this.RoomDeviceID);
            return this.RoomID != -1;
        }
        private bool _UpdateRoom()
        {
            return clsRoomsData.UpdateRoom(this.RoomID, this.RoomNumber, this.RoomType, this.RoomHourPrice, (int)this.RoomStatus, this.RoomDeviceID);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Add:
                    if (_AddRoom())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _UpdateRoom();
            }
            return false;
        }
        public static bool DeleteRoom(int roomid)
        {
            return clsRoomsData.DeleteRoom(roomid);
        }
        public static bool UpdateExpiredReservationRooms()
        {
            return clsRoomsData.UpdateExpiredRoomsStatus();
        }
    }
}
