namespace QuanLyThuVien
{
    partial class frm_Reader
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
            this.grp_info = new System.Windows.Forms.GroupBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.btn_new = new System.Windows.Forms.Button();
            this.btn_delete = new System.Windows.Forms.Button();
            this.btn_edit = new System.Windows.Forms.Button();
            this.btn_add = new System.Windows.Forms.Button();
            this.txt_GioiTinh = new System.Windows.Forms.Label();
            this.txt_email = new System.Windows.Forms.Label();
            this.txt_birth = new System.Windows.Forms.Label();
            this.txt_local = new System.Windows.Forms.Label();
            this.txt_nameReader = new System.Windows.Forms.Label();
            this.txt_IDR = new System.Windows.Forms.Label();
            this.txt_inforeader = new System.Windows.Forms.Label();
            this.dgv_listreader = new System.Windows.Forms.DataGridView();
            this.txt_listReader = new System.Windows.Forms.Label();
            this.btn_listbook = new System.Windows.Forms.Button();
            this.btn_Muon = new System.Windows.Forms.Button();
            this.btn_Emp = new System.Windows.Forms.Button();
            this.btn_Tra = new System.Windows.Forms.Button();
            this.btn_Help = new System.Windows.Forms.Button();
            this.grp_info.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_listreader)).BeginInit();
            this.SuspendLayout();
            // 
            // grp_info
            // 
            this.grp_info.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.grp_info.Controls.Add(this.dateTimePicker1);
            this.grp_info.Controls.Add(this.comboBox2);
            this.grp_info.Controls.Add(this.textBox4);
            this.grp_info.Controls.Add(this.textBox3);
            this.grp_info.Controls.Add(this.textBox2);
            this.grp_info.Controls.Add(this.textBox1);
            this.grp_info.Controls.Add(this.btn_new);
            this.grp_info.Controls.Add(this.btn_delete);
            this.grp_info.Controls.Add(this.btn_edit);
            this.grp_info.Controls.Add(this.btn_add);
            this.grp_info.Controls.Add(this.txt_GioiTinh);
            this.grp_info.Controls.Add(this.txt_email);
            this.grp_info.Controls.Add(this.txt_birth);
            this.grp_info.Controls.Add(this.txt_local);
            this.grp_info.Controls.Add(this.txt_nameReader);
            this.grp_info.Controls.Add(this.txt_IDR);
            this.grp_info.Controls.Add(this.txt_inforeader);
            this.grp_info.Location = new System.Drawing.Point(25, 70);
            this.grp_info.Name = "grp_info";
            this.grp_info.Size = new System.Drawing.Size(264, 437);
            this.grp_info.TabIndex = 0;
            this.grp_info.TabStop = false;
            this.grp_info.Enter += new System.EventHandler(this.grp_info_Enter);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(89, 196);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(155, 20);
            this.dateTimePicker1.TabIndex = 5;
            // 
            // comboBox2
            // 
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Location = new System.Drawing.Point(89, 286);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(155, 21);
            this.comboBox2.TabIndex = 4;
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(89, 245);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(155, 20);
            this.textBox4.TabIndex = 3;
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(89, 155);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(155, 20);
            this.textBox3.TabIndex = 3;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(89, 107);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(155, 20);
            this.textBox2.TabIndex = 3;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(92, 55);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(152, 20);
            this.textBox1.TabIndex = 3;
            // 
            // btn_new
            // 
            this.btn_new.BackColor = System.Drawing.Color.LightGreen;
            this.btn_new.Location = new System.Drawing.Point(136, 393);
            this.btn_new.Name = "btn_new";
            this.btn_new.Size = new System.Drawing.Size(75, 38);
            this.btn_new.TabIndex = 2;
            this.btn_new.Text = "Làm mới";
            this.btn_new.UseVisualStyleBackColor = false;
            this.btn_new.Click += new System.EventHandler(this.btn_new_Click_1);
            // 
            // btn_delete
            // 
            this.btn_delete.BackColor = System.Drawing.Color.Tomato;
            this.btn_delete.Location = new System.Drawing.Point(27, 393);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Size = new System.Drawing.Size(75, 38);
            this.btn_delete.TabIndex = 2;
            this.btn_delete.Text = "Xóa";
            this.btn_delete.UseVisualStyleBackColor = false;
            this.btn_delete.Click += new System.EventHandler(this.btn_delete_Click);
            // 
            // btn_edit
            // 
            this.btn_edit.BackColor = System.Drawing.Color.Khaki;
            this.btn_edit.Location = new System.Drawing.Point(136, 331);
            this.btn_edit.Name = "btn_edit";
            this.btn_edit.Size = new System.Drawing.Size(75, 38);
            this.btn_edit.TabIndex = 2;
            this.btn_edit.Text = "Sửa";
            this.btn_edit.UseVisualStyleBackColor = false;
            this.btn_edit.Click += new System.EventHandler(this.btn_edit_Click_1);
            // 
            // btn_add
            // 
            this.btn_add.BackColor = System.Drawing.Color.Aqua;
            this.btn_add.Location = new System.Drawing.Point(27, 331);
            this.btn_add.Name = "btn_add";
            this.btn_add.Size = new System.Drawing.Size(75, 38);
            this.btn_add.TabIndex = 2;
            this.btn_add.Text = "Thêm";
            this.btn_add.UseVisualStyleBackColor = false;
            this.btn_add.Click += new System.EventHandler(this.btn_add_Click);
            // 
            // txt_GioiTinh
            // 
            this.txt_GioiTinh.AutoSize = true;
            this.txt_GioiTinh.Location = new System.Drawing.Point(6, 289);
            this.txt_GioiTinh.Name = "txt_GioiTinh";
            this.txt_GioiTinh.Size = new System.Drawing.Size(51, 13);
            this.txt_GioiTinh.TabIndex = 1;
            this.txt_GioiTinh.Text = "Giới Tính";
            this.txt_GioiTinh.Click += new System.EventHandler(this.label5_Click);
            // 
            // txt_email
            // 
            this.txt_email.AutoSize = true;
            this.txt_email.Location = new System.Drawing.Point(6, 248);
            this.txt_email.Name = "txt_email";
            this.txt_email.Size = new System.Drawing.Size(32, 13);
            this.txt_email.TabIndex = 1;
            this.txt_email.Text = "Email";
            // 
            // txt_birth
            // 
            this.txt_birth.AutoSize = true;
            this.txt_birth.Location = new System.Drawing.Point(6, 204);
            this.txt_birth.Name = "txt_birth";
            this.txt_birth.Size = new System.Drawing.Size(56, 13);
            this.txt_birth.TabIndex = 1;
            this.txt_birth.Text = "Ngày Sinh";
            // 
            // txt_local
            // 
            this.txt_local.AutoSize = true;
            this.txt_local.Location = new System.Drawing.Point(6, 158);
            this.txt_local.Name = "txt_local";
            this.txt_local.Size = new System.Drawing.Size(40, 13);
            this.txt_local.TabIndex = 1;
            this.txt_local.Text = "Địa chỉ";
            // 
            // txt_nameReader
            // 
            this.txt_nameReader.AutoSize = true;
            this.txt_nameReader.Location = new System.Drawing.Point(6, 110);
            this.txt_nameReader.Name = "txt_nameReader";
            this.txt_nameReader.Size = new System.Drawing.Size(68, 13);
            this.txt_nameReader.TabIndex = 1;
            this.txt_nameReader.Text = "Tên Độc Giả";
            // 
            // txt_IDR
            // 
            this.txt_IDR.AutoSize = true;
            this.txt_IDR.Location = new System.Drawing.Point(6, 58);
            this.txt_IDR.Name = "txt_IDR";
            this.txt_IDR.Size = new System.Drawing.Size(80, 13);
            this.txt_IDR.TabIndex = 1;
            this.txt_IDR.Text = "Mã Số Độc Giả";
            // 
            // txt_inforeader
            // 
            this.txt_inforeader.AutoSize = true;
            this.txt_inforeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txt_inforeader.ForeColor = System.Drawing.Color.Tomato;
            this.txt_inforeader.Location = new System.Drawing.Point(44, 16);
            this.txt_inforeader.Name = "txt_inforeader";
            this.txt_inforeader.Size = new System.Drawing.Size(158, 20);
            this.txt_inforeader.TabIndex = 0;
            this.txt_inforeader.Text = "Thông Tin Độc Giả";
            // 
            // dgv_listreader
            // 
            this.dgv_listreader.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dgv_listreader.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_listreader.Location = new System.Drawing.Point(325, 70);
            this.dgv_listreader.Name = "dgv_listreader";
            this.dgv_listreader.Size = new System.Drawing.Size(646, 437);
            this.dgv_listreader.TabIndex = 1;
            // 
            // txt_listReader
            // 
            this.txt_listReader.AutoSize = true;
            this.txt_listReader.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txt_listReader.ForeColor = System.Drawing.Color.Red;
            this.txt_listReader.Location = new System.Drawing.Point(427, 27);
            this.txt_listReader.Name = "txt_listReader";
            this.txt_listReader.Size = new System.Drawing.Size(258, 31);
            this.txt_listReader.TabIndex = 2;
            this.txt_listReader.Text = "Danh Mục Độc Giả";
            // 
            // btn_listbook
            // 
            this.btn_listbook.BackColor = System.Drawing.Color.DarkSalmon;
            this.btn_listbook.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btn_listbook.Location = new System.Drawing.Point(25, 0);
            this.btn_listbook.Name = "btn_listbook";
            this.btn_listbook.Size = new System.Drawing.Size(119, 24);
            this.btn_listbook.TabIndex = 3;
            this.btn_listbook.Text = "Danh Mục Sách";
            this.btn_listbook.UseVisualStyleBackColor = false;
            // 
            // btn_Muon
            // 
            this.btn_Muon.BackColor = System.Drawing.Color.LawnGreen;
            this.btn_Muon.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btn_Muon.Location = new System.Drawing.Point(161, 0);
            this.btn_Muon.Name = "btn_Muon";
            this.btn_Muon.Size = new System.Drawing.Size(128, 24);
            this.btn_Muon.TabIndex = 3;
            this.btn_Muon.Text = "Danh sách mượn";
            this.btn_Muon.UseVisualStyleBackColor = false;
            // 
            // btn_Emp
            // 
            this.btn_Emp.BackColor = System.Drawing.Color.Khaki;
            this.btn_Emp.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btn_Emp.Location = new System.Drawing.Point(442, 0);
            this.btn_Emp.Name = "btn_Emp";
            this.btn_Emp.Size = new System.Drawing.Size(90, 24);
            this.btn_Emp.TabIndex = 3;
            this.btn_Emp.Text = "Nhân Viên";
            this.btn_Emp.UseVisualStyleBackColor = false;
            // 
            // btn_Tra
            // 
            this.btn_Tra.BackColor = System.Drawing.Color.Aquamarine;
            this.btn_Tra.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btn_Tra.Location = new System.Drawing.Point(304, 0);
            this.btn_Tra.Name = "btn_Tra";
            this.btn_Tra.Size = new System.Drawing.Size(113, 24);
            this.btn_Tra.TabIndex = 3;
            this.btn_Tra.Text = "Danh sách Trả";
            this.btn_Tra.UseVisualStyleBackColor = false;
            // 
            // btn_Help
            // 
            this.btn_Help.BackColor = System.Drawing.Color.OrangeRed;
            this.btn_Help.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btn_Help.Location = new System.Drawing.Point(554, 0);
            this.btn_Help.Name = "btn_Help";
            this.btn_Help.Size = new System.Drawing.Size(75, 24);
            this.btn_Help.TabIndex = 3;
            this.btn_Help.Text = "Help";
            this.btn_Help.UseVisualStyleBackColor = false;
            // 
            // frm_Reader
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.ClientSize = new System.Drawing.Size(1015, 530);
            this.Controls.Add(this.btn_Help);
            this.Controls.Add(this.btn_Tra);
            this.Controls.Add(this.btn_Emp);
            this.Controls.Add(this.btn_Muon);
            this.Controls.Add(this.btn_listbook);
            this.Controls.Add(this.txt_listReader);
            this.Controls.Add(this.dgv_listreader);
            this.Controls.Add(this.grp_info);
            this.Name = "frm_Reader";
            this.Text = "Độc Giả";
            this.Load += new System.EventHandler(this.frm_Reader_Load);
            this.grp_info.ResumeLayout(false);
            this.grp_info.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_listreader)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grp_info;
        private System.Windows.Forms.DataGridView dgv_listreader;
        private System.Windows.Forms.Label txt_listReader;
        private System.Windows.Forms.Button btn_listbook;
        private System.Windows.Forms.Button btn_Muon;
        private System.Windows.Forms.Button btn_Emp;
        private System.Windows.Forms.Button btn_Tra;
        private System.Windows.Forms.Button btn_Help;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button btn_new;
        private System.Windows.Forms.Button btn_delete;
        private System.Windows.Forms.Button btn_edit;
        private System.Windows.Forms.Button btn_add;
        private System.Windows.Forms.Label txt_GioiTinh;
        private System.Windows.Forms.Label txt_email;
        private System.Windows.Forms.Label txt_birth;
        private System.Windows.Forms.Label txt_local;
        private System.Windows.Forms.Label txt_nameReader;
        private System.Windows.Forms.Label txt_IDR;
        private System.Windows.Forms.Label txt_inforeader;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
    }
}