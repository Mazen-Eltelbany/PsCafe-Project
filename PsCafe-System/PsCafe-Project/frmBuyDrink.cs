using PsCafe_Bussiness;
using PsCafe_Project.Rooms;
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
    public partial class frmBuyDrink : Form
    {
        public frmBuyDrink()
        {
            InitializeComponent();
            _LoadDrinks();
        }
        private void _LoadDrinks()
        {
            DataTable dt = clsProducts.GetAllProducts();
            int x = -7;
            int y = 49;
            //466, 458
            int roomWidth = 466;
            int roomHeight = 458;
            int maxWidth = this.ClientSize.Width;
            this.AutoScroll = true;
            foreach (DataRow row in dt.Rows)
            {
                int Productid = (int)row["ProductID"];
                ucDrinkCardInfo Drink =new ucDrinkCardInfo();
                Drink.LoadData(Productid);
                Drink.Size = new Size(roomWidth, roomHeight);
                Drink.Location = new Point(x, y);
                this.Controls.Add(Drink);

                x += roomWidth;

                if (x > maxWidth)
                {
                    x = 10;
                    y += roomHeight;
                }
            }
        }
        private void frmBuyDrink_Load(object sender, EventArgs e)
        {

        }
    }
}
