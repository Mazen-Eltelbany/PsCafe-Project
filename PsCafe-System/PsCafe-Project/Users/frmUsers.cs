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

namespace PsCafe_Project.Users
{
    public partial class frmUsers : Form
    {
        DataTable dt;
        DataView dv;
        public frmUsers()
        {
            InitializeComponent();
        }
        private void _RefreshList()
        {
            dt=clsUsers.GetAllUsers();
            dv = dt.DefaultView;
            dgvListUsers.DataSource = dv;
            if (dt.Rows.Count > 0)
            {
                dgvListUsers.Columns[0].HeaderText="User ID";
                dgvListUsers.Columns[1].HeaderText="User Name";
                dgvListUsers.Columns[2].Visible=false;
                dgvListUsers.Columns[3].HeaderText="Privilege";
                dgvListUsers.Columns[4].HeaderText="Is Active";
            }
        }
        private void frmUsers_Load(object sender, EventArgs e)
        {
            _RefreshList();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are You Sure You Want To Delete This User?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int userid = (int)dgvListUsers.CurrentRow.Cells[0].Value;
                if (userid == 1)
                {
                    MessageBox.Show("You Can't Delete Admin");
                    return;
                }
                if (clsUsers.DeleteUser(userid))
                {
                    MessageBox.Show("User Deleted SuccessFully", "Successtion",MessageBoxButtons.OK,MessageBoxIcon.Information);
                    return;
                }
                else
                {
                    MessageBox.Show("User Deletion Failed", "Fail", MessageBoxButtons.OK,MessageBoxIcon.Information);
                }
            }
            else
            {
                return;
            }
            _RefreshList();
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser user=new frmAddUpdateUser();
            user.ShowDialog();
            _RefreshList();
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int userid = (int)dgvListUsers.CurrentRow.Cells[0].Value;
            frmAddUpdateUser frm = new frmAddUpdateUser(userid);
            frm.ShowDialog();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            int userid = (int)dgvListUsers.CurrentRow.Cells[0].Value;
            if (userid == 1)
            {
                updateToolStripMenuItem.Enabled = false;
                deleteToolStripMenuItem.Enabled = false;
            }
            else
            {
                updateToolStripMenuItem.Enabled=true;
                deleteToolStripMenuItem.Enabled=true;
            }
        }
    }
}
