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

namespace PsCafe_Project
{
    public partial class FrmShowLastOrderDetails : Form
    {
        private int _OrderID;
        private DataTable dt;
        public FrmShowLastOrderDetails(int orderid)
        {
            InitializeComponent();
            _OrderID = orderid;
        }
        private void _RefreshList()
        {
            dt = clsOrderItems.GetAllOrderItemByOrderID(_OrderID);
            dataGridView1.DataSource = dt;
            if (dataGridView1.ColumnCount == 0)
            {
                MessageBox.Show("Room Doesn't Ordered A Drink", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            double totalfees = clsOrders.GetTotalPriceOfOrder(_OrderID);
            lbTotalFees.Text= totalfees.ToString();
        }
        private void FrmShowLastOrderDetails_Load(object sender, EventArgs e)
        {
            _RefreshList();
        }
    }
}
