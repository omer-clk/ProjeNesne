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
            System.Windows.Forms.DataGridViewCellStyle dgvHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvDefaultStyle = new System.Windows.Forms.DataGridViewCellStyle();

            this.panelHeader = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.lblCo2 = new System.Windows.Forms.Label();
            this.lblSu = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();

            this.panelCard = new System.Windows.Forms.Panel();
            this.lblCardTitle = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.rbAdet = new System.Windows.Forms.RadioButton();
            this.rbKg = new System.Windows.Forms.RadioButton();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();

            this.lblTabloBaslik = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.colTarih = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAtikTuru = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMiktar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPuan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDurum = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.panelHeader.SuspendLayout();
            this.panelCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();

            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.White;
            this.panelHeader.Controls.Add(this.label1);
            this.panelHeader.Controls.Add(this.lblCo2);
            this.panelHeader.Controls.Add(this.lblSu);
            this.panelHeader.Controls.Add(this.label2);
            this.panelHeader.Controls.Add(this.button2);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(940, 75);
            this.panelHeader.TabIndex = 0;

            // 
            // label1 (Karşılama)
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label1.Location = new System.Drawing.Point(25, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(206, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Hoş Geldiniz, [Kullanıcı]";

            // 
            // lblCo2
            // 
            this.lblCo2.AutoSize = true;
            this.lblCo2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCo2.ForeColor = System.Drawing.Color.FromArgb(41, 128, 185);
            this.lblCo2.Location = new System.Drawing.Point(340, 28);
            this.lblCo2.Name = "lblCo2";
            this.lblCo2.Size = new System.Drawing.Size(107, 17);
            this.lblCo2.TabIndex = 1;
            this.lblCo2.Text = "🌍 CO₂: 0.0 kg";

            // 
            // lblSu
            // 
            this.lblSu.AutoSize = true;
            this.lblSu.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSu.ForeColor = System.Drawing.Color.FromArgb(22, 160, 133);
            this.lblSu.Location = new System.Drawing.Point(475, 28);
            this.lblSu.Name = "lblSu";
            this.lblSu.Size = new System.Drawing.Size(95, 17);
            this.lblSu.TabIndex = 2;
            this.lblSu.Text = "💧 Su: 0.0 L";

            // 
            // label2 (Puan)
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.ForestGreen;
            this.label2.Location = new System.Drawing.Point(600, 28);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(117, 17);
            this.label2.TabIndex = 3;
            this.label2.Text = "🌱 Puan: 0";

            // 
            // button2 (Çıkış)
            // 
            this.button2.BackColor = System.Drawing.Color.IndianRed;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(800, 20);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(110, 35);
            this.button2.TabIndex = 4;
            this.button2.Text = "Çıkış Yap";
            this.button2.UseVisualStyleBackColor = false;

            // 
            // panelCard
            // 
            this.panelCard.BackColor = System.Drawing.Color.White;
            this.panelCard.Controls.Add(this.lblCardTitle);
            this.panelCard.Controls.Add(this.label3);
            this.panelCard.Controls.Add(this.comboBox1);
            this.panelCard.Controls.Add(this.label4);
            this.panelCard.Controls.Add(this.rbAdet);
            this.panelCard.Controls.Add(this.rbKg);
            this.panelCard.Controls.Add(this.textBox1);
            this.panelCard.Controls.Add(this.label5);
            this.panelCard.Controls.Add(this.comboBox2);
            this.panelCard.Controls.Add(this.button1);
            this.panelCard.Location = new System.Drawing.Point(25, 95);
            this.panelCard.Name = "panelCard";
            this.panelCard.Size = new System.Drawing.Size(325, 410);
            this.panelCard.TabIndex = 1;

            // 
            // lblCardTitle
            // 
            this.lblCardTitle.AutoSize = true;
            this.lblCardTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCardTitle.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblCardTitle.Location = new System.Drawing.Point(20, 20);
            this.lblCardTitle.Name = "lblCardTitle";
            this.lblCardTitle.Size = new System.Drawing.Size(130, 20);
            this.lblCardTitle.TabIndex = 0;
            this.lblCardTitle.Text = "Atık Teslim Talebi";

            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.DimGray;
            this.label3.Location = new System.Drawing.Point(20, 60);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 15);
            this.label3.TabIndex = 1;
            this.label3.Text = "Atık Türü";

            // 
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] { "Pet Şişe", "Cam Şişe", "Atık Pil", "Kağıt / Karton", "Elektronik Atık" });
            this.comboBox1.Location = new System.Drawing.Point(20, 80);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(285, 25);
            this.comboBox1.TabIndex = 2;

            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.DimGray;
            this.label4.Location = new System.Drawing.Point(20, 125);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(43, 15);
            this.label4.TabIndex = 3;
            this.label4.Text = "Miktar";

            // 
            // rbAdet
            // 
            this.rbAdet.AutoSize = true;
            this.rbAdet.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.rbAdet.ForeColor = System.Drawing.Color.FromArgb(70, 70, 70);
            this.rbAdet.Location = new System.Drawing.Point(145, 123);
            this.rbAdet.Name = "rbAdet";
            this.rbAdet.Size = new System.Drawing.Size(50, 19);
            this.rbAdet.TabIndex = 4;
            this.rbAdet.TabStop = true;
            this.rbAdet.Text = "Adet";
            this.rbAdet.UseVisualStyleBackColor = true;
            this.rbAdet.CheckedChanged += new System.EventHandler(this.rbBirim_CheckedChanged);

            // 
            // rbKg
            // 
            this.rbKg.AutoSize = true;
            this.rbKg.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.rbKg.ForeColor = System.Drawing.Color.FromArgb(70, 70, 70);
            this.rbKg.Location = new System.Drawing.Point(220, 123);
            this.rbKg.Name = "rbKg";
            this.rbKg.Size = new System.Drawing.Size(38, 19);
            this.rbKg.TabIndex = 5;
            this.rbKg.TabStop = true;
            this.rbKg.Text = "Kg";
            this.rbKg.UseVisualStyleBackColor = true;
            this.rbKg.CheckedChanged += new System.EventHandler(this.rbBirim_CheckedChanged);

            // 
            // textBox1
            // 
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox1.Enabled = false;
            this.textBox1.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.textBox1.Location = new System.Drawing.Point(20, 148);
            this.textBox1.Name = "textBox1";
            this.textBox1.PlaceholderText = "Önce birim (Adet/Kg) seçiniz...";
            this.textBox1.Size = new System.Drawing.Size(285, 26);
            this.textBox1.TabIndex = 6;

            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.DimGray;
            this.label5.Location = new System.Drawing.Point(20, 195);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(86, 15);
            this.label5.TabIndex = 7;
            this.label5.Text = "Teslim Noktası";

            // 
            // comboBox2
            // 
            this.comboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Items.AddRange(new object[] {
                "Öğrenci Sarayı Noktası",
                "Mühendislik Fakültesi Noktası",
                "Rektörlük Binası Noktası",
                "Merkez Kütüphane Noktası",
                "İktisadi ve İdari Bilimler Fakültesi",
                "Tıp Fakültesi Noktası"
            });
            this.comboBox2.Location = new System.Drawing.Point(20, 218);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(285, 25);
            this.comboBox2.TabIndex = 8;

            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.ForestGreen;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(20, 290);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(285, 42);
            this.button1.TabIndex = 9;
            this.button1.Text = "+ Talep Oluştur";
            this.button1.UseVisualStyleBackColor = false;

            // 
            // lblTabloBaslik
            // 
            this.lblTabloBaslik.AutoSize = true;
            this.lblTabloBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTabloBaslik.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblTabloBaslik.Location = new System.Drawing.Point(380, 95);
            this.lblTabloBaslik.Name = "lblTabloBaslik";
            this.lblTabloBaslik.Size = new System.Drawing.Size(167, 20);
            this.lblTabloBaslik.TabIndex = 2;
            this.lblTabloBaslik.Text = "Teslimat Geçmişi Takibi";

            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;

            dgvHeaderStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dgvHeaderStyle.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            dgvHeaderStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            dgvHeaderStyle.ForeColor = System.Drawing.Color.White;
            dgvHeaderStyle.Padding = new System.Windows.Forms.Padding(4);
            dgvHeaderStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dgvHeaderStyle;
            this.dataGridView1.ColumnHeadersHeight = 36;
            this.dataGridView1.EnableHeadersVisualStyles = false;

            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colTarih,
                this.colAtikTuru,
                this.colMiktar,
                this.colPuan,
                this.colDurum
            });

            dgvDefaultStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dgvDefaultStyle.BackColor = System.Drawing.Color.White;
            dgvDefaultStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            dgvDefaultStyle.ForeColor = System.Drawing.Color.FromArgb(50, 50, 50);
            dgvDefaultStyle.SelectionBackColor = System.Drawing.Color.FromArgb(235, 245, 235);
            dgvDefaultStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.dataGridView1.DefaultCellStyle = dgvDefaultStyle;

            this.dataGridView1.GridColor = System.Drawing.Color.FromArgb(235, 238, 240);
            this.dataGridView1.Location = new System.Drawing.Point(380, 125);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowTemplate.Height = 32;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(530, 380);
            this.dataGridView1.TabIndex = 3;

            // 
            // Kolonlar
            // 
            this.colTarih.HeaderText = "Tarih";
            this.colTarih.Name = "colTarih";
            this.colTarih.ReadOnly = true;

            this.colAtikTuru.HeaderText = "Atık Türü";
            this.colAtikTuru.Name = "colAtikTuru";
            this.colAtikTuru.ReadOnly = true;

            this.colMiktar.HeaderText = "Miktar";
            this.colMiktar.Name = "colMiktar";
            this.colMiktar.ReadOnly = true;

            this.colPuan.HeaderText = "Puan";
            this.colPuan.Name = "colPuan";
            this.colPuan.ReadOnly = true;

            this.colDurum.HeaderText = "Durum";
            this.colDurum.Name = "colDurum";
            this.colDurum.ReadOnly = true;

            // 
            // OgrenciForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.ClientSize = new System.Drawing.Size(940, 535);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.lblTabloBaslik);
            this.Controls.Add(this.panelCard);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "OgrenciForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kampüs Sıfır Atık Takip Sistemi - Öğrenci Paneli";

            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelCard.ResumeLayout(false);
            this.panelCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblCo2;
        private System.Windows.Forms.Label lblSu;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button2;

        private System.Windows.Forms.Panel panelCard;
        private System.Windows.Forms.Label lblCardTitle;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.RadioButton rbAdet;
        private System.Windows.Forms.RadioButton rbKg;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.Button button1;

        private System.Windows.Forms.Label lblTabloBaslik;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTarih;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAtikTuru;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMiktar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPuan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDurum;
    }
}