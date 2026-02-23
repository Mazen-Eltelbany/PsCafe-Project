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

namespace PsCafe_Project.Products
{
    public partial class frmAddUpdateProduct : Form
    {
        private int _ProductID;
        clsProducts product;
        private enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;
        public frmAddUpdateProduct()
        {
            InitializeComponent();
            _Mode=enMode.AddNew;
        }
        public frmAddUpdateProduct(int productid)
        {
            InitializeComponent();
            _ProductID = productid;
            _Mode = enMode.Update;
        }
        private void ChangePicture()
        {
            if (string.IsNullOrEmpty(product.ImagePath)||_Mode==enMode.AddNew)
            {
                pictureBox1.Image = Resources.DrinksMain; 
                pictureBox1.ImageLocation = null;
                btnRemove.Enabled = false;
            }
            else
            {
                pictureBox1.ImageLocation = product.ImagePath;
                pictureBox1.Image = null;
                btnRemove.Enabled = true;
            }
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void _LoadData()
        {

            txtName.Text = product.ProductName;
            txtPrice.Text = product.ProductPrice.ToString();
            chbStock.Checked = product.IsStock;
            ChangePicture();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            product.ProductName= txtName.Text;
            product.ProductPrice = Convert.ToInt32(txtPrice.Text);
            product.IsStock = chbStock.Checked;
            product.ImagePath=pictureBox1.ImageLocation;
            if (product.Save())
            {
                MessageBox.Show("Product Updated Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {
                MessageBox.Show("Product Updated Failed", "Fail", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
        private void ChangeText()
        {
            if (_Mode == enMode.AddNew)
            {
                lbMain.Text = "Add New Product";
            }
            else
            {
                lbMain.Text = "Update Product";
            }

        }
        private void txtPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void frmUpdateProduct_Load(object sender, EventArgs e)
        {
            if (_Mode == enMode.AddNew)
            {
                product = new clsProducts();
                btnRemove.Enabled= false;
            }
            if (_Mode == enMode.Update)
            {
                product = clsProducts.Find(_ProductID);
                if (product == null)
                {
                    MessageBox.Show("This Product Not Found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                _LoadData();
            }
            ChangeText();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image File|*.jpg;*.jpeg;*.png;*.bmp";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.ImageLocation = openFileDialog1.FileName;
                pictureBox1.SizeMode=PictureBoxSizeMode.StretchImage;
                btnRemove.Enabled = true;
            }
        }

        private void btnRemove_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pictureBox1.ImageLocation = null;
            pictureBox1.Image = Resources.DrinksMain;
            product.ImagePath = null;
            btnRemove.Enabled = false;
        }
    }
}
