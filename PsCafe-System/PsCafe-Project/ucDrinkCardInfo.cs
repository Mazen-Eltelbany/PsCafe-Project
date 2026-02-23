using PsCafe_Bussiness;
using PsCafe_Project.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PsCafe_Project
{
    public partial class ucDrinkCardInfo : UserControl
    {
        private int _ProductID;
        private clsProducts _Product;
        public ucDrinkCardInfo()
        {
            InitializeComponent();
        }
        public int ProductID
        {
            get { return _ProductID; }
            set { _ProductID = value; }
        }
        public clsProducts SelectedProduct
        {
            get { return _Product; }
            set { _Product = value; }
        }
        public void LoadData(int productid)
        {
            _ProductID = productid;
            _Product = clsProducts.Find(_ProductID);
            if (_Product == null)
            {
                MessageBox.Show("Product Not Found");
                return;
            }
            lbName.Text = _Product.ProductName;
            lbPrice.Text=_Product.ProductPrice.ToString();
            lbStock.Text = _Product.IsStock ? "In Stock" : "Out Of Stock";
            if(lbStock.Text=="Out Of Stock")
            {
                btnBuy.Enabled = false;
            }
            lbID.Text = _Product.ProductID.ToString();
            ChangePicture();
        }
        private void ChangePicture()
        {
            if (string.IsNullOrEmpty(_Product.ImagePath))
            {
                pictureBox1.Image = Resources.DrinksMain;
                pictureBox1.ImageLocation = null;
            }
            else
            {
                pictureBox1.ImageLocation = _Product.ImagePath;
                pictureBox1.Image = null;
            }
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
        }
        private void ucDrinkCardInfo_Load(object sender, EventArgs e)
        {

        }

        private void gbInfo_Enter(object sender, EventArgs e)
        {

        }

        private void btnBuy_Click(object sender, EventArgs e)
        {
           clsRooms room = clsRooms.FindByRoomNum(txtRoomNo.Text.Trim());
           if (room == null) 
           {
                    MessageBox.Show("There is no Room With This Number,Write Another Number","Failed",MessageBoxButtons.OK,MessageBoxIcon.Error);
                    return;
           }
            if (room.RoomStatus == clsRooms.enRoomStatus.OpenToReserve)
            {
                MessageBox.Show("This Room Is Not Reserved Yet,Enter Another Room Number", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
                clsOrderItems orderitems = new clsOrderItems();
                orderitems.OrderID = clsOrders.GetLastOrderIdForRoom(room.RoomID);
                orderitems.ProductID = _Product.ProductID;
                orderitems.UnitPrice = _Product.ProductPrice;
                orderitems.Quantity = Convert.ToInt32(nudQuantityNum.Value);
                if (orderitems.Save())
                {
                    MessageBox.Show("Order Added SuccessFully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                else
                {
                    MessageBox.Show("Order Added failed", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

        private void txtRoomNo_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
    }
