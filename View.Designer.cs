namespace MyCollegeCA
{
    partial class View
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
            this.dgv = new System.Windows.Forms.DataGridView();
            this.cboGen = new System.Windows.Forms.ComboBox();
            this.btnSel = new System.Windows.Forms.Button();
            this.cboOpt = new System.Windows.Forms.ComboBox();
            this.btnStu = new System.Windows.Forms.Button();
            this.btnLec = new System.Windows.Forms.Button();
            this.cboOptAge = new System.Windows.Forms.ComboBox();
            this.txtAge = new System.Windows.Forms.TextBox();
            this.cboOptCourse = new System.Windows.Forms.ComboBox();
            this.cboCourse = new System.Windows.Forms.ComboBox();
            this.btnSelCourse = new System.Windows.Forms.Button();
            this.btnSelAge = new System.Windows.Forms.Button();
            this.txtSal = new System.Windows.Forms.TextBox();
            this.btnSelSal = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv
            // 
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Location = new System.Drawing.Point(24, 315);
            this.dgv.Name = "dgv";
            this.dgv.Size = new System.Drawing.Size(1097, 448);
            this.dgv.TabIndex = 0;
            // 
            // cboGen
            // 
            this.cboGen.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboGen.FormattingEnabled = true;
            this.cboGen.Location = new System.Drawing.Point(393, 36);
            this.cboGen.Name = "cboGen";
            this.cboGen.Size = new System.Drawing.Size(204, 33);
            this.cboGen.TabIndex = 1;
            // 
            // btnSel
            // 
            this.btnSel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSel.Location = new System.Drawing.Point(620, 30);
            this.btnSel.Name = "btnSel";
            this.btnSel.Size = new System.Drawing.Size(115, 64);
            this.btnSel.TabIndex = 3;
            this.btnSel.Text = "Select Gender";
            this.btnSel.UseVisualStyleBackColor = true;
            this.btnSel.Click += new System.EventHandler(this.btnSel_Click);
            // 
            // cboOpt
            // 
            this.cboOpt.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboOpt.FormattingEnabled = true;
            this.cboOpt.Location = new System.Drawing.Point(148, 36);
            this.cboOpt.Name = "cboOpt";
            this.cboOpt.Size = new System.Drawing.Size(204, 33);
            this.cboOpt.TabIndex = 4;
            // 
            // btnStu
            // 
            this.btnStu.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStu.Location = new System.Drawing.Point(12, 33);
            this.btnStu.Name = "btnStu";
            this.btnStu.Size = new System.Drawing.Size(115, 58);
            this.btnStu.TabIndex = 5;
            this.btnStu.Text = "All Students";
            this.btnStu.UseVisualStyleBackColor = true;
            this.btnStu.Click += new System.EventHandler(this.btnStu_Click);
            // 
            // btnLec
            // 
            this.btnLec.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLec.Location = new System.Drawing.Point(12, 97);
            this.btnLec.Name = "btnLec";
            this.btnLec.Size = new System.Drawing.Size(115, 62);
            this.btnLec.TabIndex = 6;
            this.btnLec.Text = "All Lecturers";
            this.btnLec.UseVisualStyleBackColor = true;
            this.btnLec.Click += new System.EventHandler(this.btnLec_Click);
            // 
            // cboOptAge
            // 
            this.cboOptAge.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboOptAge.FormattingEnabled = true;
            this.cboOptAge.Location = new System.Drawing.Point(148, 134);
            this.cboOptAge.Name = "cboOptAge";
            this.cboOptAge.Size = new System.Drawing.Size(204, 33);
            this.cboOptAge.TabIndex = 7;
            // 
            // txtAge
            // 
            this.txtAge.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAge.Location = new System.Drawing.Point(393, 138);
            this.txtAge.Name = "txtAge";
            this.txtAge.Size = new System.Drawing.Size(204, 31);
            this.txtAge.TabIndex = 10;
            // 
            // cboOptCourse
            // 
            this.cboOptCourse.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboOptCourse.FormattingEnabled = true;
            this.cboOptCourse.Location = new System.Drawing.Point(148, 245);
            this.cboOptCourse.Name = "cboOptCourse";
            this.cboOptCourse.Size = new System.Drawing.Size(204, 33);
            this.cboOptCourse.TabIndex = 11;
            // 
            // cboCourse
            // 
            this.cboCourse.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboCourse.FormattingEnabled = true;
            this.cboCourse.Location = new System.Drawing.Point(393, 245);
            this.cboCourse.Name = "cboCourse";
            this.cboCourse.Size = new System.Drawing.Size(204, 33);
            this.cboCourse.TabIndex = 15;
            // 
            // btnSelCourse
            // 
            this.btnSelCourse.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSelCourse.Location = new System.Drawing.Point(620, 245);
            this.btnSelCourse.Name = "btnSelCourse";
            this.btnSelCourse.Size = new System.Drawing.Size(115, 64);
            this.btnSelCourse.TabIndex = 16;
            this.btnSelCourse.Text = "Select Course";
            this.btnSelCourse.UseVisualStyleBackColor = true;
            this.btnSelCourse.Click += new System.EventHandler(this.btnSelCourse_Click);
            // 
            // btnSelAge
            // 
            this.btnSelAge.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSelAge.Location = new System.Drawing.Point(620, 134);
            this.btnSelAge.Name = "btnSelAge";
            this.btnSelAge.Size = new System.Drawing.Size(115, 64);
            this.btnSelAge.TabIndex = 17;
            this.btnSelAge.Text = "Select Age";
            this.btnSelAge.UseVisualStyleBackColor = true;
            this.btnSelAge.Click += new System.EventHandler(this.btnSelAge_Click);
            // 
            // txtSal
            // 
            this.txtSal.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSal.Location = new System.Drawing.Point(779, 33);
            this.txtSal.Name = "txtSal";
            this.txtSal.Size = new System.Drawing.Size(204, 31);
            this.txtSal.TabIndex = 18;
            // 
            // btnSelSal
            // 
            this.btnSelSal.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSelSal.Location = new System.Drawing.Point(1006, 33);
            this.btnSelSal.Name = "btnSelSal";
            this.btnSelSal.Size = new System.Drawing.Size(115, 64);
            this.btnSelSal.TabIndex = 19;
            this.btnSelSal.Text = "Select Salary";
            this.btnSelSal.UseVisualStyleBackColor = true;
            this.btnSelSal.Click += new System.EventHandler(this.btnSelSal_Click);
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(919, 228);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(189, 64);
            this.btnClose.TabIndex = 20;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(389, 172);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(208, 13);
            this.label1.TabIndex = 21;
            this.label1.Text = "(Displays users older than the entered age)";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(785, 67);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(176, 26);
            this.label2.TabIndex = 22;
            this.label2.Text = "(Displays users with salaries greater \r\n         than the entered salary)";
            // 
            // View
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1133, 804);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSelSal);
            this.Controls.Add(this.txtSal);
            this.Controls.Add(this.btnSelAge);
            this.Controls.Add(this.btnSelCourse);
            this.Controls.Add(this.cboCourse);
            this.Controls.Add(this.cboOptCourse);
            this.Controls.Add(this.txtAge);
            this.Controls.Add(this.cboOptAge);
            this.Controls.Add(this.btnLec);
            this.Controls.Add(this.btnStu);
            this.Controls.Add(this.cboOpt);
            this.Controls.Add(this.btnSel);
            this.Controls.Add(this.cboGen);
            this.Controls.Add(this.dgv);
            this.Name = "View";
            this.Text = "View";
            this.Load += new System.EventHandler(this.View_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.ComboBox cboGen;
        private System.Windows.Forms.Button btnSel;
        private System.Windows.Forms.ComboBox cboOpt;
        private System.Windows.Forms.Button btnStu;
        private System.Windows.Forms.Button btnLec;
        private System.Windows.Forms.ComboBox cboOptAge;
        private System.Windows.Forms.TextBox txtAge;
        private System.Windows.Forms.ComboBox cboOptCourse;
        private System.Windows.Forms.ComboBox cboCourse;
        private System.Windows.Forms.Button btnSelCourse;
        private System.Windows.Forms.Button btnSelAge;
        private System.Windows.Forms.TextBox txtSal;
        private System.Windows.Forms.Button btnSelSal;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}