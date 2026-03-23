namespace QuanLyThuVien
{
    partial class frm_login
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txt_login = new System.Windows.Forms.Label();
            this.txtbox_name = new System.Windows.Forms.TextBox();
            this.txt_name = new System.Windows.Forms.Label();
            this.txt_MatKhau = new System.Windows.Forms.Label();
            this.txtbox_MatKhau = new System.Windows.Forms.TextBox();
            this.btn_login = new System.Windows.Forms.Button();
            this.btn_Huy = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txt_login
            // 
            this.txt_login.AutoSize = true;
            this.txt_login.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txt_login.Location = new System.Drawing.Point(147, 9);
            this.txt_login.Name = "txt_login";
            this.txt_login.Size = new System.Drawing.Size(112, 24);
            this.txt_login.TabIndex = 0;
            this.txt_login.Text = "Đăng nhập";
            // 
            // txtbox_name
            // 
            this.txtbox_name.Location = new System.Drawing.Point(123, 61);
            this.txtbox_name.Name = "txtbox_name";
            this.txtbox_name.Size = new System.Drawing.Size(237, 20);
            this.txtbox_name.TabIndex = 1;
            this.txtbox_name.TextChanged += new System.EventHandler(this.txtbox_name_TextChanged);
            // 
            // txt_name
            // 
            this.txt_name.AutoSize = true;
            this.txt_name.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txt_name.Location = new System.Drawing.Point(-1, 62);
            this.txt_name.Name = "txt_name";
            this.txt_name.Size = new System.Drawing.Size(118, 17);
            this.txt_name.TabIndex = 2;
            this.txt_name.Text = "Tên đăng nhập";
            // 
            // txt_MatKhau
            // 
            this.txt_MatKhau.AutoSize = true;
            this.txt_MatKhau.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txt_MatKhau.Location = new System.Drawing.Point(-1, 109);
            this.txt_MatKhau.Name = "txt_MatKhau";
            this.txt_MatKhau.Size = new System.Drawing.Size(76, 17);
            this.txt_MatKhau.TabIndex = 3;
            this.txt_MatKhau.Text = "Mật Khẩu";
            // 
            // txtbox_MatKhau
            // 
            this.txtbox_MatKhau.Location = new System.Drawing.Point(123, 109);
            this.txtbox_MatKhau.Name = "txtbox_MatKhau";
            this.txtbox_MatKhau.Size = new System.Drawing.Size(237, 20);
            this.txtbox_MatKhau.TabIndex = 4;
            // 
            // btn_login
            // 
            this.btn_login.Location = new System.Drawing.Point(123, 153);
            this.btn_login.Name = "btn_login";
            this.btn_login.Size = new System.Drawing.Size(104, 30);
            this.btn_login.TabIndex = 5;
            this.btn_login.Text = "Đăng nhập";
            this.btn_login.UseVisualStyleBackColor = true;
            // 
            // btn_Huy
            // 
            this.btn_Huy.Location = new System.Drawing.Point(256, 153);
            this.btn_Huy.Name = "btn_Huy";
            this.btn_Huy.Size = new System.Drawing.Size(104, 30);
            this.btn_Huy.TabIndex = 5;
            this.btn_Huy.Text = "Hủy";
            this.btn_Huy.UseVisualStyleBackColor = true;
            // 
            // frm_login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(406, 215);
            this.Controls.Add(this.btn_Huy);
            this.Controls.Add(this.btn_login);
            this.Controls.Add(this.txtbox_MatKhau);
            this.Controls.Add(this.txt_MatKhau);
            this.Controls.Add(this.txt_name);
            this.Controls.Add(this.txtbox_name);
            this.Controls.Add(this.txt_login);
            this.Name = "frm_login";
            this.Text = "frm_login";
            this.Load += new System.EventHandler(this.frm_login_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label txt_login;
        private System.Windows.Forms.TextBox txtbox_name;
        private System.Windows.Forms.Label txt_name;
        private System.Windows.Forms.Label txt_MatKhau;
        private System.Windows.Forms.TextBox txtbox_MatKhau;
        private System.Windows.Forms.Button btn_login;
        private System.Windows.Forms.Button btn_Huy;
    }
}

