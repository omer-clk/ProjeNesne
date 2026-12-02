using System;
using System.Drawing;
using System.Windows.Forms;

namespace ProjeNesne
{
    partial class Form1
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
            panelCard = new Panel();
            lblTitle = new Label();
            btnTabGiris = new Button();
            btnTabKayit = new Button();
            pnlGiris = new Panel();
            lblGirisKullanici = new Label();
            lblGirisSifre = new Label();
            txtGirisSifre = new TextBox();
            btnGirisYap = new Button();
            txtGirisKullanici = new TextBox();
            pnlKayit = new Panel();
            lblKayitOgrNo = new Label();
            txtKayitOgrNo = new TextBox();
            lblKayitKullanici = new Label();
            txtKayitKullanici = new TextBox();
            btnNoKopyala = new Button();
            lblIpucu = new Label();
            lblKayitAdSoyad = new Label();
            txtKayitAdSoyad = new TextBox();
            lblKayitBolum = new Label();
            txtKayitBolum = new TextBox();
            lblKayitTel = new Label();
            txtKayitTel = new TextBox();
            lblKayitSifre = new Label();
            txtKayitSifre = new TextBox();
            btnKayitOl = new Button();
            panelCard.SuspendLayout();
            pnlGiris.SuspendLayout();
            pnlKayit.SuspendLayout();
            SuspendLayout();
            // 
            // panelCard
            // 
            panelCard.BackColor = Color.White;
            panelCard.Controls.Add(lblTitle);
            panelCard.Controls.Add(btnTabGiris);
            panelCard.Controls.Add(btnTabKayit);
            panelCard.Controls.Add(pnlKayit);
            panelCard.Controls.Add(pnlGiris);
            panelCard.Location = new Point(40, 25);
            panelCard.Name = "panelCard";
            panelCard.Size = new Size(380, 560);
            panelCard.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(46, 125, 50);
            lblTitle.Location = new Point(68, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(225, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Kampüs Sıfır Atık Sistemi";
            // 
            // btnTabGiris
            // 
            btnTabGiris.BackColor = Color.FromArgb(240, 244, 241);
            btnTabGiris.FlatAppearance.BorderSize = 0;
            btnTabGiris.FlatStyle = FlatStyle.Flat;
            btnTabGiris.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTabGiris.ForeColor = Color.FromArgb(46, 125, 50);
            btnTabGiris.Location = new Point(30, 55);
            btnTabGiris.Name = "btnTabGiris";
            btnTabGiris.Size = new Size(155, 36);
            btnTabGiris.TabIndex = 1;
            btnTabGiris.Text = "Giriş Yap";
            btnTabGiris.UseVisualStyleBackColor = false;
            btnTabGiris.Click += btnTabGiris_Click;
            // 
            // btnTabKayit
            // 
            btnTabKayit.BackColor = Color.White;
            btnTabKayit.FlatAppearance.BorderSize = 0;
            btnTabKayit.FlatStyle = FlatStyle.Flat;
            btnTabKayit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTabKayit.ForeColor = Color.DimGray;
            btnTabKayit.Location = new Point(195, 55);
            btnTabKayit.Name = "btnTabKayit";
            btnTabKayit.Size = new Size(155, 36);
            btnTabKayit.TabIndex = 2;
            btnTabKayit.Text = "Kayıt Ol";
            btnTabKayit.UseVisualStyleBackColor = false;
            btnTabKayit.Click += btnTabKayit_Click;
            // 
            // pnlGiris
            // 
            pnlGiris.Controls.Add(lblGirisKullanici);
            pnlGiris.Controls.Add(lblGirisSifre);
            pnlGiris.Controls.Add(txtGirisSifre);
            pnlGiris.Controls.Add(btnGirisYap);
            pnlGiris.Controls.Add(txtGirisKullanici);
            pnlGiris.Location = new Point(20, 100);
            pnlGiris.Name = "pnlGiris";
            pnlGiris.Size = new Size(340, 440);
            pnlGiris.TabIndex = 3;
            // 
            // lblGirisKullanici
            // 
            lblGirisKullanici.AutoSize = true;
            lblGirisKullanici.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblGirisKullanici.ForeColor = Color.DimGray;
            lblGirisKullanici.Location = new Point(15, 30);
            lblGirisKullanici.Name = "lblGirisKullanici";
            lblGirisKullanici.Size = new Size(74, 15);
            lblGirisKullanici.TabIndex = 0;
            lblGirisKullanici.Text = "Kullanıcı Adı";
            // 
            // lblGirisSifre
            // 
            lblGirisSifre.AutoSize = true;
            lblGirisSifre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblGirisSifre.ForeColor = Color.DimGray;
            lblGirisSifre.Location = new Point(15, 95);
            lblGirisSifre.Name = "lblGirisSifre";
            lblGirisSifre.Size = new Size(34, 15);
            lblGirisSifre.TabIndex = 2;
            lblGirisSifre.Text = "Şifre";
            // 
            // txtGirisSifre
            // 
            txtGirisSifre.BorderStyle = BorderStyle.FixedSingle;
            txtGirisSifre.Font = new Font("Segoe UI", 10.5F);
            txtGirisSifre.Location = new Point(15, 115);
            txtGirisSifre.Name = "txtGirisSifre";
            txtGirisSifre.PasswordChar = '●';
            txtGirisSifre.Size = new Size(310, 26);
            txtGirisSifre.TabIndex = 3;
            // 
            // btnGirisYap
            // 
            btnGirisYap.BackColor = Color.FromArgb(46, 125, 50);
            btnGirisYap.FlatAppearance.BorderSize = 0;
            btnGirisYap.FlatStyle = FlatStyle.Flat;
            btnGirisYap.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnGirisYap.ForeColor = Color.White;
            btnGirisYap.Location = new Point(15, 175);
            btnGirisYap.Name = "btnGirisYap";
            btnGirisYap.Size = new Size(310, 42);
            btnGirisYap.TabIndex = 4;
            btnGirisYap.Text = "Giriş Yap";
            btnGirisYap.UseVisualStyleBackColor = false;
            btnGirisYap.Click += btnGirisYap_Click;
            // 
            // txtGirisKullanici
            // 
            txtGirisKullanici.BorderStyle = BorderStyle.FixedSingle;
            txtGirisKullanici.Font = new Font("Segoe UI", 10.5F);
            txtGirisKullanici.Location = new Point(15, 50);
            txtGirisKullanici.Name = "txtGirisKullanici";
            txtGirisKullanici.Size = new Size(310, 26);
            txtGirisKullanici.TabIndex = 1;
            // 
            // pnlKayit
            // 
            pnlKayit.Controls.Add(lblKayitOgrNo);
            pnlKayit.Controls.Add(txtKayitOgrNo);
            pnlKayit.Controls.Add(lblKayitKullanici);
            pnlKayit.Controls.Add(txtKayitKullanici);
            pnlKayit.Controls.Add(btnNoKopyala);
            pnlKayit.Controls.Add(lblIpucu);
            pnlKayit.Controls.Add(lblKayitAdSoyad);
            pnlKayit.Controls.Add(txtKayitAdSoyad);
            pnlKayit.Controls.Add(lblKayitBolum);
            pnlKayit.Controls.Add(txtKayitBolum);
            pnlKayit.Controls.Add(lblKayitTel);
            pnlKayit.Controls.Add(txtKayitTel);
            pnlKayit.Controls.Add(lblKayitSifre);
            pnlKayit.Controls.Add(txtKayitSifre);
            pnlKayit.Controls.Add(btnKayitOl);
            pnlKayit.Location = new Point(20, 100);
            pnlKayit.Name = "pnlKayit";
            pnlKayit.Size = new Size(340, 450);
            pnlKayit.TabIndex = 4;
            pnlKayit.Visible = false;
            // 
            // lblKayitOgrNo
            // 
            lblKayitOgrNo.AutoSize = true;
            lblKayitOgrNo.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblKayitOgrNo.ForeColor = Color.DimGray;
            lblKayitOgrNo.Location = new Point(15, 6);
            lblKayitOgrNo.Name = "lblKayitOgrNo";
            lblKayitOgrNo.Size = new Size(70, 15);
            lblKayitOgrNo.TabIndex = 0;
            lblKayitOgrNo.Text = "Öğrenci No";
            // 
            // txtKayitOgrNo
            // 
            txtKayitOgrNo.BorderStyle = BorderStyle.FixedSingle;
            txtKayitOgrNo.Font = new Font("Segoe UI", 9.5F);
            txtKayitOgrNo.Location = new Point(15, 23);
            txtKayitOgrNo.Name = "txtKayitOgrNo";
            txtKayitOgrNo.Size = new Size(310, 24);
            txtKayitOgrNo.TabIndex = 1;
            // 
            // lblKayitKullanici
            // 
            lblKayitKullanici.AutoSize = true;
            lblKayitKullanici.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblKayitKullanici.ForeColor = Color.DimGray;
            lblKayitKullanici.Location = new Point(15, 53);
            lblKayitKullanici.Name = "lblKayitKullanici";
            lblKayitKullanici.Size = new Size(74, 15);
            lblKayitKullanici.TabIndex = 2;
            lblKayitKullanici.Text = "Kullanıcı Adı";
            // 
            // txtKayitKullanici
            // 
            txtKayitKullanici.BorderStyle = BorderStyle.FixedSingle;
            txtKayitKullanici.Font = new Font("Segoe UI", 9.5F);
            txtKayitKullanici.Location = new Point(15, 70);
            txtKayitKullanici.Name = "txtKayitKullanici";
            txtKayitKullanici.Size = new Size(200, 24);
            txtKayitKullanici.TabIndex = 3;
            // 
            // btnNoKopyala
            // 
            btnNoKopyala.BackColor = Color.FromArgb(235, 242, 236);
            btnNoKopyala.FlatAppearance.BorderSize = 0;
            btnNoKopyala.FlatStyle = FlatStyle.Flat;
            btnNoKopyala.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnNoKopyala.ForeColor = Color.FromArgb(46, 125, 50);
            btnNoKopyala.Location = new Point(220, 70);
            btnNoKopyala.Name = "btnNoKopyala";
            btnNoKopyala.Size = new Size(105, 24);
            btnNoKopyala.TabIndex = 4;
            btnNoKopyala.Text = "📋 No'yu Kullan";
            btnNoKopyala.UseVisualStyleBackColor = false;
            btnNoKopyala.Click += btnNoKopyala_Click;
            // 
            // lblIpucu
            // 
            lblIpucu.AutoSize = true;
            lblIpucu.Font = new Font("Segoe UI", 7.2F);
            lblIpucu.ForeColor = Color.Gray;
            lblIpucu.Location = new Point(15, 96);
            lblIpucu.Name = "lblIpucu";
            lblIpucu.Size = new Size(253, 12);
            lblIpucu.TabIndex = 5;
            lblIpucu.Text = "* Kullanıcı adınızı öğrenci numaranızla aynı yapabilirsiniz.";
            // 
            // lblKayitAdSoyad
            // 
            lblKayitAdSoyad.AutoSize = true;
            lblKayitAdSoyad.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblKayitAdSoyad.ForeColor = Color.DimGray;
            lblKayitAdSoyad.Location = new Point(15, 114);
            lblKayitAdSoyad.Name = "lblKayitAdSoyad";
            lblKayitAdSoyad.Size = new Size(58, 15);
            lblKayitAdSoyad.TabIndex = 6;
            lblKayitAdSoyad.Text = "Ad Soyad";
            // 
            // txtKayitAdSoyad
            // 
            txtKayitAdSoyad.BorderStyle = BorderStyle.FixedSingle;
            txtKayitAdSoyad.Font = new Font("Segoe UI", 9.5F);
            txtKayitAdSoyad.Location = new Point(15, 131);
            txtKayitAdSoyad.Name = "txtKayitAdSoyad";
            txtKayitAdSoyad.Size = new Size(310, 24);
            txtKayitAdSoyad.TabIndex = 7;
            // 
            // lblKayitBolum
            // 
            lblKayitBolum.AutoSize = true;
            lblKayitBolum.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblKayitBolum.ForeColor = Color.DimGray;
            lblKayitBolum.Location = new Point(15, 161);
            lblKayitBolum.Name = "lblKayitBolum";
            lblKayitBolum.Size = new Size(43, 15);
            lblKayitBolum.TabIndex = 8;
            lblKayitBolum.Text = "Bölüm";
            // 
            // txtKayitBolum
            // 
            txtKayitBolum.BorderStyle = BorderStyle.FixedSingle;
            txtKayitBolum.Font = new Font("Segoe UI", 9.5F);
            txtKayitBolum.Location = new Point(15, 178);
            txtKayitBolum.Name = "txtKayitBolum";
            txtKayitBolum.PlaceholderText = "Örn: Bilişim Sistemleri Mühendisliği";
            txtKayitBolum.Size = new Size(310, 24);
            txtKayitBolum.TabIndex = 9;
            // 
            // lblKayitTel
            // 
            lblKayitTel.AutoSize = true;
            lblKayitTel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblKayitTel.ForeColor = Color.DimGray;
            lblKayitTel.Location = new Point(15, 208);
            lblKayitTel.Name = "lblKayitTel";
            lblKayitTel.Size = new Size(68, 15);
            lblKayitTel.TabIndex = 10;
            lblKayitTel.Text = "Telefon No";
            // 
            // txtKayitTel
            // 
            txtKayitTel.BorderStyle = BorderStyle.FixedSingle;
            txtKayitTel.Font = new Font("Segoe UI", 9.5F);
            txtKayitTel.Location = new Point(15, 225);
            txtKayitTel.Name = "txtKayitTel";
            txtKayitTel.PlaceholderText = "05XX XXX XX XX";
            txtKayitTel.Size = new Size(310, 24);
            txtKayitTel.TabIndex = 11;
            // 
            // lblKayitSifre
            // 
            lblKayitSifre.AutoSize = true;
            lblKayitSifre.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblKayitSifre.ForeColor = Color.DimGray;
            lblKayitSifre.Location = new Point(15, 255);
            lblKayitSifre.Name = "lblKayitSifre";
            lblKayitSifre.Size = new Size(34, 15);
            lblKayitSifre.TabIndex = 12;
            lblKayitSifre.Text = "Şifre";
            // 
            // txtKayitSifre
            // 
            txtKayitSifre.BorderStyle = BorderStyle.FixedSingle;
            txtKayitSifre.Font = new Font("Segoe UI", 9.5F);
            txtKayitSifre.Location = new Point(15, 272);
            txtKayitSifre.Name = "txtKayitSifre";
            txtKayitSifre.PasswordChar = '●';
            txtKayitSifre.Size = new Size(310, 24);
            txtKayitSifre.TabIndex = 13;
            // 
            // btnKayitOl
            // 
            btnKayitOl.BackColor = Color.FromArgb(46, 125, 50);
            btnKayitOl.FlatAppearance.BorderSize = 0;
            btnKayitOl.FlatStyle = FlatStyle.Flat;
            btnKayitOl.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnKayitOl.ForeColor = Color.White;
            btnKayitOl.Location = new Point(15, 312);
            btnKayitOl.Name = "btnKayitOl";
            btnKayitOl.Size = new Size(310, 38);
            btnKayitOl.TabIndex = 14;
            btnKayitOl.Text = "Hesap Oluştur";
            btnKayitOl.UseVisualStyleBackColor = false;
            btnKayitOl.Click += btnKayitOl_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(460, 620);
            Controls.Add(panelCard);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Giriş Paneli - Kampüs Sıfır Atık";
            panelCard.ResumeLayout(false);
            panelCard.PerformLayout();
            pnlGiris.ResumeLayout(false);
            pnlGiris.PerformLayout();
            pnlKayit.ResumeLayout(false);
            pnlKayit.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelCard;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnTabGiris;
        private System.Windows.Forms.Button btnTabKayit;

        private System.Windows.Forms.Panel pnlGiris;
        private System.Windows.Forms.Label lblGirisKullanici;
        private System.Windows.Forms.TextBox txtGirisKullanici;
        private System.Windows.Forms.Label lblGirisSifre;
        private System.Windows.Forms.TextBox txtGirisSifre;
        private System.Windows.Forms.Button btnGirisYap;

        private System.Windows.Forms.Panel pnlKayit;
        private System.Windows.Forms.Label lblKayitOgrNo;
        private System.Windows.Forms.TextBox txtKayitOgrNo;
        private System.Windows.Forms.Label lblKayitKullanici;
        private System.Windows.Forms.TextBox txtKayitKullanici;
        private System.Windows.Forms.Button btnNoKopyala;
        private System.Windows.Forms.Label lblIpucu;
        private System.Windows.Forms.Label lblKayitAdSoyad;
        private System.Windows.Forms.TextBox txtKayitAdSoyad;
        private System.Windows.Forms.Label lblKayitBolum;
        private System.Windows.Forms.TextBox txtKayitBolum;
        private System.Windows.Forms.Label lblKayitTel;
        private System.Windows.Forms.TextBox txtKayitTel;
        private System.Windows.Forms.Label lblKayitSifre;
        private System.Windows.Forms.TextBox txtKayitSifre;
        private System.Windows.Forms.Button btnKayitOl;
    }
}