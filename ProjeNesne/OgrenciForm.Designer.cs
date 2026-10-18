using System;
using System.Drawing;
using System.Windows.Forms;

namespace ProjeNesne
{
    partial class OgrenciForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            panelHeader = new Panel();
            label1 = new Label();
            label2 = new Label();
            button2 = new Button();
            panelCard = new Panel();
            lblCardTitle = new Label();
            label3 = new Label();
            comboBox1 = new ComboBox();
            label4 = new Label();
            textBox1 = new TextBox();
            label5 = new Label();
            comboBox2 = new ComboBox();
            button1 = new Button();
            lblTabloBaslik = new Label();
            dataGridView1 = new DataGridView();
            colTarih = new DataGridViewTextBoxColumn();
            colAtikTuru = new DataGridViewTextBoxColumn();
            colMiktar = new DataGridViewTextBoxColumn();
            colPuan = new DataGridViewTextBoxColumn();
            colDurum = new DataGridViewTextBoxColumn();
            panelHeader.SuspendLayout();
            panelCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.White;
            panelHeader.Controls.Add(label1);
            panelHeader.Controls.Add(label2);
            panelHeader.Controls.Add(button2);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(920, 75);
            panelHeader.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.DarkSlateGray;
            label1.Location = new Point(30, 25);
            label1.Name = "label1";
            label1.Size = new Size(216, 25);
            label1.TabIndex = 0;
            label1.Text = "Hoş Geldiniz, [Kullanıcı]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.ForeColor = Color.ForestGreen;
            label2.Location = new Point(540, 27);
            label2.Name = "label2";
            label2.Size = new Size(154, 21);
            label2.TabIndex = 1;
            label2.Text = "🌱 Mevcut Puan: 0";
            // 
            // button2
            // 
            button2.BackColor = Color.IndianRed;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button2.ForeColor = Color.White;
            button2.Location = new Point(760, 20);
            button2.Name = "button2";
            button2.Size = new Size(130, 36);
            button2.TabIndex = 2;
            button2.Text = "Çıkış Yap";
            button2.UseVisualStyleBackColor = false;
            // 
            // panelCard
            // 
            panelCard.BackColor = Color.White;
            panelCard.Controls.Add(lblCardTitle);
            panelCard.Controls.Add(label3);
            panelCard.Controls.Add(comboBox1);
            panelCard.Controls.Add(label4);
            panelCard.Controls.Add(textBox1);
            panelCard.Controls.Add(label5);
            panelCard.Controls.Add(comboBox2);
            panelCard.Controls.Add(button1);
            panelCard.Location = new Point(30, 100);
            panelCard.Name = "panelCard";
            panelCard.Size = new Size(320, 395);
            panelCard.TabIndex = 1;
            // 
            // lblCardTitle
            // 
            lblCardTitle.AutoSize = true;
            lblCardTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblCardTitle.ForeColor = Color.DarkSlateGray;
            lblCardTitle.Location = new Point(20, 20);
            lblCardTitle.Name = "lblCardTitle";
            lblCardTitle.Size = new Size(144, 21);
            lblCardTitle.TabIndex = 0;
            lblCardTitle.Text = "Atık Teslim Talebi";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.ForeColor = Color.DimGray;
            label3.Location = new Point(20, 60);
            label3.Name = "label3";
            label3.Size = new Size(65, 17);
            label3.TabIndex = 1;
            label3.Text = "Atık Türü";
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Font = new Font("Segoe UI", 10.5F);
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Pet Şişe", "Cam Şişe", "Atık Pil", "Kağıt / Karton", "Elektronik Atık" });
            comboBox1.Location = new Point(20, 83);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(280, 27);
            comboBox1.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label4.ForeColor = Color.DimGray;
            label4.Location = new Point(20, 130);
            label4.Name = "label4";
            label4.Size = new Size(120, 17);
            label4.TabIndex = 3;
            label4.Text = "Miktar (Adet / kg)";
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Font = new Font("Segoe UI", 11F);
            textBox1.Location = new Point(20, 153);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(280, 27);
            textBox1.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label5.ForeColor = Color.DimGray;
            label5.Location = new Point(20, 200);
            label5.Name = "label5";
            label5.Size = new Size(99, 17);
            label5.TabIndex = 5;
            label5.Text = "Teslim Noktası";
            // 
            // comboBox2
            // 
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.Font = new Font("Segoe UI", 10.5F);
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "Öğrenci Sarayı Noktası", "Mühendislik Fakültesi Noktası", "Rektörlük Binası Noktası", "Merkez Kütüphane Noktası", "İktisadi ve İdari Bilimler Fakültesi", "Tıp Fakültesi Noktası" });
            comboBox2.Location = new Point(20, 223);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(280, 27);
            comboBox2.TabIndex = 6;
            // 
            // button1
            // 
            button1.BackColor = Color.ForestGreen;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button1.ForeColor = Color.White;
            button1.Location = new Point(20, 290);
            button1.Name = "button1";
            button1.Size = new Size(280, 44);
            button1.TabIndex = 7;
            button1.Text = "+ Talep Oluştur";
            button1.UseVisualStyleBackColor = false;
            // 
            // lblTabloBaslik
            // 
            lblTabloBaslik.AutoSize = true;
            lblTabloBaslik.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblTabloBaslik.ForeColor = Color.DarkSlateGray;
            lblTabloBaslik.Location = new Point(380, 100);
            lblTabloBaslik.Name = "lblTabloBaslik";
            lblTabloBaslik.Size = new Size(188, 21);
            lblTabloBaslik.TabIndex = 2;
            lblTabloBaslik.Text = "Teslimat Geçmişi Takibi";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(46, 125, 50);
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.Padding = new Padding(6);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeight = 40;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { colTarih, colAtikTuru, colMiktar, colPuan, colDurum });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(50, 50, 50);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(235, 245, 235);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.FromArgb(235, 238, 240);
            dataGridView1.Location = new Point(380, 124);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowTemplate.Height = 35;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(510, 365);
            dataGridView1.TabIndex = 3;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // colTarih
            // 
            colTarih.HeaderText = "Tarih";
            colTarih.Name = "colTarih";
            colTarih.ReadOnly = true;
            // 
            // colAtikTuru
            // 
            colAtikTuru.HeaderText = "Atık Türü";
            colAtikTuru.Name = "colAtikTuru";
            colAtikTuru.ReadOnly = true;
            // 
            // colMiktar
            // 
            colMiktar.HeaderText = "Miktar";
            colMiktar.Name = "colMiktar";
            colMiktar.ReadOnly = true;
            // 
            // colPuan
            // 
            colPuan.HeaderText = "WinPuan";
            colPuan.Name = "colPuan";
            colPuan.ReadOnly = true;
            // 
            // colDurum
            // 
            colDurum.HeaderText = "Durum";
            colDurum.Name = "colDurum";
            colDurum.ReadOnly = true;
            // 
            // OgrenciForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(920, 525);
            Controls.Add(dataGridView1);
            Controls.Add(lblTabloBaslik);
            Controls.Add(panelCard);
            Controls.Add(panelHeader);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "OgrenciForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kampüs Sıfır Atık Takip Sistemi - Öğrenci Paneli";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelCard.ResumeLayout(false);
            panelCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button2;

        private System.Windows.Forms.Panel panelCard;
        private System.Windows.Forms.Label lblCardTitle;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.Button button1;

        private System.Windows.Forms.Label lblTabloBaslik;
        private System.Windows.Forms.DataGridView dataGridView1;
        private DataGridViewTextBoxColumn colTarih;
        private DataGridViewTextBoxColumn colAtikTuru;
        private DataGridViewTextBoxColumn colMiktar;
        private DataGridViewTextBoxColumn colPuan;
        private DataGridViewTextBoxColumn colDurum;
    }
}