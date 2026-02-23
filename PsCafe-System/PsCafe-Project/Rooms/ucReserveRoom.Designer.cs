namespace PsCafe_Project.Rooms
{
    partial class ucReserveRoom
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.gbReservebox = new System.Windows.Forms.GroupBox();
            this.btnFinish = new System.Windows.Forms.Button();
            this.lbTime = new System.Windows.Forms.Label();
            this.rdTwoHour = new System.Windows.Forms.RadioButton();
            this.rdOpen = new System.Windows.Forms.RadioButton();
            this.rdoneHour = new System.Windows.Forms.RadioButton();
            this.btnStart = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.ucRoomCardInfo1 = new PsCafe_Project.ucRoomCardInfo();
            this.btnShowOrderDetails = new System.Windows.Forms.Button();
            this.gbReservebox.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbReservebox
            // 
            this.gbReservebox.Controls.Add(this.btnShowOrderDetails);
            this.gbReservebox.Controls.Add(this.btnFinish);
            this.gbReservebox.Controls.Add(this.lbTime);
            this.gbReservebox.Controls.Add(this.rdTwoHour);
            this.gbReservebox.Controls.Add(this.rdOpen);
            this.gbReservebox.Controls.Add(this.rdoneHour);
            this.gbReservebox.Controls.Add(this.btnStart);
            this.gbReservebox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbReservebox.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.gbReservebox.Location = new System.Drawing.Point(21, 406);
            this.gbReservebox.Name = "gbReservebox";
            this.gbReservebox.Size = new System.Drawing.Size(600, 107);
            this.gbReservebox.TabIndex = 3;
            this.gbReservebox.TabStop = false;
            this.gbReservebox.Text = "Reservation Info";
            // 
            // btnFinish
            // 
            this.btnFinish.Location = new System.Drawing.Point(363, 62);
            this.btnFinish.Name = "btnFinish";
            this.btnFinish.Size = new System.Drawing.Size(97, 39);
            this.btnFinish.TabIndex = 5;
            this.btnFinish.Text = "Finish";
            this.btnFinish.UseVisualStyleBackColor = true;
            this.btnFinish.Click += new System.EventHandler(this.btnFinish_Click);
            // 
            // lbTime
            // 
            this.lbTime.AutoSize = true;
            this.lbTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTime.Location = new System.Drawing.Point(157, 27);
            this.lbTime.Name = "lbTime";
            this.lbTime.Size = new System.Drawing.Size(174, 46);
            this.lbTime.TabIndex = 4;
            this.lbTime.Text = "00:00:00";
            // 
            // rdTwoHour
            // 
            this.rdTwoHour.AutoSize = true;
            this.rdTwoHour.Location = new System.Drawing.Point(30, 46);
            this.rdTwoHour.Name = "rdTwoHour";
            this.rdTwoHour.Size = new System.Drawing.Size(81, 24);
            this.rdTwoHour.TabIndex = 3;
            this.rdTwoHour.TabStop = true;
            this.rdTwoHour.Text = "2 Hour";
            this.rdTwoHour.UseVisualStyleBackColor = true;
            // 
            // rdOpen
            // 
            this.rdOpen.AutoSize = true;
            this.rdOpen.Location = new System.Drawing.Point(30, 76);
            this.rdOpen.Name = "rdOpen";
            this.rdOpen.Size = new System.Drawing.Size(70, 24);
            this.rdOpen.TabIndex = 3;
            this.rdOpen.TabStop = true;
            this.rdOpen.Text = "Open";
            this.rdOpen.UseVisualStyleBackColor = true;
            // 
            // rdoneHour
            // 
            this.rdoneHour.AutoSize = true;
            this.rdoneHour.Location = new System.Drawing.Point(30, 17);
            this.rdoneHour.Name = "rdoneHour";
            this.rdoneHour.Size = new System.Drawing.Size(81, 24);
            this.rdoneHour.TabIndex = 2;
            this.rdoneHour.TabStop = true;
            this.rdoneHour.Text = "1 Hour";
            this.rdoneHour.UseVisualStyleBackColor = true;
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(363, 17);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(97, 39);
            this.btnStart.TabIndex = 0;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // ucRoomCardInfo1
            // 
            this.ucRoomCardInfo1.Location = new System.Drawing.Point(21, 3);
            this.ucRoomCardInfo1.Name = "ucRoomCardInfo1";
            this.ucRoomCardInfo1.SelectedRoom = null;
            this.ucRoomCardInfo1.Size = new System.Drawing.Size(701, 397);
            this.ucRoomCardInfo1.TabIndex = 2;
            this.ucRoomCardInfo1.Load += new System.EventHandler(this.ucRoomCardInfo1_Load);
            // 
            // btnShowOrderDetails
            // 
            this.btnShowOrderDetails.Location = new System.Drawing.Point(475, 30);
            this.btnShowOrderDetails.Name = "btnShowOrderDetails";
            this.btnShowOrderDetails.Size = new System.Drawing.Size(119, 56);
            this.btnShowOrderDetails.TabIndex = 6;
            this.btnShowOrderDetails.Text = "Show Order Details";
            this.btnShowOrderDetails.UseVisualStyleBackColor = true;
            this.btnShowOrderDetails.Click += new System.EventHandler(this.btnShowOrderDetails_Click);
            // 
            // ucReserveRoom
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gbReservebox);
            this.Controls.Add(this.ucRoomCardInfo1);
            this.Name = "ucReserveRoom";
            this.Size = new System.Drawing.Size(855, 522);
            this.Load += new System.EventHandler(this.ucReserveRoom_Load);
            this.gbReservebox.ResumeLayout(false);
            this.gbReservebox.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbReservebox;
        private System.Windows.Forms.Label lbTime;
        private System.Windows.Forms.RadioButton rdTwoHour;
        private System.Windows.Forms.RadioButton rdOpen;
        private System.Windows.Forms.RadioButton rdoneHour;
        private System.Windows.Forms.Button btnStart;
        private ucRoomCardInfo ucRoomCardInfo1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Button btnFinish;
        private System.Windows.Forms.Button btnShowOrderDetails;
    }
}
