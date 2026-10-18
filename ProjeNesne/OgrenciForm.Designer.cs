namespace ProjeNesne
{
    partial class OgrenciForm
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
            panel1 = new Panel();
            dataGridView1 = new DataGridView();
            colTarih = new DataGridViewTextBoxColumn();
            colAtikTuru = new DataGridViewTextBoxColumn();
            colMiktar = new DataGridViewTextBoxColumn();
            colPuan = new DataGridViewTextBoxColumn();
            colDurum = new DataGridViewTextBoxColumn();
            groupBox2 = new GroupBox();
            button2 = new Button();
            button1 = new Button();
            label5 = new Label();
            comboBox2 = new ComboBox();
            textBox1 = new TextBox();
            label4 = new Label();
            comboBox1 = new ComboBox();
            label3 = new Label();
            groupBox1 = new GroupBox();
            label2 = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.PapayaWhip;
            panel1.Controls.Add(dataGridView1);
            panel1.Controls.Add(groupBox2);
            panel1.Controls.Add(groupBox1);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(797, 447);
            panel1.TabIndex = 0;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { colTarih, colAtikTuru, colMiktar, colPuan, colDurum });
            dataGridView1.Location = new Point(50, 302);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(542, 135);
            dataGridView1.TabIndex = 1;
            // 
            // colTarih
            // 
            colTarih.HeaderText = "Tarih";
            colTarih.Name = "colTarih";
            // 
            // colAtikTuru
            // 
            colAtikTuru.HeaderText = "Atık Türü";
            colAtikTuru.Name = "colAtikTuru";
            // 
            // colMiktar
            // 
            colMiktar.HeaderText = "Miktar";
            colMiktar.Name = "colMiktar";
            // 
            // colPuan
            // 
            colPuan.HeaderText = "Kazanılan Puan";
            colPuan.Name = "colPuan";
            // 
            // colDurum
            // 
            colDurum.HeaderText = "Durum";
            colDurum.Name = "colDurum";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.LimeGreen;
            groupBox2.Controls.Add(button2);
            groupBox2.Controls.Add(button1);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(comboBox2);
            groupBox2.Controls.Add(textBox1);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(comboBox1);
            groupBox2.Controls.Add(label3);
            groupBox2.Location = new Point(156, 101);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(285, 195);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "Atık Teslim Alanı";
            // 
            // button2
            // 
            button2.BackColor = Color.Red;
            button2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button2.Location = new Point(91, 141);
            button2.Name = "button2";
            button2.Size = new Size(91, 48);
            button2.TabIndex = 6;
            button2.Text = "Çıkış";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Green;
            button1.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button1.Location = new Point(188, 141);
            button1.Name = "button1";
            button1.Size = new Size(91, 48);
            button1.TabIndex = 9;
            button1.Text = "Talep Oluştur";
            button1.UseVisualStyleBackColor = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(10, 101);
            label5.Name = "label5";
            label5.Size = new Size(90, 15);
            label5.TabIndex = 8;
            label5.Text = "Teslim Noktası :";
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "Öğrenci Sarayı", "Rektörlük Binası ", "Öğrenci İşleri Daire Başkanlığı Binası", "Mühendislik Fakültesi", "", "", "Fen Fakültesi", "", "", "Edebiyat Fakültesi", "", "", "İktisadi ve İdari Bilimler Fakültesi (İİBF)", "", "", "Eğitim Fakültesi", "", "", "Tıp Fakültesi", "", "", "Diş Hekimliği Fakültesi", "", "", "Sağlık Bilimleri Fakültesi", "", "", "Spor Bilimleri Fakültesi", "", "", "Turizm Fakültesi", "Mimarlık Fakültesi", "", "", "İslami İlimler Fakültesi", "", "", "Hukuk Fakültesi" });
            comboBox2.Location = new Point(106, 98);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(162, 23);
            comboBox2.TabIndex = 7;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(106, 69);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(162, 23);
            textBox1.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(53, 72);
            label4.Name = "label4";
            label4.Size = new Size(47, 15);
            label4.TabIndex = 5;
            label4.Text = "Miktar :";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Pet Şişe", "", "", "Cam Şişe", "", "", "Atık Pil", "", "", "Kağıt" });
            comboBox1.Location = new Point(106, 33);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(162, 23);
            comboBox1.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 36);
            label3.Name = "label3";
            label3.Size = new Size(94, 15);
            label3.TabIndex = 4;
            label3.Text = "Atık Türü Seçimi";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.LimeGreen;
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(156, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(285, 92);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Kişi";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(9, 49);
            label2.Name = "label2";
            label2.Size = new Size(131, 21);
            label2.TabIndex = 2;
            label2.Text = "Mevcut Puan : 0";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(9, 19);
            label1.Name = "label1";
            label1.Size = new Size(202, 21);
            label1.TabIndex = 0;
            label1.Text = "Hoş Geldiniz, [Kullanıcı] !";
            // 
            // OgrenciForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(666, 450);
            Controls.Add(panel1);
            Name = "OgrenciForm";
            Text = "OgrenciForm";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private GroupBox groupBox1;
        private Label label3;
        private ComboBox comboBox1;
        private Label label2;
        private Label label1;
        private GroupBox groupBox2;
        private ComboBox comboBox2;
        private TextBox textBox1;
        private Label label4;
        private Button button2;
        private Button button1;
        private Label label5;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn colTarih;
        private DataGridViewTextBoxColumn colAtikTuru;
        private DataGridViewTextBoxColumn colMiktar;
        private DataGridViewTextBoxColumn colPuan;
        private DataGridViewTextBoxColumn colDurum;
    }
}