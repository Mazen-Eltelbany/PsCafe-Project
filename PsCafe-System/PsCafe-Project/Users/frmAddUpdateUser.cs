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
    public partial class frmAddUpdateUser : Form
    {
        private enum enMode { Add=0, Update=1 }
        private enMode _Mode;
        private int _UserId;
        private clsUsers _User;
        public frmAddUpdateUser()
        {
            InitializeComponent();
            _Mode=enMode.Add;
        }
        public frmAddUpdateUser(int UserID)
        {
            InitializeComponent();
            this._UserId = UserID;
            _Mode = enMode.Update;
        }


        private void frmAddUpdateUser_Load(object sender, EventArgs e)
        {
            if (_Mode == enMode.Add) 
            {
                lbMain.Text = "Add New User";
                gbuserdetails.Text = "Add User";
                _User=new clsUsers();
            }
            else
            {
                lbMain.Text = "Update User";
                txtUserName.Text=
                gbuserdetails.Text = "Update User";
                _LoadData();
            }
            
        }
        private void _LoadData()
        {
            _User = clsUsers.FindByID(this._UserId);
            if (_User == null) 
            {
                MessageBox.Show("No User with ID = " + _User.UserID, "User Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
                return;
            }
            txtUserName.Text=_User.UserName;
            txtPassword.Text=_User.Password;
            cbPrivilege.SelectedItem = _User.Privalege == clsUsers.enPrivalege.User ? "User" : "Admin";
        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _User.UserName= txtUserName.Text;
            _User.Password= txtPassword.Text;
            _User.Privalege = cbPrivilege.SelectedIndex==0?clsUsers.enPrivalege.Admin:clsUsers.enPrivalege.User;
            _User.IsActive = true;
            if (_User.Save())
            {
                _Mode = enMode.Update;
                lbMain.Text = "Update User";
                this.Text = "Update User";
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtUserName, "Username cannot be blank");
                return;
            }
            else
            {
                errorProvider1.SetError(txtUserName, null);
            }
            ;
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPassword, "Password cannot be blank");
                return;
            }
            else
            {
                errorProvider1.SetError(txtPassword, null);
            }
            ;
        }

        private void textBox1_Validating(object sender, CancelEventArgs e)
        {
            if (txtPassword.Text != txtConfirmPass.Text)
            {
                e.Cancel= true;
                errorProvider1.SetError(txtConfirmPass, "Password Must Match");
            }
            else
            {
                errorProvider1.SetError(txtConfirmPass, null);
            }
        }
    }
}
