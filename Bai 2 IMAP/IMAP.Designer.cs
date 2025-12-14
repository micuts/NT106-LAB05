namespace Bai_2_IMAP
{
    partial class IMAP
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lb_mail = new Label();
            lb_pass = new Label();
            txt_password = new TextBox();
            txt_email = new TextBox();
            btn_login = new Button();
            lb_total = new Label();
            lb_recent = new Label();
            lb_show_total = new Label();
            lb_show_recent = new Label();
            cb_show_pass = new CheckBox();
            dataGridView1 = new DataGridView();
            panel1 = new Panel();
            lblrecent = new Label();
            lbltotal = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lb_mail
            // 
            lb_mail.AutoSize = true;
            lb_mail.Location = new Point(66, 36);
            lb_mail.Margin = new Padding(4, 0, 4, 0);
            lb_mail.Name = "lb_mail";
            lb_mail.Size = new Size(76, 32);
            lb_mail.TabIndex = 0;
            lb_mail.Text = "Email:";
            lb_mail.Click += lb_mail_Click;
            // 
            // lb_pass
            // 
            lb_pass.AutoSize = true;
            lb_pass.Location = new Point(35, 96);
            lb_pass.Margin = new Padding(4, 0, 4, 0);
            lb_pass.Name = "lb_pass";
            lb_pass.Size = new Size(116, 32);
            lb_pass.TabIndex = 1;
            lb_pass.Text = "Password:";
            // 
            // txt_password
            // 
            txt_password.Location = new Point(159, 89);
            txt_password.Margin = new Padding(4);
            txt_password.Name = "txt_password";
            txt_password.PasswordChar = '*';
            txt_password.Size = new Size(385, 39);
            txt_password.TabIndex = 2;
            // 
            // txt_email
            // 
            txt_email.Location = new Point(159, 29);
            txt_email.Margin = new Padding(4);
            txt_email.Name = "txt_email";
            txt_email.Size = new Size(385, 39);
            txt_email.TabIndex = 3;
            // 
            // btn_login
            // 
            btn_login.Location = new Point(825, 19);
            btn_login.Margin = new Padding(4);
            btn_login.Name = "btn_login";
            btn_login.Size = new Size(191, 58);
            btn_login.TabIndex = 4;
            btn_login.Text = "Login";
            btn_login.UseVisualStyleBackColor = true;
            btn_login.Click += btn_login_Click;
            // 
            // lb_total
            // 
            lb_total.AutoSize = true;
            lb_total.Location = new Point(121, 176);
            lb_total.Margin = new Padding(4, 0, 4, 0);
            lb_total.Name = "lb_total";
            lb_total.Size = new Size(70, 32);
            lb_total.TabIndex = 5;
            lb_total.Text = "Total:";
            // 
            // lb_recent
            // 
            lb_recent.AutoSize = true;
            lb_recent.Location = new Point(340, 176);
            lb_recent.Margin = new Padding(4, 0, 4, 0);
            lb_recent.Name = "lb_recent";
            lb_recent.Size = new Size(91, 32);
            lb_recent.TabIndex = 6;
            lb_recent.Text = "Recent:";
            // 
            // lb_show_total
            // 
            lb_show_total.AutoSize = true;
            lb_show_total.Location = new Point(135, 200);
            lb_show_total.Margin = new Padding(4, 0, 4, 0);
            lb_show_total.Name = "lb_show_total";
            lb_show_total.Size = new Size(0, 32);
            lb_show_total.TabIndex = 8;
            // 
            // lb_show_recent
            // 
            lb_show_recent.AutoSize = true;
            lb_show_recent.Location = new Point(395, 200);
            lb_show_recent.Margin = new Padding(4, 0, 4, 0);
            lb_show_recent.Name = "lb_show_recent";
            lb_show_recent.Size = new Size(0, 32);
            lb_show_recent.TabIndex = 9;
            // 
            // cb_show_pass
            // 
            cb_show_pass.AutoSize = true;
            cb_show_pass.Location = new Point(567, 105);
            cb_show_pass.Margin = new Padding(4);
            cb_show_pass.Name = "cb_show_pass";
            cb_show_pass.Size = new Size(210, 36);
            cb_show_pass.TabIndex = 10;
            cb_show_pass.Text = "Show password";
            cb_show_pass.UseVisualStyleBackColor = true;
            cb_show_pass.CheckedChanged += cb_show_pass_CheckedChanged;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(29, 293);
            dataGridView1.Margin = new Padding(4);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.RowTemplate.Height = 33;
            dataGridView1.Size = new Size(1040, 288);
            dataGridView1.TabIndex = 15;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // panel1
            // 
            panel1.Controls.Add(lblrecent);
            panel1.Controls.Add(lbltotal);
            panel1.Controls.Add(cb_show_pass);
            panel1.Controls.Add(txt_email);
            panel1.Controls.Add(lb_mail);
            panel1.Controls.Add(lb_pass);
            panel1.Controls.Add(txt_password);
            panel1.Controls.Add(lb_total);
            panel1.Controls.Add(lb_recent);
            panel1.Controls.Add(btn_login);
            panel1.Location = new Point(29, 32);
            panel1.Name = "panel1";
            panel1.Size = new Size(1040, 220);
            panel1.TabIndex = 16;
            // 
            // lblrecent
            // 
            lblrecent.AutoSize = true;
            lblrecent.Location = new Point(438, 176);
            lblrecent.Name = "lblrecent";
            lblrecent.Size = new Size(0, 32);
            lblrecent.TabIndex = 12;
            lblrecent.Click += lblrecent_Click;
            // 
            // lbltotal
            // 
            lbltotal.AutoSize = true;
            lbltotal.Location = new Point(198, 176);
            lbltotal.Name = "lbltotal";
            lbltotal.Size = new Size(0, 32);
            lbltotal.TabIndex = 11;
            lbltotal.Click += lbltotal_Click;
            // 
            // IMAP
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1103, 616);
            Controls.Add(dataGridView1);
            Controls.Add(lb_show_recent);
            Controls.Add(lb_show_total);
            Controls.Add(panel1);
            Margin = new Padding(4);
            Name = "IMAP";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lb_mail;
        private Label lb_pass;
        private TextBox txt_password;
        private TextBox txt_email;
        private Button btn_login;
        private Label lb_total;
        private Label lb_recent;
        private Label lb_show_total;
        private Label lb_show_recent;
        private CheckBox cb_show_pass;
        private DataGridView dataGridView1;
        private Panel panel1;
        private Label lblrecent;
        private Label lbltotal;
    }
}