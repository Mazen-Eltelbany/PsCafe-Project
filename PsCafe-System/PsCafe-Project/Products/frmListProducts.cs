using PsCafe_Bussiness;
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
    public partial class frmListProducts : Form
    {
        private DataTable dt;
        private DataView dv;
        public frmListProducts()
        {
            InitializeComponent();
        }
        private void _RefreshList()
        {
            dt=clsProducts.GetAllProducts();
            dv = dt.DefaultView;
            dgvProducts.DataSource = dv;
        }
        private void frmListProducts_Load(object sender, EventArgs e)
        {
            _RefreshList();
        }

        private void avaliableProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int productid=(int)dgvProducts.CurrentRow.Cells[0].Value;
            clsProducts product = clsProducts.Find(productid);
            if (product == null)
            {
                return;
            }
            product.IsStock = true;
            if (product.Save())
            {
                MessageBox.Show("Product Updated Successfully");
                _RefreshList();
                return;
            }
            else
            {
                MessageBox.Show("Product Updated Failed");
            }
        }

        private void makeItOutOfStockToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int productid = (int)dgvProducts.CurrentRow.Cells[0].Value;
            clsProducts product = clsProducts.Find(productid);
            if (product == null)
            {
                return;
            }
            product.IsStock = false;
            if (product.Save())
            {
                MessageBox.Show("Product Updated Successfully");
                _RefreshList();
                return;
            }
            else
            {
                MessageBox.Show("Product Updated Failed");
            }

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            bool isstock = (bool)dgvProducts.CurrentRow.Cells[3].Value;
            if (isstock) 
            {
                avaliableProductToolStripMenuItem.Enabled = false;
                makeItOutOfStockToolStripMenuItem.Enabled = true;
            }
            else
            {
                avaliableProductToolStripMenuItem.Enabled=true;
                makeItOutOfStockToolStripMenuItem.Enabled= false;
            }
        }

        private void deleteProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int productid = (int)dgvProducts.CurrentRow.Cells[0].Value;
            if (MessageBox.Show("Are You Sure You Want To Delete This Product", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (clsProducts.Delete(productid))
                {
                    MessageBox.Show("Product Deleted Successfully", "Success");
                }
                else
                {
                    MessageBox.Show("Product Deleted Failed", "Failed");
                }
                _RefreshList();
            }
            else
            {
                return;
            }
        }

        private void updateProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int productid = (int)dgvProducts.CurrentRow.Cells[0].Value;
            frmAddUpdateProduct frm=new frmAddUpdateProduct(productid);
            frm.ShowDialog();
            _RefreshList();
        }
    }
}
