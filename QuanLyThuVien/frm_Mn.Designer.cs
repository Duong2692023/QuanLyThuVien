namespace QuanLyThuVien
{
    partial class frm_Mn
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
            this.grp_Mn1 = new System.Windows.Forms.GroupBox();
            this.btn_listbook = new System.Windows.Forms.Button();
            this.btn_Muon = new System.Windows.Forms.Button();
            this.btn_Tra = new System.Windows.Forms.Button();
            this.btn_user = new System.Windows.Forms.Button();
            this.btn_Help = new System.Windows.Forms.Button();
            this.txt_Mn = new System.Windows.Forms.Label();
            this.dgv_Mn = new System.Windows.Forms.DataGridView();
            this.grp_Mn2 = new System.Windows.Forms.GroupBox();
            this.txt_search1 = new System.Windows.Forms.Label();
            this.txt_infoMn = new System.Windows.Forms.Label();
            this.txt_IDMn = new System.Windows.Forms.Label();
            this.txt_ID = new System.Windows.Forms.Label();
            this.txt_NgayMuon = new System.Windows.Forms.Label();
            this.btn_Mn = new System.Windows.Forms.Button();
            this.btn_delete = new System.Windows.Forms.Button();
            this.btn_new = new System.Windows.Forms.Button();
            this.btn_edit = new System.Windows.Forms.Button();
            this.cbo_ID = new System.Windows.Forms.ComboBox();
            this.txtb_IDMn = new System.Windows.Forms.TextBox();
            this.txtb_ID = new System.Windows.Forms.TextBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.txt_search = new System.Windows.Forms.Button();
            this.txtb_search = new System.Windows.Forms.TextBox();
            this.grp_Mn1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Mn)).BeginInit();
            this.grp_Mn2.SuspendLayout();
            this.SuspendLayout();
            // 
            // grp_Mn1
            // 
            this.grp_Mn1.Controls.Add(this.dateTimePicker1);
            this.grp_Mn1.Controls.Add(this.txtb_ID);
            this.grp_Mn1.Controls.Add(this.txtb_IDMn);
            this.grp_Mn1.Controls.Add(this.cbo_ID);
            this.grp_Mn1.Controls.Add(this.btn_edit);
            this.grp_Mn1.Controls.Add(this.btn_new);
            this.grp_Mn1.Controls.Add(this.btn_delete);
            this.grp_Mn1.Controls.Add(this.btn_Mn);
            this.grp_Mn1.Controls.Add(this.txt_NgayMuon);
            this.grp_Mn1.Controls.Add(this.txt_ID);
            this.grp_Mn1.Controls.Add(this.txt_IDMn);
            this.grp_Mn1.Controls.Add(this.txt_infoMn);
            this.grp_Mn1.Location = new System.Drawing.Point(31, 88);
            this.grp_Mn1.Name = "grp_Mn1";
            this.grp_Mn1.Size = new System.Drawing.Size(300, 382);
            this.grp_Mn1.TabIndex = 0;
            this.grp_Mn1.TabStop = false;
            // 
            // btn_listbook
            // 
            this.btn_listbook.BackColor = System.Drawing.Color.DarkSalmon;
            this.btn_listbook.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btn_listbook.Location = new System.Drawing.Point(31, 12);
            this.btn_listbook.Name = "btn_listbook";
            this.btn_listbook.Size = new System.Drawing.Size(119, 24);
            this.btn_listbook.TabIndex = 5;
            this.btn_listbook.Text = "Danh Mục Sách";
            this.btn_listbook.UseVisualStyleBackColor = false;
            // 
            // btn_Muon
            // 
            this.btn_Muon.BackColor = System.Drawing.Color.LawnGreen;
            this.btn_Muon.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btn_Muon.Location = new System.Drawing.Point(166, 12);
            this.btn_Muon.Name = "btn_Muon";
            this.btn_Muon.Size = new System.Drawing.Size(128, 24);
            this.btn_Muon.TabIndex = 6;
            this.btn_Muon.Text = "Danh sách mượn";
            this.btn_Muon.UseVisualStyleBackColor = false;
            // 
            // btn_Tra
            // 
            this.btn_Tra.BackColor = System.Drawing.Color.Aquamarine;
            this.btn_Tra.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btn_Tra.Location = new System.Drawing.Point(310, 12);
            this.btn_Tra.Name = "btn_Tra";
            this.btn_Tra.Size = new System.Drawing.Size(113, 24);
            this.btn_Tra.TabIndex = 7;
            this.btn_Tra.Text = "Danh sách Trả";
            this.btn_Tra.UseVisualStyleBackColor = false;
            // 
            // btn_user
            // 
            this.btn_user.BackColor = System.Drawing.Color.Khaki;
            this.btn_user.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btn_user.Location = new System.Drawing.Point(440, 12);
            this.btn_user.Name = "btn_user";
            this.btn_user.Size = new System.Drawing.Size(90, 24);
            this.btn_user.TabIndex = 8;
            this.btn_user.Text = "Độc Giả";
            this.btn_user.UseVisualStyleBackColor = false;
            // 
            // btn_Help
            // 
            this.btn_Help.BackColor = System.Drawing.Color.OrangeRed;
            this.btn_Help.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btn_Help.Location = new System.Drawing.Point(548, 12);
            this.btn_Help.Name = "btn_Help";
            this.btn_Help.Size = new System.Drawing.Size(75, 24);
            this.btn_Help.TabIndex = 9;
            this.btn_Help.Text = "Help";
            this.btn_Help.UseVisualStyleBackColor = false;
            // 
            // txt_Mn
            // 
            this.txt_Mn.AutoSize = true;
            this.txt_Mn.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Italic | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txt_Mn.ForeColor = System.Drawing.Color.Red;
            this.txt_Mn.Location = new System.Drawing.Point(434, 39);
            this.txt_Mn.Name = "txt_Mn";
            this.txt_Mn.Size = new System.Drawing.Size(222, 31);
            this.txt_Mn.TabIndex = 10;
            this.txt_Mn.Text = "Danh Sách Mượn";
            // 
            // dgv_Mn
            // 
            this.dgv_Mn.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgv_Mn.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Mn.Location = new System.Drawing.Point(379, 217);
            this.dgv_Mn.Name = "dgv_Mn";
            this.dgv_Mn.Size = new System.Drawing.Size(606, 253);
            this.dgv_Mn.TabIndex = 11;
            // 
            // grp_Mn2
            // 
            this.grp_Mn2.Controls.Add(this.txtb_search);
            this.grp_Mn2.Controls.Add(this.txt_search);
            this.grp_Mn2.Controls.Add(this.txt_search1);
            this.grp_Mn2.Location = new System.Drawing.Point(532, 88);
            this.grp_Mn2.Name = "grp_Mn2";
            this.grp_Mn2.Size = new System.Drawing.Size(317, 123);
            this.grp_Mn2.TabIndex = 12;
            this.grp_Mn2.TabStop = false;
            // 
            // txt_search1
            // 
            this.txt_search1.AutoSize = true;
            this.txt_search1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Italic | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txt_search1.ForeColor = System.Drawing.Color.Red;
            this.txt_search1.Location = new System.Drawing.Point(86, 16);
            this.txt_search1.Name = "txt_search1";
            this.txt_search1.Size = new System.Drawing.Size(147, 20);
            this.txt_search1.TabIndex = 10;
            this.txt_search1.Text = "Tìm Kiếm Thông Tin";
            // 
            // txt_infoMn
            // 
            this.txt_infoMn.AutoSize = true;
            this.txt_infoMn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Italic | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txt_infoMn.ForeColor = System.Drawing.Color.Red;
            this.txt_infoMn.Location = new System.Drawing.Point(44, 16);
            this.txt_infoMn.Name = "txt_infoMn";
            this.txt_infoMn.Size = new System.Drawing.Size(207, 20);
            this.txt_infoMn.TabIndex = 10;
            this.txt_infoMn.Text = "Thông Tin Danh Sách Mượn";
            // 
            // txt_IDMn
            // 
            this.txt_IDMn.AutoSize = true;
            this.txt_IDMn.Location = new System.Drawing.Point(26, 73);
            this.txt_IDMn.Name = "txt_IDMn";
            this.txt_IDMn.Size = new System.Drawing.Size(80, 13);
            this.txt_IDMn.TabIndex = 11;
            this.txt_IDMn.Text = "Số Phiếu Mượn";
            // 
            // txt_ID
            // 
            this.txt_ID.AutoSize = true;
            this.txt_ID.Location = new System.Drawing.Point(26, 129);
            this.txt_ID.Name = "txt_ID";
            this.txt_ID.Size = new System.Drawing.Size(80, 13);
            this.txt_ID.TabIndex = 11;
            this.txt_ID.Text = "Mã Số Độc Giả";
            // 
            // txt_NgayMuon
            // 
            this.txt_NgayMuon.AutoSize = true;
            this.txt_NgayMuon.Location = new System.Drawing.Point(26, 213);
            this.txt_NgayMuon.Name = "txt_NgayMuon";
            this.txt_NgayMuon.Size = new System.Drawing.Size(62, 13);
            this.txt_NgayMuon.TabIndex = 11;
            this.txt_NgayMuon.Text = "Ngày Mượn";
            // 
            // btn_Mn
            // 
            this.btn_Mn.Location = new System.Drawing.Point(44, 266);
            this.btn_Mn.Name = "btn_Mn";
            this.btn_Mn.Size = new System.Drawing.Size(75, 41);
            this.btn_Mn.TabIndex = 12;
            this.btn_Mn.Text = "Mượn";
            this.btn_Mn.UseVisualStyleBackColor = true;
            // 
            // btn_delete
            // 
            this.btn_delete.Location = new System.Drawing.Point(44, 322);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Size = new System.Drawing.Size(75, 41);
            this.btn_delete.TabIndex = 12;
            this.btn_delete.Text = "Xóa";
            this.btn_delete.UseVisualStyleBackColor = true;
            // 
            // btn_new
            // 
            this.btn_new.Location = new System.Drawing.Point(176, 322);
            this.btn_new.Name = "btn_new";
            this.btn_new.Size = new System.Drawing.Size(75, 41);
            this.btn_new.TabIndex = 12;
            this.btn_new.Text = "Làm Mới";
            this.btn_new.UseVisualStyleBackColor = true;
            // 
            // btn_edit
            // 
            this.btn_edit.Location = new System.Drawing.Point(176, 266);
            this.btn_edit.Name = "btn_edit";
            this.btn_edit.Size = new System.Drawing.Size(75, 41);
            this.btn_edit.TabIndex = 12;
            this.btn_edit.Text = "Sửa";
            this.btn_edit.UseVisualStyleBackColor = true;
            // 
            // cbo_ID
            // 
            this.cbo_ID.FormattingEnabled = true;
            this.cbo_ID.Location = new System.Drawing.Point(125, 126);
            this.cbo_ID.Name = "cbo_ID";
            this.cbo_ID.Size = new System.Drawing.Size(169, 21);
            this.cbo_ID.TabIndex = 13;
            // 
            // txtb_IDMn
            // 
            this.txtb_IDMn.Location = new System.Drawing.Point(125, 70);
            this.txtb_IDMn.Name = "txtb_IDMn";
            this.txtb_IDMn.Size = new System.Drawing.Size(169, 20);
            this.txtb_IDMn.TabIndex = 14;
            // 
            // txtb_ID
            // 
            this.txtb_ID.Location = new System.Drawing.Point(125, 171);
            this.txtb_ID.Name = "txtb_ID";
            this.txtb_ID.Size = new System.Drawing.Size(169, 20);
            this.txtb_ID.TabIndex = 14;
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(125, 207);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(169, 20);
            this.dateTimePicker1.TabIndex = 15;
            // 
            // txt_search
            // 
            this.txt_search.Location = new System.Drawing.Point(16, 61);
            this.txt_search.Name = "txt_search";
            this.txt_search.Size = new System.Drawing.Size(84, 37);
            this.txt_search.TabIndex = 11;
            this.txt_search.Text = "button5";
            this.txt_search.UseVisualStyleBackColor = true;
            // 
            // txtb_search
            // 
            this.txtb_search.Location = new System.Drawing.Point(106, 70);
            this.txtb_search.Name = "txtb_search";
            this.txtb_search.Size = new System.Drawing.Size(189, 20);
            this.txtb_search.TabIndex = 12;
            // 
            // frm_Mn
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1050, 533);
            this.Controls.Add(this.grp_Mn2);
            this.Controls.Add(this.dgv_Mn);
            this.Controls.Add(this.txt_Mn);
            this.Controls.Add(this.btn_Help);
            this.Controls.Add(this.btn_user);
            this.Controls.Add(this.btn_Tra);
            this.Controls.Add(this.btn_Muon);
            this.Controls.Add(this.btn_listbook);
            this.Controls.Add(this.grp_Mn1);
            this.Name = "frm_Mn";
            this.Text = "Danh Sách Mượn";
            this.grp_Mn1.ResumeLayout(false);
            this.grp_Mn1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Mn)).EndInit();
            this.grp_Mn2.ResumeLayout(false);
            this.grp_Mn2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grp_Mn1;
        private System.Windows.Forms.Button btn_listbook;
        private System.Windows.Forms.Button btn_Muon;
        private System.Windows.Forms.Button btn_Tra;
        private System.Windows.Forms.Button btn_user;
        private System.Windows.Forms.Button btn_Help;
        private System.Windows.Forms.Label txt_Mn;
        private System.Windows.Forms.DataGridView dgv_Mn;
        private System.Windows.Forms.GroupBox grp_Mn2;
        private System.Windows.Forms.ComboBox cbo_ID;
        private System.Windows.Forms.Button btn_edit;
        private System.Windows.Forms.Button btn_new;
        private System.Windows.Forms.Button btn_delete;
        private System.Windows.Forms.Button btn_Mn;
        private System.Windows.Forms.Label txt_NgayMuon;
        private System.Windows.Forms.Label txt_ID;
        private System.Windows.Forms.Label txt_IDMn;
        private System.Windows.Forms.Label txt_infoMn;
        private System.Windows.Forms.Label txt_search1;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.TextBox txtb_ID;
        private System.Windows.Forms.TextBox txtb_IDMn;
        private System.Windows.Forms.TextBox txtb_search;
        private System.Windows.Forms.Button txt_search;
    }
}