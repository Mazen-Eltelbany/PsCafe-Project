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
using Microsoft.Win32;
namespace PsCafe_Project
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }
        private void AddToRegistery(string username,string password,bool rememberme)
        {
            string path = @"HKEY_CURRENT_USER\SOFTWARE\PSCafe";
            string UserName = "UserName";
            string Password = "Password";
            string RM = "RememberMe";
            string valueusername = username;
            string valuepassword = password;
            try
            {
                Registry.SetValue(path, UserName, valueusername);
                Registry.SetValue(path, Password, valuepassword);
                Registry.SetValue(path, RM, rememberme?1:0,RegistryValueKind.DWord);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        private bool ReadFromRegisteryRememberMe()
        {
            string path = @"HKEY_CURRENT_USER\SOFTWARE\PSCafe";
            string Rememberme = "RememberMe";
            bool value = false;

            try
            {
                value=(int)Registry.GetValue(path,Rememberme,0)==1?true:false;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return value;
        }
        private string ReadFromRegisteryData(string data)
        {
            string path = @"HKEY_CURRENT_USER\SOFTWARE\PSCafe";
            string value = "";
            try
            {
                value=Registry.GetValue(path,data,null)as string;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return value;
        }

        private void RemeberMe()
        {
            if (chbRM.Checked)
            {
                AddToRegistery(txtUserName.Text, txtPassword.Text, true);
            }
            else
            {
                AddToRegistery("","",false);
            }
        }
        private void Login()
        {
            string username=txtUserName.Text;
            string password=txtPassword.Text;
            clsUsers user=clsUsers.FindByUserNameAndPassword(username, password);
            if (user==null)
            {
                MessageBox.Show("Wrong Cardential,Enter Correct UserName/Password", "Wrong Cardential", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!user.IsActive)
            {
                MessageBox.Show("Your account is disabled, Contact the Admin");
                user=null;
                return;
            }
            clsGlobal.CurrentUser = user;
            RemeberMe();
            this.Hide();
            MainFrm frm=new MainFrm();
            frm.ShowDialog();
            this.Close();
        }
        private void frmLogin_Load(object sender, EventArgs e)
        {
            txtUserName.Text = ReadFromRegisteryData("UserName");
            txtPassword.Text=ReadFromRegisteryData("Password");
            chbRM.Checked = ReadFromRegisteryRememberMe();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Login();
        }
    }
}
