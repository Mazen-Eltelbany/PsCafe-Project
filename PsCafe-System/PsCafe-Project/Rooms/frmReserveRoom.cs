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
    public partial class frmReserveRoom : Form
    {
        public frmReserveRoom()
        {

            InitializeComponent();
            clsRooms.UpdateExpiredReservationRooms();
            _LoadRooms();
            notifyIcon1.Icon = this.Icon;
            notifyIcon1.Visible = true;

            notifyIcon1.ShowBalloonTip(
                5000,
                "Test",
                "Notification Working",
                ToolTipIcon.Info);

        }

        private void ucRoomCardInfo1_Load(object sender, EventArgs e)
        {

        }
        private void _LoadRooms()
        {
            DataTable dt = clsRooms.GetAllRooms();
            int x = -3;
            int y = 49;
            int spacing = 10;
            int roomWidth = 600;
            int roomHeight = 418;
            int maxWidth = this.ClientSize.Width;
            this.AutoScroll = true;
            foreach (DataRow row in dt.Rows)
            {
                int roomid = (int)row["RoomID"];
                ucReserveRoom room = new ucReserveRoom();
                room.LoadRoomInfo(roomid);
                room.OnRoomComplete += OnCompleteRoom;
                room.Size = new Size(roomWidth, roomHeight);
                room.Location = new Point(x, y);
                this.Controls.Add(room);

                x += roomWidth + spacing;

                if (x > maxWidth)
                {
                    x = 10; 
                    y += roomHeight + spacing;
                }
            }
        }

        private void OnCompleteRoom(object sender, ucReserveRoom.CompleteRoomEventArgs e)
        {
            string message= "Room " + e.RoomNo + " Has Finished In " + e.timetext + " Total Fees= " + e.totalprice;
            MessageBox.Show(message);
        }
        private void frmReserveRoom_Load(object sender, EventArgs e)
        {
        }
    }
}
