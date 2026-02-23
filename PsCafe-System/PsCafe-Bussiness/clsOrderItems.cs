using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace PsCafe_Bussiness
{
    public class clsOrderItems
    {
        public enum enMode { Add=0, Update=1}
        public enMode Mode { get; set; }
        public int OrderItemID { get; set; }
        public int OrderID { get; set; }
        public clsOrders OrderInfo {  get; set; }
        public int ProductID {  get; set; }
        public clsProducts ProductInfo {  get; set; }
        public double UnitPrice {  get; set; }
        public int Quantity {  get; set; }
        public clsOrderItems()
        {
            OrderItemID = -1;
            OrderID = 0;
            ProductID = 0;
            UnitPrice = 0;
            Quantity = 0;
            Mode= enMode.Add;
        }
        public clsOrderItems(int orderitemid,int orderid,int productid,double unitprice,int quantity)
        {
            this.OrderItemID = orderitemid;
            this.OrderID = orderid;
            this.OrderInfo = clsOrders.Find(orderid);
            this.ProductID = productid;
            this.ProductInfo= clsProducts.Find(productid);
            this.UnitPrice = unitprice;
            this.Quantity = quantity;
        }
        public static clsOrderItems Find(int orderitemid)
        {
            int orderid=0,productid=0,quantity=0;
            double unitprice = 0;
            if(clsOrderItemsData.FindByID(orderitemid,ref orderid,ref productid,ref unitprice,ref quantity))
            {
                return new clsOrderItems(orderitemid, orderid, productid,unitprice,quantity);
            }
            else
            {
                return null;
            }
        }
        public static DataTable GetAllOrdersItems()
        {
            return clsOrderItemsData.GetAllOrdersItems();
        }
        public static DataTable GetAllOrderItemByOrderID(int orderid) 
        {
            return clsOrderItemsData.GetAllOrderItemsbyOrderID(orderid);
        }
        private bool AddOrderItem()
        {
            this.OrderItemID =clsOrderItemsData.AddNewOrderItem(this.OrderID,this.ProductID,this.UnitPrice,this.Quantity);
            return this.OrderItemID!=-1;
        }
        private bool UpdateOrderItem()
        {
            return clsOrderItemsData.UpdateOrderItem(this.OrderItemID, this.OrderID, this.ProductID, this.UnitPrice, this.Quantity);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Add:
                    if (AddOrderItem())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return UpdateOrderItem();
            }
            return false;
        }
        public static bool Delete(int orderid)
        {
            return clsOrderItemsData.DeleteOrderItem(orderid);
        }
        public static DataTable GetAllOrderItemForRoom(int roomid)
        {
            return clsOrderItemsData.GetOrderItemsForRooms(roomid);
        }

    }
}
