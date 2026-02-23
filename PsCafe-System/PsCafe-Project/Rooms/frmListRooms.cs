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

namespace PsCafe_Project.Rooms
{
    public partial class frmListRooms : Form
    {
        private DataTable dt;
        private DataView dv;
        public frmListRooms()
        {
            InitializeComponent();
        }
        private void _RefreshList()
        {
            dt=clsRooms.GetAllRooms();
            dv = dt.DefaultView;
            dataGridView2.DataSource = dv;
        }

        private void frmListRooms_Load(object sender, EventArgs e)
        {
            _RefreshList();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmReserveRoom frm = new frmReserveRoom();
            frm.ShowDialog();
            _RefreshList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAddUpdateRoom room=new frmAddUpdateRoom();
            room.ShowDialog();
            _RefreshList();
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {

            int roomid = (int)dataGridView2.CurrentRow.Cells[0].Value;
            frmAddUpdateRoom frm=new frmAddUpdateRoom(roomid);
            frm.ShowDialog();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure You Want To Delete This Room?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int roomid = (int)dataGridView2.CurrentRow.Cells[0].Value;
                if (clsRooms.DeleteRoom(roomid))
                {
                    MessageBox.Show("Room Deleted SuccessFully", "Successtion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                else
                {
                    MessageBox.Show("Room Deletion Failed", "Fail", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                return;
            }
            _RefreshList();
        }
    }
}
