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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblKullaniciAd = new System.Windows.Forms.Label();
            this.lblCo2 = new System.Windows.Forms.Label();
            this.lblSu = new System.Windows.Forms.Label();
            this.lblPuan = new System.Windows.Forms.Label();
            this.btnOdulRehberi = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();

            this.panelTalepKarti = new System.Windows.Forms.Panel();
            this.lblTalepBaslik = new System.Windows.Forms.Label();
            this.lblAtikTuru = new System.Windows.Forms.Label();
            this.cmbAtikTuru = new System.Windows.Forms.ComboBox();
            this.lblMiktar = new System.Windows.Forms.Label();
            this.rbAdet = new System.Windows.Forms.RadioButton();
            this.rbKg = new System.Windows.Forms.RadioButton();
            this.txtMiktar = new System.Windows.Forms.TextBox();
            this.lblNokta = new System.Windows.Forms.Label();
            this.cmbNokta = new System.Windows.Forms.ComboBox();
            this.lblTahminiPuan = new System.Windows.Forms.Label();
            this.btnTalepOlustur = new System.Windows.Forms.Button();

            this.lblGecmisBaslik = new System.Windows.Forms.Label();
            this.dgvGecmis = new System.Windows.Forms.DataGridView();
            this.colTarih = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAtik = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMiktarGrid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPuanGrid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDurum = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.panelHeader.SuspendLayout();
            this.panelTalepKarti.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGecmis)).BeginInit();
            this.SuspendLayout();

            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.White;
            this.panelHeader.Controls.Add(this.lblKullaniciAd);
            this.panelHeader.Controls.Add(this.lblCo2);
            this.panelHeader.Controls.Add(this.lblSu);
            this.panelHeader.Controls.Add(this.lblPuan);
            this.panelHeader.Controls.Add(this.btnOdulRehberi);
            this.panelHeader.Controls.Add(this.btnCikis);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(830, 65);
            this.panelHeader.TabIndex = 0;

            // 
            // lblKullaniciAd
            // 
            this.lblKullaniciAd.AutoSize = true;
            this.lblKullaniciAd.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblKullaniciAd.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblKullaniciAd.Location = new System.Drawing.Point(20, 22);
            this.lblKullaniciAd.Name = "lblKullaniciAd";
            this.lblKullaniciAd.Size = new System.Drawing.Size(185, 21);
            this.lblKullaniciAd.TabIndex = 0;
            this.lblKullaniciAd.Text = "Hoş Geldiniz, [Kullanıcı]";

            // 
            // lblCo2
            // 
            this.lblCo2.AutoSize = true;
            this.lblCo2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCo2.ForeColor = System.Drawing.Color.FromArgb(2, 132, 199);
            this.lblCo2.Location = new System.Drawing.Point(270, 25);
            this.lblCo2.Name = "lblCo2";
            this.lblCo2.Size = new System.Drawing.Size(95, 15);
            this.lblCo2.TabIndex = 1;
            this.lblCo2.Text = "🌍 CO₂: 0.0 kg";

            // 
            // lblSu
            // 
            this.lblSu.AutoSize = true;
            this.lblSu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSu.ForeColor = System.Drawing.Color.FromArgb(13, 148, 136);
            this.lblSu.Location = new System.Drawing.Point(380, 25);
            this.lblSu.Name = "lblSu";
            this.lblSu.Size = new System.Drawing.Size(77, 15);
            this.lblSu.TabIndex = 2;
            this.lblSu.Text = "💧 Su: 0.0 L";

            // 
            // lblPuan
            // 
            this.lblPuan.AutoSize = true;
            this.lblPuan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPuan.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblPuan.Location = new System.Drawing.Point(475, 24);
            this.lblPuan.Name = "lblPuan";
            this.lblPuan.Size = new System.Drawing.Size(68, 17);
            this.lblPuan.TabIndex = 3;
            this.lblPuan.Text = "🌱 Puan: 0";

            // 
            // btnOdulRehberi
            // 
            this.btnOdulRehberi.BackColor = System.Drawing.Color.FromArgb(230, 126, 34);
            this.btnOdulRehberi.FlatAppearance.BorderSize = 0;
            this.btnOdulRehberi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOdulRehberi.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnOdulRehberi.ForeColor = System.Drawing.Color.White;
            this.btnOdulRehberi.Location = new System.Drawing.Point(565, 18);
            this.btnOdulRehberi.Name = "btnOdulRehberi";
            this.btnOdulRehberi.Size = new System.Drawing.Size(135, 30);
            this.btnOdulRehberi.TabIndex = 4;
            this.btnOdulRehberi.Text = "🎁 Puanla Ne Yapılır?";
            this.btnOdulRehberi.UseVisualStyleBackColor = false;
            this.btnOdulRehberi.Click += new System.EventHandler(this.btnOdulRehberi_Click);

            // 
            // btnCikis
            // 
            this.btnCikis.BackColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btnCikis.FlatAppearance.BorderSize = 0;
            this.btnCikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikis.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnCikis.ForeColor = System.Drawing.Color.White;
            this.btnCikis.Location = new System.Drawing.Point(715, 18);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(95, 30);
            this.btnCikis.TabIndex = 5;
            this.btnCikis.Text = "Çıkış Yap";
            this.btnCikis.UseVisualStyleBackColor = false;

            // 
            // panelTalepKarti
            // 
            this.panelTalepKarti.BackColor = System.Drawing.Color.White;
            this.panelTalepKarti.Controls.Add(this.lblTalepBaslik);
            this.panelTalepKarti.Controls.Add(this.lblAtikTuru);
            this.panelTalepKarti.Controls.Add(this.cmbAtikTuru);
            this.panelTalepKarti.Controls.Add(this.lblMiktar);
            this.panelTalepKarti.Controls.Add(this.rbAdet);
            this.panelTalepKarti.Controls.Add(this.rbKg);
            this.panelTalepKarti.Controls.Add(this.txtMiktar);
            this.panelTalepKarti.Controls.Add(this.lblNokta);
            this.panelTalepKarti.Controls.Add(this.cmbNokta);
            this.panelTalepKarti.Controls.Add(this.lblTahminiPuan);
            this.panelTalepKarti.Controls.Add(this.btnTalepOlustur);
            this.panelTalepKarti.Location = new System.Drawing.Point(20, 85);
            this.panelTalepKarti.Name = "panelTalepKarti";
            this.panelTalepKarti.Size = new System.Drawing.Size(260, 415);
            this.panelTalepKarti.TabIndex = 1;

            // 
            // lblTalepBaslik
            // 
            this.lblTalepBaslik.AutoSize = true;
            this.lblTalepBaslik.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTalepBaslik.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTalepBaslik.Location = new System.Drawing.Point(15, 15);
            this.lblTalepBaslik.Name = "lblTalepBaslik";
            this.lblTalepBaslik.Size = new System.Drawing.Size(126, 19);
            this.lblTalepBaslik.TabIndex = 0;
            this.lblTalepBaslik.Text = "Atık Teslim Talebi";

            // 
            // lblAtikTuru
            // 
            this.lblAtikTuru.AutoSize = true;
            this.lblAtikTuru.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblAtikTuru.ForeColor = System.Drawing.Color.DimGray;
            this.lblAtikTuru.Location = new System.Drawing.Point(15, 52);
            this.lblAtikTuru.Name = "lblAtikTuru";
            this.lblAtikTuru.Size = new System.Drawing.Size(57, 15);
            this.lblAtikTuru.TabIndex = 1;
            this.lblAtikTuru.Text = "Atık Türü";

            // 
            // cmbAtikTuru
            // 
            this.cmbAtikTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAtikTuru.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbAtikTuru.FormattingEnabled = true;
            this.cmbAtikTuru.Location = new System.Drawing.Point(15, 70);
            this.cmbAtikTuru.Name = "cmbAtikTuru";
            this.cmbAtikTuru.Size = new System.Drawing.Size(230, 23);
            this.cmbAtikTuru.TabIndex = 2;

            // 
            // lblMiktar
            // 
            this.lblMiktar.AutoSize = true;
            this.lblMiktar.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblMiktar.ForeColor = System.Drawing.Color.DimGray;
            this.lblMiktar.Location = new System.Drawing.Point(15, 110);
            this.lblMiktar.Name = "lblMiktar";
            this.lblMiktar.Size = new System.Drawing.Size(44, 15);
            this.lblMiktar.TabIndex = 3;
            this.lblMiktar.Text = "Miktar";

            // 
            // rbAdet
            // 
            this.rbAdet.AutoSize = true;
            this.rbAdet.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.rbAdet.Location = new System.Drawing.Point(105, 108);
            this.rbAdet.Name = "rbAdet";
            this.rbAdet.Size = new System.Drawing.Size(49, 19);
            this.rbAdet.TabIndex = 4;
            this.rbAdet.TabStop = true;
            this.rbAdet.Text = "Adet";
            this.rbAdet.UseVisualStyleBackColor = true;

            // 
            // rbKg
            // 
            this.rbKg.AutoSize = true;
            this.rbKg.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.rbKg.Location = new System.Drawing.Point(170, 108);
            this.rbKg.Name = "rbKg";
            this.rbKg.Size = new System.Drawing.Size(38, 19);
            this.rbKg.TabIndex = 5;
            this.rbKg.TabStop = true;
            this.rbKg.Text = "Kg";
            this.rbKg.UseVisualStyleBackColor = true;

            // 
            // txtMiktar
            // 
            this.txtMiktar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMiktar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtMiktar.Location = new System.Drawing.Point(15, 132);
            this.txtMiktar.Name = "txtMiktar";
            this.txtMiktar.PlaceholderText = "Önce birim (Adet/Kg) seçiniz...";
            this.txtMiktar.Size = new System.Drawing.Size(230, 24);
            this.txtMiktar.TabIndex = 6;

            // 
            // lblNokta
            // 
            this.lblNokta.AutoSize = true;
            this.lblNokta.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblNokta.ForeColor = System.Drawing.Color.DimGray;
            this.lblNokta.Location = new System.Drawing.Point(15, 175);
            this.lblNokta.Name = "lblNokta";
            this.lblNokta.Size = new System.Drawing.Size(86, 15);
            this.lblNokta.TabIndex = 7;
            this.lblNokta.Text = "Teslim Noktası";

            // 
            // cmbNokta
            // 
            this.cmbNokta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbNokta.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbNokta.FormattingEnabled = true;
            this.cmbNokta.Location = new System.Drawing.Point(15, 193);
            this.cmbNokta.Name = "cmbNokta";
            this.cmbNokta.Size = new System.Drawing.Size(230, 23);
            this.cmbNokta.TabIndex = 8;

            // 
            // lblTahminiPuan
            // 
            this.lblTahminiPuan.AutoSize = true;
            this.lblTahminiPuan.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblTahminiPuan.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblTahminiPuan.Location = new System.Drawing.Point(15, 310);
            this.lblTahminiPuan.Name = "lblTahminiPuan";
            this.lblTahminiPuan.Size = new System.Drawing.Size(139, 15);
            this.lblTahminiPuan.TabIndex = 9;
            this.lblTahminiPuan.Text = "🌱 Tahmini Kazanım: 0 P";

            // 
            // btnTalepOlustur
            // 
            this.btnTalepOlustur.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnTalepOlustur.FlatAppearance.BorderSize = 0;
            this.btnTalepOlustur.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTalepOlustur.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTalepOlustur.ForeColor = System.Drawing.Color.White;
            this.btnTalepOlustur.Location = new System.Drawing.Point(15, 335);
            this.btnTalepOlustur.Name = "btnTalepOlustur";
            this.btnTalepOlustur.Size = new System.Drawing.Size(230, 40);
            this.btnTalepOlustur.TabIndex = 10;
            this.btnTalepOlustur.Text = "+ Talep Oluştur";
            this.btnTalepOlustur.UseVisualStyleBackColor = false;

            // 
            // lblGecmisBaslik
            // 
            this.lblGecmisBaslik.AutoSize = true;
            this.lblGecmisBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblGecmisBaslik.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblGecmisBaslik.Location = new System.Drawing.Point(300, 85);
            this.lblGecmisBaslik.Name = "lblGecmisBaslik";
            this.lblGecmisBaslik.Size = new System.Drawing.Size(167, 20);
            this.lblGecmisBaslik.TabIndex = 2;
            this.lblGecmisBaslik.Text = "Teslimat Geçmişi Takibi";

            // 
            // dgvGecmis
            // 
            this.dgvGecmis.AllowUserToAddRows = false;
            this.dgvGecmis.AllowUserToDeleteRows = false;
            this.dgvGecmis.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGecmis.BackgroundColor = System.Drawing.Color.White;
            this.dgvGecmis.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvGecmis.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvGecmis.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGecmis.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTarih,
            this.colAtik,
            this.colMiktarGrid,
            this.colPuanGrid,
            this.colDurum});
            this.dgvGecmis.EnableHeadersVisualStyles = false;
            this.dgvGecmis.Location = new System.Drawing.Point(300, 115);
            this.dgvGecmis.MultiSelect = false;
            this.dgvGecmis.Name = "dgvGecmis";
            this.dgvGecmis.ReadOnly = true;
            this.dgvGecmis.RowHeadersVisible = false;
            this.dgvGecmis.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGecmis.Size = new System.Drawing.Size(510, 385);
            this.dgvGecmis.TabIndex = 3;

            // 
            // colTarih
            // 
            this.colTarih.HeaderText = "Tarih";
            this.colTarih.Name = "colTarih";
            this.colTarih.ReadOnly = true;

            // 
            // colAtik
            // 
            this.colAtik.HeaderText = "Atık Türü";
            this.colAtik.Name = "colAtik";
            this.colAtik.ReadOnly = true;

            // 
            // colMiktarGrid
            // 
            this.colMiktarGrid.HeaderText = "Miktar";
            this.colMiktarGrid.Name = "colMiktarGrid";
            this.colMiktarGrid.ReadOnly = true;

            // 
            // colPuanGrid
            // 
            this.colPuanGrid.HeaderText = "Puan";
            this.colPuanGrid.Name = "colPuanGrid";
            this.colPuanGrid.ReadOnly = true;

            // 
            // colDurum
            // 
            this.colDurum.HeaderText = "Durum";
            this.colDurum.Name = "colDurum";
            this.colDurum.ReadOnly = true;

            // 
            // OgrenciForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.ClientSize = new System.Drawing.Size(830, 520);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelTalepKarti);
            this.Controls.Add(this.lblGecmisBaslik);
            this.Controls.Add(this.dgvGecmis);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "OgrenciForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kampüs Sıfır Atık Takip Sistemi - Öğrenci Paneli";

            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelTalepKarti.ResumeLayout(false);
            this.panelTalepKarti.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGecmis)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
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