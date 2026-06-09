namespace InsiteReportExport.views
{
    partial class MainView
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.grbDate = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.pdtEndDate = new System.Windows.Forms.DateTimePicker();
            this.pdtStartDate = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.txtWeek = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbYear = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnDbConfig = new System.Windows.Forms.Button();
            this.txtDatabaseAddr = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btnFilePath = new System.Windows.Forms.Button();
            this.txtFilePath = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.grbDate.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "설정방식";
            // 
            // cmbType
            // 
            this.cmbType.FormattingEnabled = true;
            this.cmbType.Location = new System.Drawing.Point(67, 29);
            this.cmbType.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(67, 23);
            this.cmbType.TabIndex = 1;
            // 
            // grbDate
            // 
            this.grbDate.Controls.Add(this.label5);
            this.grbDate.Controls.Add(this.pdtEndDate);
            this.grbDate.Controls.Add(this.pdtStartDate);
            this.grbDate.Controls.Add(this.label4);
            this.grbDate.Controls.Add(this.txtWeek);
            this.grbDate.Controls.Add(this.label3);
            this.grbDate.Controls.Add(this.label2);
            this.grbDate.Controls.Add(this.cmbYear);
            this.grbDate.Controls.Add(this.cmbType);
            this.grbDate.Controls.Add(this.label1);
            this.grbDate.Location = new System.Drawing.Point(12, 12);
            this.grbDate.Name = "grbDate";
            this.grbDate.Size = new System.Drawing.Size(505, 153);
            this.grbDate.TabIndex = 2;
            this.grbDate.TabStop = false;
            this.grbDate.Text = "기간 설정";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(194, 112);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(15, 15);
            this.label5.TabIndex = 8;
            this.label5.Text = "~";
            // 
            // pdtEndDate
            // 
            this.pdtEndDate.Location = new System.Drawing.Point(217, 109);
            this.pdtEndDate.Name = "pdtEndDate";
            this.pdtEndDate.Size = new System.Drawing.Size(121, 23);
            this.pdtEndDate.TabIndex = 7;
            // 
            // pdtStartDate
            // 
            this.pdtStartDate.Location = new System.Drawing.Point(67, 109);
            this.pdtStartDate.Name = "pdtStartDate";
            this.pdtStartDate.Size = new System.Drawing.Size(121, 23);
            this.pdtStartDate.TabIndex = 6;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(30, 112);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(31, 15);
            this.label4.TabIndex = 5;
            this.label4.Text = "기간";
            // 
            // txtWeek
            // 
            this.txtWeek.Location = new System.Drawing.Point(251, 69);
            this.txtWeek.Name = "txtWeek";
            this.txtWeek.Size = new System.Drawing.Size(87, 23);
            this.txtWeek.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(214, 72);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(31, 15);
            this.label3.TabIndex = 3;
            this.label3.Text = "주차";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(30, 72);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(31, 15);
            this.label2.TabIndex = 2;
            this.label2.Text = "년도";
            // 
            // cmbYear
            // 
            this.cmbYear.FormattingEnabled = true;
            this.cmbYear.Location = new System.Drawing.Point(67, 69);
            this.cmbYear.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbYear.Name = "cmbYear";
            this.cmbYear.Size = new System.Drawing.Size(121, 23);
            this.cmbYear.TabIndex = 1;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnDbConfig);
            this.groupBox1.Controls.Add(this.txtDatabaseAddr);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.btnFilePath);
            this.groupBox1.Controls.Add(this.txtFilePath);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Location = new System.Drawing.Point(12, 171);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(505, 134);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            // 
            // btnDbConfig
            // 
            this.btnDbConfig.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnDbConfig.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDbConfig.Location = new System.Drawing.Point(344, 60);
            this.btnDbConfig.Name = "btnDbConfig";
            this.btnDbConfig.Size = new System.Drawing.Size(65, 23);
            this.btnDbConfig.TabIndex = 9;
            this.btnDbConfig.Text = "연결설정";
            this.btnDbConfig.UseVisualStyleBackColor = true;
            // 
            // txtDatabaseAddr
            // 
            this.txtDatabaseAddr.Location = new System.Drawing.Point(67, 60);
            this.txtDatabaseAddr.Name = "txtDatabaseAddr";
            this.txtDatabaseAddr.ReadOnly = true;
            this.txtDatabaseAddr.Size = new System.Drawing.Size(271, 23);
            this.txtDatabaseAddr.TabIndex = 8;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 63);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(55, 15);
            this.label7.TabIndex = 7;
            this.label7.Text = "서버주소";
            // 
            // btnFilePath
            // 
            this.btnFilePath.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnFilePath.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFilePath.Location = new System.Drawing.Point(344, 22);
            this.btnFilePath.Name = "btnFilePath";
            this.btnFilePath.Size = new System.Drawing.Size(65, 23);
            this.btnFilePath.TabIndex = 6;
            this.btnFilePath.Text = "경로설정";
            this.btnFilePath.UseVisualStyleBackColor = true;
            // 
            // txtFilePath
            // 
            this.txtFilePath.Location = new System.Drawing.Point(67, 22);
            this.txtFilePath.Name = "txtFilePath";
            this.txtFilePath.ReadOnly = true;
            this.txtFilePath.Size = new System.Drawing.Size(271, 23);
            this.txtFilePath.TabIndex = 5;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 25);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(55, 15);
            this.label6.TabIndex = 1;
            this.label6.Text = "저장경로";
            // 
            // MainView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(534, 341);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.grbDate);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "MainView";
            this.Text = "Form1";
            this.grbDate.ResumeLayout(false);
            this.grbDate.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.GroupBox grbDate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbYear;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker pdtEndDate;
        private System.Windows.Forms.DateTimePicker pdtStartDate;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtWeek;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnDbConfig;
        private System.Windows.Forms.TextBox txtDatabaseAddr;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnFilePath;
        private System.Windows.Forms.TextBox txtFilePath;
        private System.Windows.Forms.Label label6;
    }
}

