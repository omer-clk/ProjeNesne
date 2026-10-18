namespace ProjeNesne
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
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            button1 = new Button();
            rbAdmin = new RadioButton();
            rbOgrenci = new RadioButton();
            txtSifre = new Label();
            txtKullaniciAdi = new Label();
            label1 = new Label();
            button2 = new Button();
            button3 = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.PapayaWhip;
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(776, 426);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Login";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.PaleGreen;
            groupBox2.Controls.Add(button3);
            groupBox2.Controls.Add(button2);
            groupBox2.Controls.Add(textBox2);
            groupBox2.Controls.Add(textBox1);
            groupBox2.Controls.Add(button1);
            groupBox2.Controls.Add(rbAdmin);
            groupBox2.Controls.Add(rbOgrenci);
            groupBox2.Controls.Add(txtSifre);
            groupBox2.Controls.Add(txtKullaniciAdi);
            groupBox2.Location = new Point(200, 59);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(327, 275);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Login Panel";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(157, 96);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(139, 23);
            textBox2.TabIndex = 4;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(157, 62);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(139, 23);
            textBox1.TabIndex = 2;
            // 
            // button1
            // 
            button1.BackColor = Color.ForestGreen;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button1.Location = new Point(205, 174);
            button1.Name = "button1";
            button1.Size = new Size(91, 48);
            button1.TabIndex = 2;
            button1.Text = "Giriş Yap";
            button1.UseVisualStyleBackColor = false;
            // 
            // rbAdmin
            // 
            rbAdmin.AutoSize = true;
            rbAdmin.Location = new Point(235, 131);
            rbAdmin.Name = "rbAdmin";
            rbAdmin.Size = new Size(61, 19);
            rbAdmin.TabIndex = 3;
            rbAdmin.TabStop = true;
            rbAdmin.Text = "Admin";
            rbAdmin.UseVisualStyleBackColor = true;
            // 
            // rbOgrenci
            // 
            rbOgrenci.AutoSize = true;
            rbOgrenci.Location = new Point(157, 131);
            rbOgrenci.Name = "rbOgrenci";
            rbOgrenci.Size = new Size(67, 19);
            rbOgrenci.TabIndex = 2;
            rbOgrenci.TabStop = true;
            rbOgrenci.Text = "Öğrenci";
            rbOgrenci.UseVisualStyleBackColor = true;
            // 
            // txtSifre
            // 
            txtSifre.AutoSize = true;
            txtSifre.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            txtSifre.Location = new Point(111, 96);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(40, 15);
            txtSifre.TabIndex = 1;
            txtSifre.Text = "Şifre :";
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.AutoSize = true;
            txtKullaniciAdi.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            txtKullaniciAdi.Location = new Point(22, 65);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(129, 15);
            txtKullaniciAdi.TabIndex = 0;
            txtKullaniciAdi.Text = "Kullanıcı Adı/ E-Posta :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(172, 19);
            label1.Name = "label1";
            label1.Size = new Size(391, 21);
            label1.TabIndex = 0;
            label1.Text = "Kampüs Sıfır Atık ve Karbon Ayak İzi Takip Sistemi";
            label1.Click += label1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Red;
            button2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button2.Location = new Point(108, 174);
            button2.Name = "button2";
            button2.Size = new Size(91, 48);
            button2.TabIndex = 5;
            button2.Text = "Çıkış";
            button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.BackColor = Color.Blue;
            button3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button3.Location = new Point(11, 174);
            button3.Name = "button3";
            button3.Size = new Size(91, 48);
            button3.TabIndex = 6;
            button3.Text = "Hakkında";
            button3.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(732, 450);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "LoginForm";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private GroupBox groupBox2;
        private Label txtSifre;
        private Label txtKullaniciAdi;
        private TextBox textBox2;
        private TextBox textBox1;
        private Button button1;
        private RadioButton rbAdmin;
        private RadioButton rbOgrenci;
        private Button button3;
        private Button button2;
    }
}
