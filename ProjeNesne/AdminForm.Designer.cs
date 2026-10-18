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
            System.Windows.Forms.DataGridViewCellStyle dgvHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvDefaultStyle = new System.Windows.Forms.DataGridViewCellStyle();

            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblAdminBaslik = new System.Windows.Forms.Label();
            this.lblToplamIslem = new System.Windows.Forms.Label();
            this.lblToplamCo2 = new System.Windows.Forms.Label();
            this.lblToplamSu = new System.Windows.Forms.Label();
            this.btnCikis = new System.Windows.Forms.Button();

            this.lblTabloBaslik = new System.Windows.Forms.Label();
            this.lblFiltre = new System.Windows.Forms.Label();
            this.cmbFiltre = new System.Windows.Forms.ComboBox();

            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOgrenci = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAtikTuru = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMiktar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNokta = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPuan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDurum = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.panelIslem = new System.Windows.Forms.Panel();
            this.lblIslemBilgi = new System.Windows.Forms.Label();
            this.btnOnayla = new System.Windows.Forms.Button();
            this.btnReddet = new System.Windows.Forms.Button();

            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panelIslem.SuspendLayout();
            this.SuspendLayout();

            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.White;
            this.panelHeader.Controls.Add(this.lblAdminBaslik);
            this.panelHeader.Controls.Add(this.lblToplamIslem);
            this.panelHeader.Controls.Add(this.lblToplamCo2);
            this.panelHeader.Controls.Add(this.lblToplamSu);
            this.panelHeader.Controls.Add(this.btnCikis);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(960, 75);
            this.panelHeader.TabIndex = 0;

            // 
            // lblAdminBaslik
            // 
            this.lblAdminBaslik.AutoSize = true;
            this.lblAdminBaslik.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblAdminBaslik.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblAdminBaslik.Location = new System.Drawing.Point(25, 25);
            this.lblAdminBaslik.Name = "lblAdminBaslik";
            this.lblAdminBaslik.Size = new System.Drawing.Size(245, 23);
            this.lblAdminBaslik.TabIndex = 0;
            this.lblAdminBaslik.Text = "Atık Noktası Görevli Paneli";

            // 
            // lblToplamIslem
            // 
            this.lblToplamIslem.AutoSize = true;
            this.lblToplamIslem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblToplamIslem.ForeColor = System.Drawing.Color.DimGray;
            this.lblToplamIslem.Location = new System.Drawing.Point(340, 28);
            this.lblToplamIslem.Name = "lblToplamIslem";
            this.lblToplamIslem.Size = new System.Drawing.Size(120, 17);
            this.lblToplamIslem.TabIndex = 1;
            this.lblToplamIslem.Text = "📦 Bekleyen: 0";

            // 
            // lblToplamCo2
            // 
            this.lblToplamCo2.AutoSize = true;
            this.lblToplamCo2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblToplamCo2.ForeColor = System.Drawing.Color.FromArgb(41, 128, 185);
            this.lblToplamCo2.Location = new System.Drawing.Point(480, 28);
            this.lblToplamCo2.Name = "lblToplamCo2";
            this.lblToplamCo2.Size = new System.Drawing.Size(140, 17);
            this.lblToplamCo2.TabIndex = 2;
            this.lblToplamCo2.Text = "🌍 Toplam CO₂: 0 kg";

            // 
            // lblToplamSu
            // 
            this.lblToplamSu.AutoSize = true;
            this.lblToplamSu.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblToplamSu.ForeColor = System.Drawing.Color.FromArgb(22, 160, 133);
            this.lblToplamSu.Location = new System.Drawing.Point(640, 28);
            this.lblToplamSu.Name = "lblToplamSu";
            this.lblToplamSu.Size = new System.Drawing.Size(130, 17);
            this.lblToplamSu.TabIndex = 3;
            this.lblToplamSu.Text = "💧 Toplam Su: 0 L";

            // 
            // btnCikis
            // 
            this.btnCikis.BackColor = System.Drawing.Color.IndianRed;
            this.btnCikis.FlatAppearance.BorderSize = 0;
            this.btnCikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikis.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCikis.ForeColor = System.Drawing.Color.White;
            this.btnCikis.Location = new System.Drawing.Point(825, 20);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(110, 35);
            this.btnCikis.TabIndex = 4;
            this.btnCikis.Text = "Çıkış Yap";
            this.btnCikis.UseVisualStyleBackColor = false;

            // 
            // lblTabloBaslik
            // 
            this.lblTabloBaslik.AutoSize = true;
            this.lblTabloBaslik.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblTabloBaslik.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblTabloBaslik.Location = new System.Drawing.Point(25, 98);
            this.lblTabloBaslik.Name = "lblTabloBaslik";
            this.lblTabloBaslik.Size = new System.Drawing.Size(210, 21);
            this.lblTabloBaslik.TabIndex = 1;
            this.lblTabloBaslik.Text = "Öğrenci Atık Teslim Talepleri";

            // 
            // lblFiltre
            // 
            this.lblFiltre.AutoSize = true;
            this.lblFiltre.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFiltre.ForeColor = System.Drawing.Color.DimGray;
            this.lblFiltre.Location = new System.Drawing.Point(675, 101);
            this.lblFiltre.Name = "lblFiltre";
            this.lblFiltre.Size = new System.Drawing.Size(95, 17);
            this.lblFiltre.TabIndex = 2;
            this.lblFiltre.Text = "Durum Filtresi:";

            // 
            // cmbFiltre
            // 
            this.cmbFiltre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltre.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbFiltre.FormattingEnabled = true;
            this.cmbFiltre.Items.AddRange(new object[] { "Tümü", "Beklemede", "Onaylandı", "Reddedildi" });
            this.cmbFiltre.Location = new System.Drawing.Point(775, 97);
            this.cmbFiltre.Name = "cmbFiltre";
            this.cmbFiltre.Size = new System.Drawing.Size(160, 25);
            this.cmbFiltre.TabIndex = 3;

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
            dgvHeaderStyle.BackColor = System.Drawing.Color.FromArgb(33, 43, 54);
            dgvHeaderStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            dgvHeaderStyle.ForeColor = System.Drawing.Color.White;
            dgvHeaderStyle.Padding = new System.Windows.Forms.Padding(4);
            dgvHeaderStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dgvHeaderStyle;
            this.dataGridView1.ColumnHeadersHeight = 38;
            this.dataGridView1.EnableHeadersVisualStyles = false;

            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colId,
                this.colOgrenci,
                this.colAtikTuru,
                this.colMiktar,
                this.colNokta,
                this.colPuan,
                this.colDurum
            });

            dgvDefaultStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dgvDefaultStyle.BackColor = System.Drawing.Color.White;
            dgvDefaultStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dgvDefaultStyle.ForeColor = System.Drawing.Color.FromArgb(50, 50, 50);
            dgvDefaultStyle.SelectionBackColor = System.Drawing.Color.FromArgb(230, 240, 250);
            dgvDefaultStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.dataGridView1.DefaultCellStyle = dgvDefaultStyle;

            this.dataGridView1.GridColor = System.Drawing.Color.FromArgb(235, 238, 240);
            this.dataGridView1.Location = new System.Drawing.Point(25, 130);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowTemplate.Height = 34;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(910, 310);
            this.dataGridView1.TabIndex = 4;

            // 
            // Tablo Kolonları
            // 
            this.colId.HeaderText = "Talep No";
            this.colId.Name = "colId";
            this.colId.FillWeight = 60F;

            this.colOgrenci.HeaderText = "Öğrenci Adı";
            this.colOgrenci.Name = "colOgrenci";

            this.colAtikTuru.HeaderText = "Atık Türü";
            this.colAtikTuru.Name = "colAtikTuru";

            this.colMiktar.HeaderText = "Miktar";
            this.colMiktar.Name = "colMiktar";
            this.colMiktar.FillWeight = 75F;

            this.colNokta.HeaderText = "Teslim Noktası";
            this.colNokta.Name = "colNokta";
            this.colNokta.FillWeight = 130F;

            this.colPuan.HeaderText = "Puan";
            this.colPuan.Name = "colPuan";
            this.colPuan.FillWeight = 65F;

            this.colDurum.HeaderText = "Durum";
            this.colDurum.Name = "colDurum";
            this.colDurum.FillWeight = 85F;

            // 
            // panelIslem (Alt Onay/Red Barı)
            // 
            this.panelIslem.BackColor = System.Drawing.Color.White;
            this.panelIslem.Controls.Add(this.lblIslemBilgi);
            this.panelIslem.Controls.Add(this.btnOnayla);
            this.panelIslem.Controls.Add(this.btnReddet);
            this.panelIslem.Location = new System.Drawing.Point(25, 455);
            this.panelIslem.Name = "panelIslem";
            this.panelIslem.Size = new System.Drawing.Size(910, 65);
            this.panelIslem.TabIndex = 5;

            // 
            // lblIslemBilgi
            // 
            this.lblIslemBilgi.AutoSize = true;
            this.lblIslemBilgi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblIslemBilgi.ForeColor = System.Drawing.Color.DimGray;
            this.lblIslemBilgi.Location = new System.Drawing.Point(20, 23);
            this.lblIslemBilgi.Name = "lblIslemBilgi";
            this.lblIslemBilgi.Size = new System.Drawing.Size(365, 17);
            this.lblIslemBilgi.TabIndex = 0;
            this.lblIslemBilgi.Text = "İşlem yapmak için yukarıdaki tablodan bir teslimat talebi seçiniz.";

            // 
            // btnOnayla
            // 
            this.btnOnayla.BackColor = System.Drawing.Color.ForestGreen;
            this.btnOnayla.FlatAppearance.BorderSize = 0;
            this.btnOnayla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOnayla.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnOnayla.ForeColor = System.Drawing.Color.White;
            this.btnOnayla.Location = new System.Drawing.Point(595, 13);
            this.btnOnayla.Name = "btnOnayla";
            this.btnOnayla.Size = new System.Drawing.Size(145, 38);
            this.btnOnayla.TabIndex = 1;
            this.btnOnayla.Text = "✓ Talebi Onayla";
            this.btnOnayla.UseVisualStyleBackColor = false;

            // 
            // btnReddet
            // 
            this.btnReddet.BackColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btnReddet.FlatAppearance.BorderSize = 0;
            this.btnReddet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReddet.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnReddet.ForeColor = System.Drawing.Color.White;
            this.btnReddet.Location = new System.Drawing.Point(750, 13);
            this.btnReddet.Name = "btnReddet";
            this.btnReddet.Size = new System.Drawing.Size(145, 38);
            this.btnReddet.TabIndex = 2;
            this.btnReddet.Text = "✕ Reddet";
            this.btnReddet.UseVisualStyleBackColor = false;

            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.ClientSize = new System.Drawing.Size(960, 545);
            this.Controls.Add(this.panelIslem);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.cmbFiltre);
            this.Controls.Add(this.lblFiltre);
            this.Controls.Add(this.lblTabloBaslik);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "AdminForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kampüs Sıfır Atık Takip Sistemi - Yönetici / Görevli Paneli";

            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panelIslem.ResumeLayout(false);
            this.panelIslem.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblAdminBaslik;
        private System.Windows.Forms.Label lblToplamIslem;
        private System.Windows.Forms.Label lblToplamCo2;
        private System.Windows.Forms.Label lblToplamSu;
        private System.Windows.Forms.Button btnCikis;

        private System.Windows.Forms.Label lblTabloBaslik;
        private System.Windows.Forms.Label lblFiltre;
        private System.Windows.Forms.ComboBox cmbFiltre;

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOgrenci;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAtikTuru;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMiktar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNokta;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPuan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDurum;

        private System.Windows.Forms.Panel panelIslem;
        private System.Windows.Forms.Label lblIslemBilgi;
        private System.Windows.Forms.Button btnOnayla;
        private System.Windows.Forms.Button btnReddet;
    }
}