using System;
using System.Drawing;
using System.Windows.Forms;

namespace ProjeNesne
{
    partial class AdminForm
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
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.lblGorevYeri = new System.Windows.Forms.Label();
            this.lblBekleyen = new System.Windows.Forms.Label();
            this.lblToplamCo2 = new System.Windows.Forms.Label();
            this.lblToplamSu = new System.Windows.Forms.Label();
            this.btnCikis = new System.Windows.Forms.Button();

            this.lblTabloBaslik = new System.Windows.Forms.Label();
            this.lblFiltre = new System.Windows.Forms.Label();
            this.cmbFiltre = new System.Windows.Forms.ComboBox();
            this.dgvTalepler = new System.Windows.Forms.DataGridView();
            this.colTalepNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOgrenci = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAtikTuru = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMiktar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNokta = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPuan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDurum = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.panelAltIslem = new System.Windows.Forms.Panel();
            this.lblSecimBilgi = new System.Windows.Forms.Label();
            this.btnOnayla = new System.Windows.Forms.Button();
            this.btnReddet = new System.Windows.Forms.Button();

            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTalepler)).BeginInit();
            this.panelAltIslem.SuspendLayout();
            this.SuspendLayout();

            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.White;
            this.panelHeader.Controls.Add(this.lblHeaderTitle);
            this.panelHeader.Controls.Add(this.lblGorevYeri);
            this.panelHeader.Controls.Add(this.lblBekleyen);
            this.panelHeader.Controls.Add(this.lblToplamCo2);
            this.panelHeader.Controls.Add(this.lblToplamSu);
            this.panelHeader.Controls.Add(this.btnCikis);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(830, 65);
            this.panelHeader.TabIndex = 0;

            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblHeaderTitle.Location = new System.Drawing.Point(20, 14);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(215, 21);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Atık Noktası Görevli Paneli";

            // 
            // lblGorevYeri
            // 
            this.lblGorevYeri.AutoSize = true;
            this.lblGorevYeri.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblGorevYeri.ForeColor = System.Drawing.Color.DimGray;
            this.lblGorevYeri.Location = new System.Drawing.Point(22, 38);
            this.lblGorevYeri.Name = "lblGorevYeri";
            this.lblGorevYeri.Size = new System.Drawing.Size(185, 13);
            this.lblGorevYeri.TabIndex = 1;
            this.lblGorevYeri.Text = "📍 Görev Yeri: Kampüs Ana Toplama";

            // 
            // lblBekleyen
            // 
            this.lblBekleyen.AutoSize = true;
            this.lblBekleyen.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBekleyen.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblBekleyen.Location = new System.Drawing.Point(290, 25);
            this.lblBekleyen.Name = "lblBekleyen";
            this.lblBekleyen.Size = new System.Drawing.Size(82, 15);
            this.lblBekleyen.TabIndex = 2;
            this.lblBekleyen.Text = "📦 Bekleyen: 0";

            // 
            // lblToplamCo2
            // 
            this.lblToplamCo2.AutoSize = true;
            this.lblToplamCo2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblToplamCo2.ForeColor = System.Drawing.Color.FromArgb(2, 132, 199);
            this.lblToplamCo2.Location = new System.Drawing.Point(410, 25);
            this.lblToplamCo2.Name = "lblToplamCo2";
            this.lblToplamCo2.Size = new System.Drawing.Size(117, 15);
            this.lblToplamCo2.TabIndex = 3;
            this.lblToplamCo2.Text = "🌍 Toplam CO₂: 0 kg";

            // 
            // lblToplamSu
            // 
            this.lblToplamSu.AutoSize = true;
            this.lblToplamSu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblToplamSu.ForeColor = System.Drawing.Color.FromArgb(13, 148, 136);
            this.lblToplamSu.Location = new System.Drawing.Point(555, 25);
            this.lblToplamSu.Name = "lblToplamSu";
            this.lblToplamSu.Size = new System.Drawing.Size(107, 15);
            this.lblToplamSu.TabIndex = 4;
            this.lblToplamSu.Text = "💧 Toplam Su: 0 L";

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
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);

            // 
            // lblTabloBaslik
            // 
            this.lblTabloBaslik.AutoSize = true;
            this.lblTabloBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTabloBaslik.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTabloBaslik.Location = new System.Drawing.Point(20, 85);
            this.lblTabloBaslik.Name = "lblTabloBaslik";
            this.lblTabloBaslik.Size = new System.Drawing.Size(209, 20);
            this.lblTabloBaslik.TabIndex = 1;
            this.lblTabloBaslik.Text = "Öğrenci Atık Teslim Talepleri";

            // 
            // lblFiltre
            // 
            this.lblFiltre.AutoSize = true;
            this.lblFiltre.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFiltre.ForeColor = System.Drawing.Color.DimGray;
            this.lblFiltre.Location = new System.Drawing.Point(545, 88);
            this.lblFiltre.Name = "lblFiltre";
            this.lblFiltre.Size = new System.Drawing.Size(84, 15);
            this.lblFiltre.TabIndex = 2;
            this.lblFiltre.Text = "Durum Filtresi:";

            // 
            // cmbFiltre
            // 
            this.cmbFiltre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltre.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbFiltre.FormattingEnabled = true;
            this.cmbFiltre.Items.AddRange(new object[] { "Tümü", "Beklemede", "Onaylandı", "Reddedildi" });
            this.cmbFiltre.Location = new System.Drawing.Point(635, 85);
            this.cmbFiltre.Name = "cmbFiltre";
            this.cmbFiltre.Size = new System.Drawing.Size(175, 23);
            this.cmbFiltre.TabIndex = 3;
            this.cmbFiltre.SelectedIndexChanged += new System.EventHandler(this.cmbFiltre_SelectedIndexChanged);

            // 
            // dgvTalepler
            // 
            this.dgvTalepler.AllowUserToAddRows = false;
            this.dgvTalepler.AllowUserToDeleteRows = false;
            this.dgvTalepler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTalepler.BackgroundColor = System.Drawing.Color.White;
            this.dgvTalepler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTalepler.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvTalepler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTalepler.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTalepNo,
            this.colOgrenci,
            this.colAtikTuru,
            this.colMiktar,
            this.colNokta,
            this.colPuan,
            this.colDurum});
            this.dgvTalepler.EnableHeadersVisualStyles = false;
            this.dgvTalepler.Location = new System.Drawing.Point(20, 118);
            this.dgvTalepler.MultiSelect = false;
            this.dgvTalepler.Name = "dgvTalepler";
            this.dgvTalepler.ReadOnly = true;
            this.dgvTalepler.RowHeadersVisible = false;
            this.dgvTalepler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTalepler.Size = new System.Drawing.Size(790, 310);
            this.dgvTalepler.TabIndex = 4;
            this.dgvTalepler.SelectionChanged += new System.EventHandler(this.dgvTalepler_SelectionChanged);

            // 
            // colTalepNo
            // 
            this.colTalepNo.HeaderText = "Talep No";
            this.colTalepNo.Name = "colTalepNo";
            this.colTalepNo.ReadOnly = true;

            // 
            // colOgrenci
            // 
            this.colOgrenci.HeaderText = "Öğrenci Adı";
            this.colOgrenci.Name = "colOgrenci";
            this.colOgrenci.ReadOnly = true;

            // 
            // colAtikTuru
            // 
            this.colAtikTuru.HeaderText = "Atık Türü";
            this.colAtikTuru.Name = "colAtikTuru";
            this.colAtikTuru.ReadOnly = true;

            // 
            // colMiktar
            // 
            this.colMiktar.HeaderText = "Miktar";
            this.colMiktar.Name = "colMiktar";
            this.colMiktar.ReadOnly = true;

            // 
            // colNokta
            // 
            this.colNokta.HeaderText = "Teslim Noktası";
            this.colNokta.Name = "colNokta";
            this.colNokta.ReadOnly = true;

            // 
            // colPuan
            // 
            this.colPuan.HeaderText = "Puan";
            this.colPuan.Name = "colPuan";
            this.colPuan.ReadOnly = true;

            // 
            // colDurum
            // 
            this.colDurum.HeaderText = "Durum";
            this.colDurum.Name = "colDurum";
            this.colDurum.ReadOnly = true;

            // 
            // panelAltIslem
            // 
            this.panelAltIslem.BackColor = System.Drawing.Color.White;
            this.panelAltIslem.Controls.Add(this.lblSecimBilgi);
            this.panelAltIslem.Controls.Add(this.btnOnayla);
            this.panelAltIslem.Controls.Add(this.btnReddet);
            this.panelAltIslem.Location = new System.Drawing.Point(20, 440);
            this.panelAltIslem.Name = "panelAltIslem";
            this.panelAltIslem.Size = new System.Drawing.Size(790, 60);
            this.panelAltIslem.TabIndex = 5;

            // 
            // lblSecimBilgi
            // 
            this.lblSecimBilgi.AutoSize = true;
            this.lblSecimBilgi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSecimBilgi.ForeColor = System.Drawing.Color.DimGray;
            this.lblSecimBilgi.Location = new System.Drawing.Point(15, 22);
            this.lblSecimBilgi.Name = "lblSecimBilgi";
            this.lblSecimBilgi.Size = new System.Drawing.Size(268, 15);
            this.lblSecimBilgi.TabIndex = 0;
            this.lblSecimBilgi.Text = "İşlem yapmak için yukarıdaki tablodan bir talep seçiniz.";

            // 
            // btnOnayla
            // 
            this.btnOnayla.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnOnayla.FlatAppearance.BorderSize = 0;
            this.btnOnayla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOnayla.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnOnayla.ForeColor = System.Drawing.Color.White;
            this.btnOnayla.Location = new System.Drawing.Point(540, 13);
            this.btnOnayla.Name = "btnOnayla";
            this.btnOnayla.Size = new System.Drawing.Size(115, 34);
            this.btnOnayla.TabIndex = 1;
            this.btnOnayla.Text = "✓ Talebi Onayla";
            this.btnOnayla.UseVisualStyleBackColor = false;
            this.btnOnayla.Click += new System.EventHandler(this.btnOnayla_Click);

            // 
            // btnReddet
            // 
            this.btnReddet.BackColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btnReddet.FlatAppearance.BorderSize = 0;
            this.btnReddet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReddet.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnReddet.ForeColor = System.Drawing.Color.White;
            this.btnReddet.Location = new System.Drawing.Point(665, 13);
            this.btnReddet.Name = "btnReddet";
            this.btnReddet.Size = new System.Drawing.Size(110, 34);
            this.btnReddet.TabIndex = 2;
            this.btnReddet.Text = "✕ Reddet";
            this.btnReddet.UseVisualStyleBackColor = false;
            this.btnReddet.Click += new System.EventHandler(this.btnReddet_Click);

            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.ClientSize = new System.Drawing.Size(830, 520);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.lblTabloBaslik);
            this.Controls.Add(this.lblFiltre);
            this.Controls.Add(this.cmbFiltre);
            this.Controls.Add(this.dgvTalepler);
            this.Controls.Add(this.panelAltIslem);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "AdminForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kampüs Sıfır Atık Takip Sistemi - Yönetici / Görevli Paneli";

            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTalepler)).EndInit();
            this.panelAltIslem.ResumeLayout(false);
            this.panelAltIslem.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblGorevYeri;
        private System.Windows.Forms.Label lblBekleyen;
        private System.Windows.Forms.Label lblToplamCo2;
        private System.Windows.Forms.Label lblToplamSu;
        private System.Windows.Forms.Button btnCikis;

        private System.Windows.Forms.Label lblTabloBaslik;
        private System.Windows.Forms.Label lblFiltre;
        private System.Windows.Forms.ComboBox cmbFiltre;
        private System.Windows.Forms.DataGridView dgvTalepler;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTalepNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOgrenci;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAtikTuru;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMiktar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNokta;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPuan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDurum;

        private System.Windows.Forms.Panel panelAltIslem;
        private System.Windows.Forms.Label lblSecimBilgi;
        private System.Windows.Forms.Button btnOnayla;
        private System.Windows.Forms.Button btnReddet;
    }
}