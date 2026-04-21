    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Security.Cryptography;
    using System.Text;
    using System.Threading.Tasks;

    namespace PsCafe_Bussiness
    {
        public class clsOrders
        {
            public enum enMode { Add=0,Update=1}
            public enMode Mode { get; set; }
            public int OrderID { get; set; }
            public int RoomID {  get; set; }
            public clsRooms RoomInfo {  get; set; }
            public DateTime StartTime {  get; set; }
            public DateTime EndTime { get; set; }
            public double Duration { get; set; }
            public int CreatedUserID {  get; set; }
            public clsUsers UserInfo {  get; set; }
            public bool IsFinshed {  get; set; }
            public clsOrders()
            {
                OrderID = -1;
                RoomID = 0;
                StartTime=DateTime.Now; 
                EndTime=DateTime.MinValue;
                CreatedUserID = 0;
                IsFinshed = false;
                Mode=enMode.Add;
            }
            public clsOrders(int orderID,int roomid,DateTime startdate,DateTime enddate,int cuid,bool isfinished)
            {
                this.OrderID=orderID;
                this.RoomID=roomid;
                this.RoomInfo = clsRooms.Find(roomid); 
                this.StartTime=startdate;
                this.EndTime=enddate;
                this.Duration = Math.Abs((enddate - startdate).TotalHours);
                this.CreatedUserID = cuid;
                this.IsFinshed= isfinished;
                this.UserInfo=clsUsers.FindByID(this.CreatedUserID);
                Mode=enMode.Update;
            }
            public static clsOrders Find(int orderid)
            {
                int roomid = 0,cuid=0;
                DateTime starttime=DateTime.Now,endtime=DateTime.Now;
                bool isfinished = false;
                if (clsOrdersData.FindByID(orderid,ref roomid,ref starttime,ref endtime,ref cuid,ref isfinished))
                {
                    return new clsOrders(orderid,roomid,starttime,endtime,cuid,isfinished);
                }
                else
                {
                    return null;
                }
            }
            public static clsOrders FindByRoomID(int Roomid)
            {
                int orderid = 0,cuid=0;
                DateTime starttime=DateTime.Now,endtime=DateTime.Now;
                bool isfinished = false;
                if (clsOrdersData.FindByRoomID(ref orderid,Roomid,ref starttime,ref endtime,ref cuid,ref isfinished))
                {
                    return new clsOrders(orderid,Roomid,starttime,endtime,cuid,isfinished);
                }
                else
                {
                    return null;
                }
            }
            public static DataTable GetAllOrder()
            {
                return clsOrdersData.GetAllOrders();
            }
            public static DataTable GetAllOrderToday()
            {
                return clsOrdersData.GetAllOrdersToday();
            }
            private bool _AddOrder()
            {
                this.OrderID= clsOrdersData.AddOrder(this.RoomID, this.StartTime, this.EndTime, this.CreatedUserID);
                return this.OrderID != -1;
            }
            private bool _UpdateOrder()
            {
                return clsOrdersData.UpdateOrder(this.OrderID, this.RoomID, this.StartTime, this.EndTime, this.CreatedUserID,this.IsFinshed);
            }
            public bool Save()
            {
                switch (Mode)
                {
                    case enMode.Add:
                        if (_AddOrder())
                        {
                            Mode = enMode.Update;
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    case enMode.Update:
                        return _UpdateOrder();
                }
                return false;
            }
            public static int GetLastOrderIdForRoom(int roomid)
            {
                return clsOrdersData.GetLastOrderIdForRoom(roomid);
            }
            public static DataTable GetOrderOfToday()
            {
                return clsOrdersData.GetAllOrdersToday();
            }
            public static DataTable GetAllOrdersDetails()
            {
                return clsOrdersData.GetAllOrderWithTotalPrice();
            }
            public static bool DeleteOrder(int orderid)
            {
                return clsOrdersData.DeleteOrder(orderid);
            }
            public static double GetTotalPriceOfRoom(int roomid)
            {
                return clsOrdersData.GetTotalPriceOfRoom(roomid);
            }
            public static double GetTotalPriceOfOrder(int Orderid)
            {
                return clsOrdersData.GetTotalPriceOfOrder(Orderid);
            }
            public static double GetTotalProfitOfLastMonth()
            {
                return clsOrdersData.GetTotalProfitLastMonth();
            }
        }
    }
