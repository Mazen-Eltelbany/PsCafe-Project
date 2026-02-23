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
    public partial class frmUserChangePass : Form
    {
        private int _UserID;
        private clsUsers _User;
        public frmUserChangePass(int userid)
        {
            InitializeComponent();
            _UserID = userid;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void _ResetDefualtValues()
        {
            txtCurrentPass.Text = "";
            txtNewPass.Text = "";
            txtConfirmPass.Text = "";
            txtCurrentPass  .Focus();
        }
        private void frmUserChangePass_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();
            _User = clsUsers.FindByID(_UserID);
            if (_User == null)
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("Could not Find User with id = " + _UserID,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();

                return;

            }
            ucUserInfo1.LoadUserInfo(_UserID);
        }

        private void txtCurrentPass_Validating(object sender, CancelEventArgs e)
        {

            if (string.IsNullOrEmpty(txtCurrentPass.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtCurrentPass, "Current Password cannot be blank");
                return;
            }
            else
            {
                errorProvider1.SetError(txtCurrentPass, null);
            }
            ;

            if (_User.Password != txtCurrentPass.Text.Trim())
            {
                e.Cancel = true;
                errorProvider1.SetError(txtCurrentPass, "Current password is wrong!");
                return;
            }
            else
            {
                errorProvider1.SetError(txtCurrentPass, null);
            }
            ;
        }

        private void txtNewPass_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtNewPass.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNewPass, "New Password cannot be blank");
            }
            else
            {
                errorProvider1.SetError(txtNewPass, null);
            }
            ;
        }

        private void txtConfirmPass_Validating(object sender, CancelEventArgs e)
        {
            if (txtConfirmPass.Text.Trim() != txtNewPass.Text.Trim())
            {
                e.Cancel = true;
                errorProvider1.SetError(txtConfirmPass, "Password Confirmation does not match New Password!");
            }
            else
            {
                errorProvider1.SetError(txtConfirmPass, null);
            }
            ;
        }
    }
}
