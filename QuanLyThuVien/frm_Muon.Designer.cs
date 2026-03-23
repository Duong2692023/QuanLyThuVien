using System;

namespace QuanLyThuVien
{
    partial class form_Muon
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
            this.btn_listbook = new System.Windows.Forms.Button();
            this.grp_Muon1 = new System.Windows.Forms.GroupBox();
            this.txt_Muon = new System.Windows.Forms.Label();
            this.btn_Muon = new System.Windows.Forms.Button();
            this.btn_Tra = new System.Windows.Forms.Button();
            this.btn_user = new System.Windows.Forms.Button();
            this.btn_Help = new System.Windows.Forms.Button();
            this.grp_Muon3 = new System.Windows.Forms.GroupBox();
            this.grp_Muon2 = new System.Windows.Forms.GroupBox();
            this.dgv_Muon = new System.Windows.Forms.DataGridView();
            this.txt_infoMuon = new System.Windows.Forms.Label();
            this.txt_IDMuon = new System.Windows.Forms.Label();
            this.txt_ID = new System.Windows.Forms.Label();
            this.txt_NgayMuon = new System.Windows.Forms.Label();
            this.txtb_IDMuon = new System.Windows.Forms.TextBox();
            this.txtb_ID = new System.Windows.Forms.TextBox();
            this.cbo_ID = new System.Windows.Forms.ComboBox();
            this.dtp_NgayMuon = new System.Windows.Forms.DateTimePicker();
            this.btn_Mn = new System.Windows.Forms.Button();
            this.btn_edit = new System.Windows.Forms.Button();
            this.btn_delete = new System.Windows.Forms.Button();
            this.btn_new = new System.Windows.Forms.Button();
            this.txt_search = new System.Windows.Forms.Label();
            this.txtb_search = new System.Windows.Forms.TextBox();
            this.btn_search = new System.Windows.Forms.Button();
            this.grp_Muon1.SuspendLayout();
            this.grp_Muon3.SuspendLayout();
            this.grp_Muon2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Muon)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_listbook
            // 
            this.btn_listbook.BackColor = System.Drawing.Color.DarkSalmon;
            this.btn_listbook.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btn_listbook.Location = new System.Drawing.Point(26, 1);
            this.btn_listbook.Name = "btn_listbook";
            this.btn_listbook.Size = new System.Drawing.Size(119, 24);
            this.btn_listbook.TabIndex = 5;
            this.btn_listbook.Text = "Danh Mục Sách";
            this.btn_listbook.UseVisualStyleBackColor = false;
            this.btn_listbook.Click += new System.EventHandler(this.btn_listbook_Click);
            // 
            // grp_Muon1
            // 
            this.grp_Muon1.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.grp_Muon1.Controls.Add(this.dgv_Muon);
            this.grp_Muon1.Controls.Add(this.grp_Muon2);
            this.grp_Muon1.Controls.Add(this.grp_Muon3);
            this.grp_Muon1.Location = new System.Drawing.Point(-1, 93);
            this.grp_Muon1.Name = "grp_Muon1";
            this.grp_Muon1.Size = new System.Drawing.Size(1120, 448);
            this.grp_Muon1.TabIndex = 6;
            this.grp_Muon1.TabStop = false;
            // 
            // txt_Muon
            // 
            this.txt_Muon.AutoSize = true;
            this.txt_Muon.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, ((System.Drawing.FontStyle)(((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) 
                | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txt_Muon.ForeColor = System.Drawing.Color.Red;
            this.txt_Muon.Location = new System.Drawing.Point(433, 44);
            this.txt_Muon.Name = "txt_Muon";
            this.txt_Muon.Size = new System.Drawing.Size(255, 26);
            this.txt_Muon.TabIndex = 7;
            this.txt_Muon.Text = "Danh Sách Mượn Sách";
            // 
            // btn_Muon
            // 
            this.btn_Muon.BackColor = System.Drawing.Color.LawnGreen;
            this.btn_Muon.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btn_Muon.Location = new System.Drawing.Point(161, 1);
            this.btn_Muon.Name = "btn_Muon";
            this.btn_Muon.Size = new System.Drawing.Size(128, 24);
            this.btn_Muon.TabIndex = 8;
            this.btn_Muon.Text = "Danh sách mượn";
            this.btn_Muon.UseVisualStyleBackColor = false;
            // 
            // btn_Tra
            // 
            this.btn_Tra.BackColor = System.Drawing.Color.Aquamarine;
            this.btn_Tra.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btn_Tra.Location = new System.Drawing.Point(306, 1);
            this.btn_Tra.Name = "btn_Tra";
            this.btn_Tra.Size = new System.Drawing.Size(113, 24);
            this.btn_Tra.TabIndex = 9;
            this.btn_Tra.Text = "Danh sách Trả";
            this.btn_Tra.UseVisualStyleBackColor = false;
            // 
            // btn_user
            // 
            this.btn_user.BackColor = System.Drawing.Color.Khaki;
            this.btn_user.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btn_user.Location = new System.Drawing.Point(438, 1);
            this.btn_user.Name = "btn_user";
            this.btn_user.Size = new System.Drawing.Size(90, 24);
            this.btn_user.TabIndex = 10;
            this.btn_user.Text = "Độc Giả";
            this.btn_user.UseVisualStyleBackColor = false;
            // 
            // btn_Help
            // 
            this.btn_Help.BackColor = System.Drawing.Color.OrangeRed;
            this.btn_Help.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btn_Help.Location = new System.Drawing.Point(547, 1);
            this.btn_Help.Name = "btn_Help";
            this.btn_Help.Size = new System.Drawing.Size(75, 24);
            this.btn_Help.TabIndex = 11;
            this.btn_Help.Text = "Help";
            this.btn_Help.UseVisualStyleBackColor = false;
            // 
            // grp_Muon3
            // 
            this.grp_Muon3.BackColor = System.Drawing.SystemColors.Control;
            this.grp_Muon3.Controls.Add(this.btn_search);
            this.grp_Muon3.Controls.Add(this.txtb_search);
            this.grp_Muon3.Controls.Add(this.txt_search);
            this.grp_Muon3.Location = new System.Drawing.Point(600, 9);
            this.grp_Muon3.Name = "grp_Muon3";
            this.grp_Muon3.Size = new System.Drawing.Size(306, 100);
            this.grp_Muon3.TabIndex = 0;
            this.grp_Muon3.TabStop = false;
            this.grp_Muon3.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // grp_Muon2
            // 
            this.grp_Muon2.BackColor = System.Drawing.SystemColors.Control;
            this.grp_Muon2.Controls.Add(this.btn_edit);
            this.grp_Muon2.Controls.Add(this.btn_new);
            this.grp_Muon2.Controls.Add(this.btn_delete);
            this.grp_Muon2.Controls.Add(this.btn_Mn);
            this.grp_Muon2.Controls.Add(this.dtp_NgayMuon);
            this.grp_Muon2.Controls.Add(this.cbo_ID);
            this.grp_Muon2.Controls.Add(this.txtb_ID);
            this.grp_Muon2.Controls.Add(this.txtb_IDMuon);
            this.grp_Muon2.Controls.Add(this.txt_NgayMuon);
            this.grp_Muon2.Controls.Add(this.txt_ID);
            this.grp_Muon2.Controls.Add(this.txt_IDMuon);
            this.grp_Muon2.Controls.Add(this.txt_infoMuon);
            this.grp_Muon2.Location = new System.Drawing.Point(36, 49);
            this.grp_Muon2.Name = "grp_Muon2";
            this.grp_Muon2.Size = new System.Drawing.Size(287, 314);
            this.grp_Muon2.TabIndex = 0;
            this.grp_Muon2.TabStop = false;
            // 
            // dgv_Muon
            // 
            this.dgv_Muon.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgv_Muon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Muon.Location = new System.Drawing.Point(377, 115);
            this.dgv_Muon.Name = "dgv_Muon";
            this.dgv_Muon.Size = new System.Drawing.Size(718, 301);
            this.dgv_Muon.TabIndex = 1;
            // 
            // txt_infoMuon
            // 
            this.txt_infoMuon.AutoSize = true;
            this.txt_infoMuon.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)(((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) 
                | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txt_infoMuon.ForeColor = System.Drawing.Color.Red;
            this.txt_infoMuon.Location = new System.Drawing.Point(51, 16);
            this.txt_infoMuon.Name = "txt_infoMuon";
            this.txt_infoMuon.Size = new System.Drawing.Size(179, 20);
            this.txt_infoMuon.TabIndex = 7;
            this.txt_infoMuon.Text = "Thông tin Mượn Sách";
            this.txt_infoMuon.Click += new System.EventHandler(this.label1_Click);
            // 
            // txt_IDMuon
            // 
            this.txt_IDMuon.AutoSize = true;
            this.txt_IDMuon.Location = new System.Drawing.Point(20, 63);
            this.txt_IDMuon.Name = "txt_IDMuon";
            this.txt_IDMuon.Size = new System.Drawing.Size(80, 13);
            this.txt_IDMuon.TabIndex = 8;
            this.txt_IDMuon.Text = "Số Phiếu Mượn";
            // 
            // txt_ID
            // 
            this.txt_ID.AutoSize = true;
            this.txt_ID.Location = new System.Drawing.Point(20, 106);
            this.txt_ID.Name = "txt_ID";
            this.txt_ID.Size = new System.Drawing.Size(80, 13);
            this.txt_ID.TabIndex = 8;
            this.txt_ID.Text = "Mã Số Độc Giả";
            // 
            // txt_NgayMuon
            // 
            this.txt_NgayMuon.AutoSize = true;
            this.txt_NgayMuon.Location = new System.Drawing.Point(20, 202);
            this.txt_NgayMuon.Name = "txt_NgayMuon";
            this.txt_NgayMuon.Size = new System.Drawing.Size(62, 13);
            this.txt_NgayMuon.TabIndex = 8;
            this.txt_NgayMuon.Text = "Ngày Mượn";
            // 
            // txtb_IDMuon
            // 
            this.txtb_IDMuon.Location = new System.Drawing.Point(106, 60);
            this.txtb_IDMuon.Name = "txtb_IDMuon";
            this.txtb_IDMuon.Size = new System.Drawing.Size(163, 20);
            this.txtb_IDMuon.TabIndex = 9;
            this.txtb_IDMuon.TextChanged += new System.EventHandler(this.txtb_IDMuon_TextChanged);
            // 
            // txtb_ID
            // 
            this.txtb_ID.Location = new System.Drawing.Point(106, 150);
            this.txtb_ID.Name = "txtb_ID";
            this.txtb_ID.Size = new System.Drawing.Size(163, 20);
            this.txtb_ID.TabIndex = 9;
            // 
            // cbo_ID
            // 
            this.cbo_ID.FormattingEnabled = true;
            this.cbo_ID.Location = new System.Drawing.Point(106, 103);
            this.cbo_ID.Name = "cbo_ID";
            this.cbo_ID.Size = new System.Drawing.Size(163, 21);
            this.cbo_ID.TabIndex = 10;
            // 
            // dtp_NgayMuon
            // 
            this.dtp_NgayMuon.Location = new System.Drawing.Point(106, 196);
            this.dtp_NgayMuon.Name = "dtp_NgayMuon";
            this.dtp_NgayMuon.Size = new System.Drawing.Size(163, 20);
            this.dtp_NgayMuon.TabIndex = 11;
            // 
            // btn_Mn
            // 
            this.btn_Mn.BackColor = System.Drawing.Color.Aqua;
            this.btn_Mn.Location = new System.Drawing.Point(55, 233);
            this.btn_Mn.Name = "btn_Mn";
            this.btn_Mn.Size = new System.Drawing.Size(68, 33);
            this.btn_Mn.TabIndex = 12;
            this.btn_Mn.Text = "Mượn";
            this.btn_Mn.UseVisualStyleBackColor = false;
            // 
            // btn_edit
            // 
            this.btn_edit.BackColor = System.Drawing.Color.Khaki;
            this.btn_edit.Location = new System.Drawing.Point(162, 233);
            this.btn_edit.Name = "btn_edit";
            this.btn_edit.Size = new System.Drawing.Size(68, 33);
            this.btn_edit.TabIndex = 12;
            this.btn_edit.Text = "Sửa";
            this.btn_edit.UseVisualStyleBackColor = false;
            // 
            // btn_delete
            // 
            this.btn_delete.BackColor = System.Drawing.Color.Tomato;
            this.btn_delete.Location = new System.Drawing.Point(55, 272);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Size = new System.Drawing.Size(68, 33);
            this.btn_delete.TabIndex = 12;
            this.btn_delete.Text = "Xóa";
            this.btn_delete.UseVisualStyleBackColor = false;
            // 
            // btn_new
            // 
            this.btn_new.BackColor = System.Drawing.Color.LightGreen;
            this.btn_new.Location = new System.Drawing.Point(162, 272);
            this.btn_new.Name = "btn_new";
            this.btn_new.Size = new System.Drawing.Size(68, 33);
            this.btn_new.TabIndex = 12;
            this.btn_new.Text = "Làm mới";
            this.btn_new.UseVisualStyleBackColor = false;
            // 
            // txt_search
            // 
            this.txt_search.AutoSize = true;
            this.txt_search.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)(((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) 
                | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txt_search.ForeColor = System.Drawing.Color.Red;
            this.txt_search.Location = new System.Drawing.Point(77, 7);
            this.txt_search.Name = "txt_search";
            this.txt_search.Size = new System.Drawing.Size(165, 20);
            this.txt_search.TabIndex = 7;
            this.txt_search.Text = "Tìm Kiếm Thông Tin";
            this.txt_search.Click += new System.EventHandler(this.label1_Click);
            // 
            // txtb_search
            // 
            this.txtb_search.Location = new System.Drawing.Point(97, 55);
            this.txtb_search.Name = "txtb_search";
            this.txtb_search.Size = new System.Drawing.Size(194, 20);
            this.txtb_search.TabIndex = 8;
            // 
            // btn_search
            // 
            this.btn_search.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btn_search.Location = new System.Drawing.Point(6, 43);
            this.btn_search.Name = "btn_search";
            this.btn_search.Size = new System.Drawing.Size(85, 48);
            this.btn_search.TabIndex = 9;
            this.btn_search.Text = "Tìm Kiếm";
            this.btn_search.UseVisualStyleBackColor = true;
            // 
            // form_Muon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1120, 540);
            this.Controls.Add(this.btn_Help);
            this.Controls.Add(this.btn_user);
            this.Controls.Add(this.btn_Tra);
            this.Controls.Add(this.btn_Muon);
            this.Controls.Add(this.txt_Muon);
            this.Controls.Add(this.grp_Muon1);
            this.Controls.Add(this.btn_listbook);
            this.Name = "form_Muon";
            this.Text = "Danh Sách Mượn";
            this.grp_Muon1.ResumeLayout(false);
            this.grp_Muon3.ResumeLayout(false);
            this.grp_Muon3.PerformLayout();
            this.grp_Muon2.ResumeLayout(false);
            this.grp_Muon2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Muon)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void btn_listbook_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private System.Windows.Forms.Button btn_listbook;
        private System.Windows.Forms.GroupBox grp_Muon1;
        private System.Windows.Forms.Label txt_Muon;
        private System.Windows.Forms.Button btn_Muon;
        private System.Windows.Forms.Button btn_Tra;
        private System.Windows.Forms.Button btn_user;
        private System.Windows.Forms.Button btn_Help;
        private System.Windows.Forms.DataGridView dgv_Muon;
        private System.Windows.Forms.GroupBox grp_Muon2;
        private System.Windows.Forms.GroupBox grp_Muon3;
        private System.Windows.Forms.Label txt_infoMuon;
        private System.Windows.Forms.Button btn_edit;
        private System.Windows.Forms.Button btn_new;
        private System.Windows.Forms.Button btn_delete;
        private System.Windows.Forms.Button btn_Mn;
        private System.Windows.Forms.DateTimePicker dtp_NgayMuon;
        private System.Windows.Forms.ComboBox cbo_ID;
        private System.Windows.Forms.TextBox txtb_ID;
        private System.Windows.Forms.TextBox txtb_IDMuon;
        private System.Windows.Forms.Label txt_NgayMuon;
        private System.Windows.Forms.Label txt_ID;
        private System.Windows.Forms.Label txt_IDMuon;
        private System.Windows.Forms.TextBox txtb_search;
        private System.Windows.Forms.Label txt_search;
        private System.Windows.Forms.Button btn_search;
    }
}