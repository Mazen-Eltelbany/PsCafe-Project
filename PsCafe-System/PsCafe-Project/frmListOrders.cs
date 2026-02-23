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
    public partial class frmListOrders : Form
    {
        DataTable dt;
        DataView dv;
        public frmListOrders()
        {
            InitializeComponent();
        }
        private void _RefreshList()
        {
            dt = clsOrders.GetAllOrdersDetails();
            dv = dt.DefaultView;
            dgvOrders.DataSource = dv;
            double totalprofit = 0;

            for (int i = 0; i < dgvOrders.Rows.Count; i++)
            {
                if (dgvOrders.Rows[i].Cells[6].Value != DBNull.Value)
                {
                    totalprofit += Convert.ToDouble(dgvOrders.Rows[i].Cells[6].Value);
                }
            }

            lbTotalProfit.Text = totalprofit.ToString()+" EGP";
        }
        private void frmListOrders_Load(object sender, EventArgs e)
        {
            _RefreshList();
        }

        private void dgvOrders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
