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
            lblKullaniciAd = new Label();
            lblCo2 = new Label();
            lblSu = new Label();
            lblPuan = new Label();
            btnOdulRehberi = new Button();
            btnCikis = new Button();
            panelTalepKarti = new Panel();
            lblTalepBaslik = new Label();
            lblAtikTuru = new Label();
            cmbAtikTuru = new ComboBox();
            lblMiktar = new Label();
            rbAdet = new RadioButton();
            rbKg = new RadioButton();
            txtMiktar = new TextBox();
            lblNokta = new Label();
            cmbNokta = new ComboBox();
            lblTahminiPuan = new Label();
            btnTalepOlustur = new Button();
            lblGecmisBaslik = new Label();
            dgvGecmis = new DataGridView();
            colTarih = new DataGridViewTextBoxColumn();
            colAtik = new DataGridViewTextBoxColumn();
            colMiktarGrid = new DataGridViewTextBoxColumn();
            colPuanGrid = new DataGridViewTextBoxColumn();
            colDurum = new DataGridViewTextBoxColumn();
            panelHeader.SuspendLayout();
            panelTalepKarti.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGecmis).BeginInit();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.White;
            panelHeader.Controls.Add(lblKullaniciAd);
            panelHeader.Controls.Add(lblCo2);
            panelHeader.Controls.Add(lblSu);
            panelHeader.Controls.Add(lblPuan);
            panelHeader.Controls.Add(btnOdulRehberi);
            panelHeader.Controls.Add(btnCikis);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(830, 65);
            panelHeader.TabIndex = 0;
            // 
            // lblKullaniciAd
            // 
            lblKullaniciAd.AutoSize = true;
            lblKullaniciAd.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblKullaniciAd.ForeColor = Color.FromArgb(30, 41, 59);
            lblKullaniciAd.Location = new Point(20, 22);
            lblKullaniciAd.Name = "lblKullaniciAd";
            lblKullaniciAd.Size = new Size(193, 21);
            lblKullaniciAd.TabIndex = 0;
            lblKullaniciAd.Text = "Hoş Geldiniz, [Kullanıcı]";
            // 
            // lblCo2
            // 
            lblCo2.AutoSize = true;
            lblCo2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCo2.ForeColor = Color.FromArgb(2, 132, 199);
            lblCo2.Location = new Point(270, 25);
            lblCo2.Name = "lblCo2";
            lblCo2.Size = new Size(84, 15);
            lblCo2.TabIndex = 1;
            lblCo2.Text = "🌍 CO₂: 0.0 kg";
            // 
            // lblSu
            // 
            lblSu.AutoSize = true;
            lblSu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSu.ForeColor = Color.FromArgb(13, 148, 136);
            lblSu.Location = new Point(380, 25);
            lblSu.Name = "lblSu";
            lblSu.Size = new Size(69, 15);
            lblSu.TabIndex = 2;
            lblSu.Text = "💧 Su: 0.0 L";
            // 
            // lblPuan
            // 
            lblPuan.AutoSize = true;
            lblPuan.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPuan.ForeColor = Color.FromArgb(46, 125, 50);
            lblPuan.Location = new Point(475, 24);
            lblPuan.Name = "lblPuan";
            lblPuan.Size = new Size(77, 17);
            lblPuan.TabIndex = 3;
            lblPuan.Text = "🌱 Puan: 0";
            // 
            // btnOdulRehberi
            // 
            btnOdulRehberi.BackColor = Color.FromArgb(230, 126, 34);
            btnOdulRehberi.FlatAppearance.BorderSize = 0;
            btnOdulRehberi.FlatStyle = FlatStyle.Flat;
            btnOdulRehberi.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnOdulRehberi.ForeColor = Color.White;
            btnOdulRehberi.Location = new Point(565, 18);
            btnOdulRehberi.Name = "btnOdulRehberi";
            btnOdulRehberi.Size = new Size(135, 30);
            btnOdulRehberi.TabIndex = 4;
            btnOdulRehberi.Text = "🎁 Puanla Ne Yapılır?";
            btnOdulRehberi.UseVisualStyleBackColor = false;
            btnOdulRehberi.Click += btnOdulRehberi_Click;
            // 
            // btnCikis
            // 
            btnCikis.BackColor = Color.FromArgb(192, 57, 43);
            btnCikis.FlatAppearance.BorderSize = 0;
            btnCikis.FlatStyle = FlatStyle.Flat;
            btnCikis.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnCikis.ForeColor = Color.White;
            btnCikis.Location = new Point(715, 18);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(95, 30);
            btnCikis.TabIndex = 5;
            btnCikis.Text = "Çıkış Yap";
            btnCikis.UseVisualStyleBackColor = false;
            btnCikis.Click += btnCikis_Click;
            // 
            // panelTalepKarti
            // 
            panelTalepKarti.BackColor = Color.White;
            panelTalepKarti.Controls.Add(lblTalepBaslik);
            panelTalepKarti.Controls.Add(lblAtikTuru);
            panelTalepKarti.Controls.Add(cmbAtikTuru);
            panelTalepKarti.Controls.Add(lblMiktar);
            panelTalepKarti.Controls.Add(rbAdet);
            panelTalepKarti.Controls.Add(rbKg);
            panelTalepKarti.Controls.Add(txtMiktar);
            panelTalepKarti.Controls.Add(lblNokta);
            panelTalepKarti.Controls.Add(cmbNokta);
            panelTalepKarti.Controls.Add(lblTahminiPuan);
            panelTalepKarti.Controls.Add(btnTalepOlustur);
            panelTalepKarti.Location = new Point(20, 85);
            panelTalepKarti.Name = "panelTalepKarti";
            panelTalepKarti.Size = new Size(260, 415);
            panelTalepKarti.TabIndex = 1;
            // 
            // lblTalepBaslik
            // 
            lblTalepBaslik.AutoSize = true;
            lblTalepBaslik.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblTalepBaslik.ForeColor = Color.FromArgb(30, 41, 59);
            lblTalepBaslik.Location = new Point(15, 15);
            lblTalepBaslik.Name = "lblTalepBaslik";
            lblTalepBaslik.Size = new Size(126, 19);
            lblTalepBaslik.TabIndex = 0;
            lblTalepBaslik.Text = "Atık Teslim Talebi";
            // 
            // lblAtikTuru
            // 
            lblAtikTuru.AutoSize = true;
            lblAtikTuru.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblAtikTuru.ForeColor = Color.DimGray;
            lblAtikTuru.Location = new Point(15, 52);
            lblAtikTuru.Name = "lblAtikTuru";
            lblAtikTuru.Size = new Size(58, 15);
            lblAtikTuru.TabIndex = 1;
            lblAtikTuru.Text = "Atık Türü";
            // 
            // cmbAtikTuru
            // 
            cmbAtikTuru.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAtikTuru.Font = new Font("Segoe UI", 9F);
            cmbAtikTuru.FormattingEnabled = true;
            cmbAtikTuru.Location = new Point(15, 70);
            cmbAtikTuru.Name = "cmbAtikTuru";
            cmbAtikTuru.Size = new Size(230, 23);
            cmbAtikTuru.TabIndex = 2;
            cmbAtikTuru.SelectedIndexChanged += cmbAtikTuru_SelectedIndexChanged;
            // 
            // lblMiktar
            // 
            lblMiktar.AutoSize = true;
            lblMiktar.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblMiktar.ForeColor = Color.DimGray;
            lblMiktar.Location = new Point(15, 110);
            lblMiktar.Name = "lblMiktar";
            lblMiktar.Size = new Size(44, 15);
            lblMiktar.TabIndex = 3;
            lblMiktar.Text = "Miktar";
            // 
            // rbAdet
            // 
            rbAdet.AutoSize = true;
            rbAdet.Font = new Font("Segoe UI", 8.5F);
            rbAdet.Location = new Point(105, 108);
            rbAdet.Name = "rbAdet";
            rbAdet.Size = new Size(50, 19);
            rbAdet.TabIndex = 4;
            rbAdet.TabStop = true;
            rbAdet.Text = "Adet";
            rbAdet.UseVisualStyleBackColor = true;
            rbAdet.CheckedChanged += rbBirim_CheckedChanged;
            // 
            // rbKg
            // 
            rbKg.AutoSize = true;
            rbKg.Font = new Font("Segoe UI", 8.5F);
            rbKg.Location = new Point(170, 108);
            rbKg.Name = "rbKg";
            rbKg.Size = new Size(39, 19);
            rbKg.TabIndex = 5;
            rbKg.TabStop = true;
            rbKg.Text = "Kg";
            rbKg.UseVisualStyleBackColor = true;
            rbKg.CheckedChanged += rbBirim_CheckedChanged;
            // 
            // txtMiktar
            // 
            txtMiktar.BorderStyle = BorderStyle.FixedSingle;
            txtMiktar.Font = new Font("Segoe UI", 9.5F);
            txtMiktar.Location = new Point(15, 132);
            txtMiktar.Name = "txtMiktar";
            txtMiktar.PlaceholderText = "Önce birim (Adet/Kg) seçiniz...";
            txtMiktar.Size = new Size(230, 24);
            txtMiktar.TabIndex = 6;
            txtMiktar.TextChanged += txtMiktar_TextChanged;
            // 
            // lblNokta
            // 
            lblNokta.AutoSize = true;
            lblNokta.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblNokta.ForeColor = Color.DimGray;
            lblNokta.Location = new Point(15, 175);
            lblNokta.Name = "lblNokta";
            lblNokta.Size = new Size(87, 15);
            lblNokta.TabIndex = 7;
            lblNokta.Text = "Teslim Noktası";
            // 
            // cmbNokta
            // 
            cmbNokta.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNokta.Font = new Font("Segoe UI", 9F);
            cmbNokta.FormattingEnabled = true;
            cmbNokta.Location = new Point(15, 193);
            cmbNokta.Name = "cmbNokta";
            cmbNokta.Size = new Size(230, 23);
            cmbNokta.TabIndex = 8;
            // 
            // lblTahminiPuan
            // 
            lblTahminiPuan.AutoSize = true;
            lblTahminiPuan.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblTahminiPuan.ForeColor = Color.FromArgb(46, 125, 50);
            lblTahminiPuan.Location = new Point(15, 310);
            lblTahminiPuan.Name = "lblTahminiPuan";
            lblTahminiPuan.Size = new Size(139, 15);
            lblTahminiPuan.TabIndex = 9;
            lblTahminiPuan.Text = "🌱 Tahmini Kazanım: 0 P";
            // 
            // btnTalepOlustur
            // 
            btnTalepOlustur.BackColor = Color.FromArgb(46, 125, 50);
            btnTalepOlustur.FlatAppearance.BorderSize = 0;
            btnTalepOlustur.FlatStyle = FlatStyle.Flat;
            btnTalepOlustur.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTalepOlustur.ForeColor = Color.White;
            btnTalepOlustur.Location = new Point(15, 335);
            btnTalepOlustur.Name = "btnTalepOlustur";
            btnTalepOlustur.Size = new Size(230, 40);
            btnTalepOlustur.TabIndex = 10;
            btnTalepOlustur.Text = "+ Talep Oluştur";
            btnTalepOlustur.UseVisualStyleBackColor = false;
            btnTalepOlustur.Click += btnTalepOlustur_Click;
            // 
            // lblGecmisBaslik
            // 
            lblGecmisBaslik.AutoSize = true;
            lblGecmisBaslik.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblGecmisBaslik.ForeColor = Color.FromArgb(30, 41, 59);
            lblGecmisBaslik.Location = new Point(300, 85);
            lblGecmisBaslik.Name = "lblGecmisBaslik";
            lblGecmisBaslik.Size = new Size(172, 20);
            lblGecmisBaslik.TabIndex = 2;
            lblGecmisBaslik.Text = "Teslimat Geçmişi Takibi";
            // 
            // dgvGecmis
            // 
            dgvGecmis.AllowUserToAddRows = false;
            dgvGecmis.AllowUserToDeleteRows = false;
            dgvGecmis.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGecmis.BackgroundColor = Color.White;
            dgvGecmis.BorderStyle = BorderStyle.None;
            dgvGecmis.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvGecmis.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvGecmis.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGecmis.Columns.AddRange(new DataGridViewColumn[] { colTarih, colAtik, colMiktarGrid, colPuanGrid, colDurum });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvGecmis.DefaultCellStyle = dataGridViewCellStyle2;
            dgvGecmis.EnableHeadersVisualStyles = false;
            dgvGecmis.Location = new Point(300, 115);
            dgvGecmis.MultiSelect = false;
            dgvGecmis.Name = "dgvGecmis";
            dgvGecmis.ReadOnly = true;
            dgvGecmis.RowHeadersVisible = false;
            dgvGecmis.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGecmis.Size = new Size(510, 385);
            dgvGecmis.TabIndex = 3;
            // 
            // colTarih
            // 
            colTarih.HeaderText = "Tarih";
            colTarih.Name = "colTarih";
            colTarih.ReadOnly = true;
            // 
            // colAtik
            // 
            colAtik.HeaderText = "Atık Türü";
            colAtik.Name = "colAtik";
            colAtik.ReadOnly = true;
            // 
            // colMiktarGrid
            // 
            colMiktarGrid.HeaderText = "Miktar";
            colMiktarGrid.Name = "colMiktarGrid";
            colMiktarGrid.ReadOnly = true;
            // 
            // colPuanGrid
            // 
            colPuanGrid.HeaderText = "Puan";
            colPuanGrid.Name = "colPuanGrid";
            colPuanGrid.ReadOnly = true;
            // 
            // colDurum
            // 
            colDurum.HeaderText = "Durum";
            colDurum.Name = "colDurum";
            colDurum.ReadOnly = true;
            // 
            // OgrenciForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(830, 520);
            Controls.Add(panelHeader);
            Controls.Add(panelTalepKarti);
            Controls.Add(lblGecmisBaslik);
            Controls.Add(dgvGecmis);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "OgrenciForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kampüs Sıfır Atık Takip Sistemi - Öğrenci Paneli";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelTalepKarti.ResumeLayout(false);
            panelTalepKarti.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGecmis).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblKullaniciAd;
        private System.Windows.Forms.Label lblCo2;
        private System.Windows.Forms.Label lblSu;
        private System.Windows.Forms.Label lblPuan;
        private System.Windows.Forms.Button btnOdulRehberi;
        private System.Windows.Forms.Button btnCikis;

        private System.Windows.Forms.Panel panelTalepKarti;
        private System.Windows.Forms.Label lblTalepBaslik;
        private System.Windows.Forms.Label lblAtikTuru;
        private System.Windows.Forms.ComboBox cmbAtikTuru;
        private System.Windows.Forms.Label lblMiktar;
        private System.Windows.Forms.RadioButton rbAdet;
        private System.Windows.Forms.RadioButton rbKg;
        private System.Windows.Forms.TextBox txtMiktar;
        private System.Windows.Forms.Label lblNokta;
        private System.Windows.Forms.ComboBox cmbNokta;
        private System.Windows.Forms.Label lblTahminiPuan;
        private System.Windows.Forms.Button btnTalepOlustur;

        private System.Windows.Forms.Label lblGecmisBaslik;
        private System.Windows.Forms.DataGridView dgvGecmis;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTarih;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAtik;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMiktarGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPuanGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDurum;
    }
}