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
    public partial class ucRoomCardInfo : UserControl
    {
        private int _RoomID;
        private clsRooms _Room;

        public ucRoomCardInfo()
        {
            InitializeComponent();
        }
        public int RoomID
        {
            get { return _RoomID; }
        }
        public Color GbColor
        {
            set { gbRoomInfo.BackColor = value; }
        }
        public Label Statuslb
        {
            get { return lbRoomStatus; }
            set { lbRoomStatus = value; }
        }
        public clsRooms SelectedRoom
        {
            get { return _Room; }
            set { _Room = value; }
        }
        public void _LoadData(int roomID)
        {
            _Room = clsRooms.Find(roomID);
            if (_Room == null)
            {
                MessageBox.Show("This Room with ID:" + roomID + " are not found");
                return;
            }
            this._RoomID = roomID;
            lbRoomID.Text= _Room.RoomID.ToString();
            lbRoomNo.Text= _Room.RoomNumber;
            lbRoomType.Text=_Room.RoomType;
            lbRHP.Text=_Room.RoomHourPrice.ToString();
            lbRoomDevice.Text = _Room.DeviceInfo.DeviceName;
            lbRoomStatus.Text=_Room.RoomStatus.ToString();
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void ucRoomCardInfo_Load(object sender, EventArgs e)
        {

        }

        private void lbRHP_Click(object sender, EventArgs e)
        {

        }
    }
}
