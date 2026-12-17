namespace ResponsiJunpro
{
    partial class Form1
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
            btnInsert = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            DGV = new DataGridView();
            groupBox1 = new GroupBox();
            label13 = new Label();
            label11 = new Label();
            label12 = new Label();
            label9 = new Label();
            label10 = new Label();
            label7 = new Label();
            label8 = new Label();
            finishFeature = new TextBox();
            foundBug = new TextBox();
            groupBox2 = new GroupBox();
            ddContract = new ComboBox();
            ddProject = new ComboBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            devName = new TextBox();
            label14 = new Label();
            label15 = new Label();
            label16 = new Label();
            ((System.ComponentModel.ISupportInitialize)DGV).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // btnInsert
            // 
            btnInsert.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnInsert.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInsert.Location = new Point(12, 306);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(208, 34);
            btnInsert.TabIndex = 0;
            btnInsert.Text = "INSERT";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += btnInsert_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnUpdate.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(226, 306);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(208, 34);
            btnUpdate.TabIndex = 1;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(440, 306);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(208, 34);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // DGV
            // 
            DGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGV.Location = new Point(12, 364);
            DGV.Name = "DGV";
            DGV.Size = new Size(636, 162);
            DGV.TabIndex = 3;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label13);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(label12);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(finishFeature);
            groupBox1.Controls.Add(foundBug);
            groupBox1.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(12, 210);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(633, 90);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "DATA KINERJA";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.Location = new Point(303, 59);
            label13.Name = "label13";
            label13.Size = new Size(179, 17);
            label13.TabIndex = 13;
            label13.Text = "(Jumlah bug yang ditemukan)";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(437, 31);
            label11.Name = "label11";
            label11.Size = new Size(0, 17);
            label11.TabIndex = 12;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.Location = new Point(303, 26);
            label12.Name = "label12";
            label12.Size = new Size(178, 17);
            label12.TabIndex = 11;
            label12.Text = "(Jumlah fitur yang dikerjakan)";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(152, 59);
            label9.Name = "label9";
            label9.Size = new Size(11, 17);
            label9.TabIndex = 10;
            label9.Text = ":";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(18, 59);
            label10.Name = "label10";
            label10.Size = new Size(74, 17);
            label10.TabIndex = 9;
            label10.Text = "Jumlah Bug";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(152, 26);
            label7.Name = "label7";
            label7.Size = new Size(11, 17);
            label7.TabIndex = 8;
            label7.Text = ":";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(18, 26);
            label8.Name = "label8";
            label8.Size = new Size(77, 17);
            label8.TabIndex = 7;
            label8.Text = "Fitur Selesai";
            // 
            // finishFeature
            // 
            finishFeature.Location = new Point(169, 21);
            finishFeature.Name = "finishFeature";
            finishFeature.Size = new Size(128, 27);
            finishFeature.TabIndex = 4;
            finishFeature.TextChanged += textBox2_TextChanged;
            // 
            // foundBug
            // 
            foundBug.Location = new Point(169, 54);
            foundBug.Name = "foundBug";
            foundBug.Size = new Size(128, 27);
            foundBug.TabIndex = 5;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(ddContract);
            groupBox2.Controls.Add(ddProject);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(devName);
            groupBox2.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(12, 72);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(633, 132);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "DATA DEVELOPER";
            // 
            // ddContract
            // 
            ddContract.FormattingEnabled = true;
            ddContract.Location = new Point(169, 92);
            ddContract.Name = "ddContract";
            ddContract.Size = new Size(253, 28);
            ddContract.TabIndex = 9;
            // 
            // ddProject
            // 
            ddProject.FormattingEnabled = true;
            ddProject.Location = new Point(169, 58);
            ddProject.Name = "ddProject";
            ddProject.Size = new Size(253, 28);
            ddProject.TabIndex = 8;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(152, 97);
            label6.Name = "label6";
            label6.Size = new Size(11, 17);
            label6.TabIndex = 7;
            label6.Text = ":";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(152, 63);
            label5.Name = "label5";
            label5.Size = new Size(11, 17);
            label5.TabIndex = 6;
            label5.Text = ":";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(152, 30);
            label4.Name = "label4";
            label4.Size = new Size(11, 17);
            label4.TabIndex = 2;
            label4.Text = ":";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(18, 97);
            label3.Name = "label3";
            label3.Size = new Size(92, 17);
            label3.TabIndex = 3;
            label3.Text = "Status Kontrak";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(18, 63);
            label2.Name = "label2";
            label2.Size = new Size(74, 17);
            label2.TabIndex = 2;
            label2.Text = "Pilih Proyek";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(18, 30);
            label1.Name = "label1";
            label1.Size = new Size(107, 17);
            label1.TabIndex = 1;
            label1.Text = "Nama Developer";
            // 
            // devName
            // 
            devName.Location = new Point(169, 25);
            devName.Name = "devName";
            devName.Size = new Size(253, 27);
            devName.TabIndex = 0;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.Location = new Point(263, 9);
            label14.Name = "label14";
            label14.Size = new Size(135, 37);
            label14.TabIndex = 6;
            label14.Text = "DevTrack";
            label14.Click += label14_Click;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.Location = new Point(148, 39);
            label15.Name = "label15";
            label15.Size = new Size(370, 30);
            label15.TabIndex = 10;
            label15.Text = "Developer Team Performance Tracker";
            label15.Click += label15_Click;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.Location = new Point(12, 343);
            label16.Name = "label16";
            label16.Size = new Size(185, 20);
            label16.TabIndex = 11;
            label16.Text = "DAFTAR PERFORMA TIM";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(657, 538);
            Controls.Add(label16);
            Controls.Add(label15);
            Controls.Add(label14);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(DGV);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsert);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)DGV).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private void label15_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Button btnInsert;
        private Button btnDelete;
        private DataGridView DGV;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private TextBox devName;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox foundBug;
        private TextBox finishFeature;
        private ComboBox ddContract;
        private ComboBox ddProject;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label9;
        private Label label10;
        private Label label7;
        private Label label8;
        private Label label13;
        private Label label11;
        private Label label12;
        private Label label14;
        private Label label15;
        private Label label16;
        private Button btnUpdate;
    }
}
