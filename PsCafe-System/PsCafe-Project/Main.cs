using PsCafe_Bussiness;
using PsCafe_Project.Products;
using PsCafe_Project.Rooms;
using PsCafe_Project.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PsCafe_Project
{
    public partial class MainFrm : Form
    {
        public MainFrm()
        {
            InitializeComponent();
        }
        public static void SendEmail(string toemail, string subject, string body)
        {
            try
            {
                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential("mazeneltelbany383@gmail.com", "wlez eboa szca ytnh")
                };
                MailMessage mail = new MailMessage()
                {
                    From = new MailAddress("mazeneltelbany383@gmail.com"),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = false
                };
                mail.To.Add(toemail);
                smtp.Send(mail);
                MessageBox.Show("Email Sent Successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                MessageBox.Show("Email Sent Failed");
            }
        }
        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void signOutToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmLogin frm=new frmLogin();
            frm.ShowDialog();
            this.Close();
        }

        private void MainFrm_Load(object sender, EventArgs e)
        {
            if (DateTime.Today.Day == 1)
            {
                string body2 = "The Total Profit Last Month Is " + clsOrders.GetTotalProfitOfLastMonth() + "EGP";
                Thread t = new Thread(() => SendEmail(toemail: "mazeneltlbany@gmail.com",
                        subject: "Monthly Profit Report",
                         body:body2));
                t.IsBackground = true;
                t.Start();
            }
            if (clsGlobal.CurrentUser.Privalege == clsUsers.enPrivalege.User)
            {
                usersToolStripMenuItem.Visible = false;
                roomsToolStripMenuItem.Visible = false;
                ordersToolStripMenuItem.Visible = false;
                addProductToolStripMenuItem.Visible = false;
            }
            else
            {
                usersToolStripMenuItem.Visible = true;
                roomsToolStripMenuItem.Visible = true;
                ordersToolStripMenuItem.Visible = true;
            }
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUsers frm=new frmUsers();
            frm.ShowDialog();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUserChangePass frm = new frmUserChangePass(clsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private void reserveRoomToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReserveRoom frm=new frmReserveRoom();
            frm.Show();
        }

        private void productsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListProducts frm=new frmListProducts();
            frm.ShowDialog();
        }

        private void buyADrinkToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmBuyDrink frm=new frmBuyDrink();
            frm.ShowDialog();
        }

        private void ordersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListOrders frm=new frmListOrders();
            frm.ShowDialog();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void roomsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListRooms frm=new frmListRooms();
            frm.ShowDialog();
        }

        private void addProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateProduct frm=new frmAddUpdateProduct();
            frm.ShowDialog();
        }
    }
}
