using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace PsCafe_Bussiness
{
    public class clsProducts
    {
        public enum enMode { Add=0,Update=1};
        public enMode Mode {  get; set; }
        public int ProductID {  get; set; }
        public string ProductName { get; set; }
        public float ProductPrice {  get; set; }
        public bool IsStock {  get; set; }
        public string ImagePath {  get; set; }
        public clsProducts()
        {
            ProductID = -1;
            ProductName = "";
            ProductPrice=0;
            IsStock = false;
            ImagePath = "";
            Mode = enMode.Add;
        }
        public clsProducts(int productid, string productName,float productprice,bool isstock,string imagepath)
        {
            this.ProductID = productid;
            this.ProductName = productName;
            this.ProductPrice = productprice;
            this.IsStock = isstock;
            this.ImagePath = imagepath;
            Mode= enMode.Update;
        }
        public static clsProducts Find(int productid) 
        {
            string name = "",imagepath="";
            float price = 0;
            bool isstock = false;
            if(clsProductsData.FindByID(productid,ref name,ref price,ref isstock,ref imagepath))
            {
                return new clsProducts(productid,name,price,isstock,imagepath);
            }
            else
            {
                return null;
            }
        }
        public static DataTable GetAllProducts()
        {
            return clsProductsData.GetAllProducts();
        }
        private bool _AddProduct()
        {
            this.ProductID = clsProductsData.AddNewProduct(this.ProductName, this.ProductPrice, this.IsStock,this.ImagePath);
            return this.ProductID != -1;
        }
        private bool _UpdateProduct()
        {
            return clsProductsData.UpdateProduct(this.ProductID, this.ProductName, this.ProductPrice, this.IsStock,this.ImagePath);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Add:
                    if (_AddProduct())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _UpdateProduct();
            }
            return false;
        }
        public static bool Delete(int productid)
        {
            return clsProductsData.DeleteProduct(productid);
        }
    }
}
