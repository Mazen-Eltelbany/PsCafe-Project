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
    public partial class frmAddUpdateRoom : Form
    {
        private enum enMode { AddNew=0,Update=1};
        private enMode _Mode;
        private int _RoomID;
        public frmAddUpdateRoom()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }
        public frmAddUpdateRoom(int roomid)
        {
            InitializeComponent();
            _RoomID = roomid;
            _Mode = enMode.Update;
        }
        private void LoadInfo()
        {
            clsRooms room = clsRooms.Find(_RoomID);
            if(room==null)
            {
                MessageBox.Show("No Room With This ID", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            lbroomid.Text=room.RoomID.ToString();
            txtRHP.Text=room.RoomHourPrice.ToString();
            cbDeviceType.SelectedItem =room.DeviceInfo.DeviceName;
            cbRoomType.SelectedItem=room.RoomType;
            txtRoomNo.Text = room.RoomNumber;
        }
        private void ChangeText()
        {
            if (_Mode == enMode.AddNew) 
            {
                lbMain.Text = "Add New Room";
                gbInfo.Text = "Add Room";
            }
            else
            {
                lbMain.Text = "Update Room";
                gbInfo.Text = "Update Room";
            }

        }
        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled=!char.IsDigit(e.KeyChar)&&!char.IsControl(e.KeyChar);
        }

        private void frmAddUpdateRoom_Load(object sender, EventArgs e)
        {
            ChangeText();
            if(_Mode== enMode.Update)
            {
                LoadInfo();
            }

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            clsRooms room = new clsRooms();
            room.RoomNumber = txtRoomNo.Text;
            room.RoomType = cbRoomType.SelectedItem.ToString();
            room.RoomHourPrice = Convert.ToDouble(txtRHP.Text);
            room.RoomDeviceID = cbDeviceType.SelectedIndex + 1;
            room.RoomStatus = clsRooms.enRoomStatus.OpenToReserve;
            if (room.Save())
            {
                MessageBox.Show("Room Saved Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lbroomid.Text = room.RoomID.ToString();
                _Mode= enMode.Update;
                return;
            }
            else
            {
                MessageBox.Show("Room Saved Failed", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
    }
}
