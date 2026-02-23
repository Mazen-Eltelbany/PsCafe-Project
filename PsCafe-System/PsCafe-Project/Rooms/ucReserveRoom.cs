using PsCafe_Bussiness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PsCafe_Project.Rooms
{
    public partial class ucReserveRoom : UserControl
    {
        private int _OrderID;
        private clsOrders Order;
        public ucReserveRoom()
        {
            InitializeComponent();
        }
        public int OrderID
        {
            get {  return _OrderID; }
        }
        public int RoomID
        {
            get { return ucRoomCardInfo1.RoomID; }
        }
        public class CompleteRoomEventArgs:EventArgs
        {
            public string RoomNo { get; }
            public string timetext { get; }
            public double rhp { get; }
            public double totalprice { get; }
            public CompleteRoomEventArgs(string roomno,string timetext, double rhp, double totalprice)
            {
                this.RoomNo = roomno;
                this.timetext = timetext;
                this.rhp = rhp;
                this.totalprice = totalprice;
            }
        }
        public event EventHandler<CompleteRoomEventArgs> OnRoomComplete;
        public void RaiseOnCompleteRoom(string roomno,string timetext,double rhp,double totalprice)
        {
             RaiseOnCompleteRoom(new CompleteRoomEventArgs(roomno,timetext, rhp, totalprice));
        } 
        protected virtual void RaiseOnCompleteRoom(CompleteRoomEventArgs e)
        {
            OnRoomComplete?.Invoke(this, e);
        }
        int _Seconds;

        private void StartReservation()
        {
            Order = new clsOrders();

            Order.RoomID = ucRoomCardInfo1.RoomID;
            Order.StartTime = DateTime.Now;
            Order.CreatedUserID = clsGlobal.CurrentUser.UserID;
            Order.IsFinshed = false;

            try
            {
                if (Order.Save())
                {
                    _OrderID = Order.OrderID;
                }
                else
                {
                    MessageBox.Show("Save returned false");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void FinishReservation()
        {
            if (Order == null) return;
            Order.EndTime = DateTime.Now;
            Order.IsFinshed = true;

            Order.Save();
        }
        private void TimeOfRoom()
        {
            if (rdoneHour.Checked)
            {
                if (_Seconds == 3600)
                {
                    btnFinish.PerformClick();
                }
            }
            else if (rdTwoHour.Checked)
            {
                {
                    if (_Seconds == 7200)
                    {
                        btnFinish.PerformClick();
                    }
                }
            }
        }
        public void LoadRoomInfo(int roomid)
        {
            ucRoomCardInfo1._LoadData(roomid);
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void ucReserveRoom_Load(object sender, EventArgs e)
        {
            btnShowOrderDetails.Visible = false;
            rdoneHour.Checked = true;
            LoadActiveReservation();
        }

        private void gbReservebox_Enter(object sender, EventArgs e)
        {

        }
        private void btnStart_Click(object sender, EventArgs e)
        {
            if (!rdoneHour.Checked && !rdTwoHour.Checked && !rdOpen.Checked)
            {
                MessageBox.Show("Choose Time First Before Start");
                return;
            }
            if (btnStart.Text == "Start")
            {
                StartReservation();
                ucRoomCardInfo1.Statuslb.Text = clsRooms.enRoomStatus.Reserved.ToString();
                btnStart.Text = "Stop";
                timer1.Start();
            }
            else
            {
                btnStart.Text = "Start";
                timer1.Stop();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            _Seconds++;
            TimeSpan time = TimeSpan.FromSeconds(_Seconds);
            string str = time.ToString(@"hh\:mm\:ss");
            lbTime.Text = str;
            lbTime.Refresh();
            TimeOfRoom();
        }

        private void btnFinish_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            FinishReservation();
            ucRoomCardInfo1.Statuslb.Text = clsRooms.enRoomStatus.OpenToReserve.ToString();
            double totalfees = clsOrders.GetTotalPriceOfOrder(_OrderID);
            RaiseOnCompleteRoom(ucRoomCardInfo1.SelectedRoom.RoomNumber,lbTime.Text, ucRoomCardInfo1.SelectedRoom.RoomHourPrice, totalfees);
            btnStart.Text = "Start";
            lbTime.Text = "00:00:00";
            _Seconds = 0;
            btnShowOrderDetails.Visible = true;
        }
        private void LoadActiveReservation()
        {
            if (ucRoomCardInfo1.SelectedRoom==null)
            {
                return;
            }
                Order = clsOrders.FindByRoomID(ucRoomCardInfo1.RoomID);
            if (Order == null)
            {
                return;
            }
                _OrderID =Order.OrderID;
                ucRoomCardInfo1.SelectedRoom.RoomStatus=clsRooms.enRoomStatus.Reserved;
                if (!ucRoomCardInfo1.SelectedRoom.Save())
                {
                    return;
                }
                ucRoomCardInfo1.Statuslb.Text = clsRooms.enRoomStatus.Reserved.ToString();
                _Seconds = (int)(DateTime.Now - Order.StartTime).TotalSeconds;
                TimeSpan time = TimeSpan.FromSeconds(_Seconds);
                lbTime.Text = time.ToString(@"hh\:mm\:ss");
                lbTime.Refresh(); timer1.Start();
                btnStart.Text = "Stop";
        }

        private void ucRoomCardInfo1_Load(object sender, EventArgs e)
        {

        }

        private void btnShowOrderDetails_Click(object sender, EventArgs e)
        {
            int orderid = _OrderID;
            FrmShowLastOrderDetails frm = new FrmShowLastOrderDetails(orderid);
            frm.ShowDialog();
            btnShowOrderDetails.Visible= false;
        }
    }
}
