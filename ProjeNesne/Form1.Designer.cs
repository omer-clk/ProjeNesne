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
            label1 = new Label();
            txtKullaniciAdi = new Label();
            txtSifre = new Label();
            rbOgrenci = new RadioButton();
            rbAdmin = new RadioButton();
            button1 = new Button();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            button2 = new Button();
            button3 = new Button();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.DarkSlateBlue;
            label1.Location = new Point(30, 40);
            label1.Name = "label1";
            label1.Size = new Size(391, 21);
            label1.TabIndex = 0;
            label1.Text = "Kampüs Sıfır Atık ve Karbon Ayak İzi Takip Sistemi";
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.AutoSize = true;
            txtKullaniciAdi.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            txtKullaniciAdi.ForeColor = Color.DimGray;
            txtKullaniciAdi.Location = new Point(40, 110);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(146, 17);
            txtKullaniciAdi.TabIndex = 0;
            txtKullaniciAdi.Text = "Kullanıcı Adı / E-Posta";
            // 
            // txtSifre
            // 
            txtSifre.AutoSize = true;
            txtSifre.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            txtSifre.ForeColor = Color.DimGray;
            txtSifre.Location = new Point(40, 185);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(36, 17);
            txtSifre.TabIndex = 1;
            txtSifre.Text = "Şifre";
            // 
            // rbOgrenci
            // 
            rbOgrenci.AutoSize = true;
            rbOgrenci.ForeColor = Color.DimGray;
            rbOgrenci.Location = new Point(40, 255);
            rbOgrenci.Name = "rbOgrenci";
            rbOgrenci.Size = new Size(83, 25);
            rbOgrenci.TabIndex = 2;
            rbOgrenci.TabStop = true;
            rbOgrenci.Text = "Öğrenci";
            rbOgrenci.UseVisualStyleBackColor = true;
            // 
            // rbAdmin
            // 
            rbAdmin.AutoSize = true;
            rbAdmin.ForeColor = Color.DimGray;
            rbAdmin.Location = new Point(160, 255);
            rbAdmin.Name = "rbAdmin";
            rbAdmin.Size = new Size(74, 25);
            rbAdmin.TabIndex = 3;
            rbAdmin.TabStop = true;
            rbAdmin.Text = "Admin";
            rbAdmin.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.BackColor = Color.ForestGreen;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button1.ForeColor = Color.White;
            button1.Location = new Point(40, 305);
            button1.Name = "button1";
            button1.Size = new Size(370, 45);
            button1.TabIndex = 2;
            button1.Text = "Giriş Yap";
            button1.UseVisualStyleBackColor = false;
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Font = new Font("Segoe UI", 12F);
            textBox1.Location = new Point(40, 135);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(370, 29);
            textBox1.TabIndex = 2;
            // 
            // textBox2
            // 
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Font = new Font("Segoe UI", 12F);
            textBox2.Location = new Point(40, 210);
            textBox2.Name = "textBox2";
            textBox2.PasswordChar = '•';
            textBox2.Size = new Size(370, 29);
            textBox2.TabIndex = 4;
            // 
            // button2
            // 
            button2.BackColor = Color.IndianRed;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.Location = new Point(235, 365);
            button2.Name = "button2";
            button2.Size = new Size(175, 35);
            button2.TabIndex = 5;
            button2.Text = "Çıkış";
            button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.BackColor = Color.MidnightBlue;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            button3.ForeColor = Color.White;
            button3.Location = new Point(40, 365);
            button3.Name = "button3";
            button3.Size = new Size(175, 35);
            button3.TabIndex = 6;
            button3.Text = "Hakkında";
            button3.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(button3);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtKullaniciAdi);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(txtSifre);
            panel1.Controls.Add(textBox2);
            panel1.Controls.Add(rbOgrenci);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(rbAdmin);
            panel1.Controls.Add(button1);
            panel1.Location = new Point(50, 60);
            panel1.Name = "panel1";
            panel1.Size = new Size(450, 440);
            panel1.TabIndex = 2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightGray;
            ClientSize = new Size(550, 560);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 12F);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sıfır Atık Takip Sistemi";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label txtKullaniciAdi;
        private System.Windows.Forms.Label txtSifre;
        private System.Windows.Forms.RadioButton rbOgrenci;
        private System.Windows.Forms.RadioButton rbAdmin;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Panel panel1;
    }
}