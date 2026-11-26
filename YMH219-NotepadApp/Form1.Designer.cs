namespace YMH219_NotepadApp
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
            txtArama = new TextBox();
            lstNotlar = new ListBox();
            label1 = new Label();
            label2 = new Label();
            txtBaslik = new TextBox();
            rtbIcerik = new RichTextBox();
            lblTarih = new Label();
            btnYeni = new Button();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnDisaAktar = new Button();
            SuspendLayout();
            // 
            // txtArama
            // 
            txtArama.Location = new Point(3, 12);
            txtArama.Name = "txtArama";
            txtArama.Size = new Size(150, 31);
            txtArama.TabIndex = 0;
            txtArama.TextChanged += lstNotlar_SelectedIndexChanged;
            // 
            // lstNotlar
            // 
            lstNotlar.FormattingEnabled = true;
            lstNotlar.Location = new Point(3, 86);
            lstNotlar.Name = "lstNotlar";
            lstNotlar.Size = new Size(356, 304);
            lstNotlar.TabIndex = 1;
            lstNotlar.SelectedIndexChanged += lstNotlar_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 46);
            label1.Name = "label1";
            label1.Size = new Size(60, 25);
            label1.TabIndex = 2;
            label1.Text = "Başlık:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(424, 58);
            label2.Name = "label2";
            label2.Size = new Size(57, 25);
            label2.TabIndex = 3;
            label2.Text = "İçerik:";
            // 
            // txtBaslik
            // 
            txtBaslik.Location = new Point(424, 24);
            txtBaslik.Name = "txtBaslik";
            txtBaslik.Size = new Size(150, 31);
            txtBaslik.TabIndex = 4;
            // 
            // rtbIcerik
            // 
            rtbIcerik.Location = new Point(424, 123);
            rtbIcerik.Name = "rtbIcerik";
            rtbIcerik.Size = new Size(334, 275);
            rtbIcerik.TabIndex = 5;
            rtbIcerik.Text = "";
            // 
            // lblTarih
            // 
            lblTarih.AutoSize = true;
            lblTarih.Location = new Point(424, 95);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(64, 25);
            lblTarih.TabIndex = 6;
            lblTarih.Text = "Tarih: -";
            // 
            // btnYeni
            // 
            btnYeni.Location = new Point(25, 404);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(162, 34);
            btnYeni.TabIndex = 7;
            btnYeni.Text = "Yeni / Temizle";
            btnYeni.UseVisualStyleBackColor = true;
            btnYeni.Click += btnYeni_Click;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(193, 404);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(112, 34);
            btnEkle.TabIndex = 8;
            btnEkle.Text = "Not Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(311, 404);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(112, 34);
            btnGuncelle.TabIndex = 9;
            btnGuncelle.Text = "Guncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(429, 404);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(112, 34);
            btnSil.TabIndex = 10;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnDisaAktar
            // 
            btnDisaAktar.Location = new Point(556, 404);
            btnDisaAktar.Name = "btnDisaAktar";
            btnDisaAktar.Size = new Size(174, 34);
            btnDisaAktar.TabIndex = 11;
            btnDisaAktar.Text = "TXT olarak aktar";
            btnDisaAktar.UseVisualStyleBackColor = true;
            btnDisaAktar.Click += btnDisaAktar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDisaAktar);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnEkle);
            Controls.Add(btnYeni);
            Controls.Add(lblTarih);
            Controls.Add(rtbIcerik);
            Controls.Add(txtBaslik);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lstNotlar);
            Controls.Add(txtArama);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtArama;
        private ListBox lstNotlar;
        private Label label1;
        private Label label2;
        private TextBox txtBaslik;
        private RichTextBox rtbIcerik;
        private Label lblTarih;
        private Button btnYeni;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnDisaAktar;
    }
}
