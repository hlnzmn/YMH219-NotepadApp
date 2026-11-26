using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace YMH219_NotepadApp
{
    public partial class Form1 : Form
    {
        List<Not> notlar = new List<Not>();
        string dosya = "notlar.json";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                if (File.Exists(dosya))
                {
                    string json = File.ReadAllText(dosya);
                    notlar = JsonSerializer.Deserialize<List<Not>>(json) ?? new List<Not>();
                    ListeyiGuncelle();
                }
            }
            catch { MessageBox.Show("Dosya okuma hatası!"); }
        }

        private void Kaydet()
        {
            try
            {
                string json = JsonSerializer.Serialize(notlar);
                File.WriteAllText(dosya, json);
                ListeyiGuncelle();
            }
            catch { MessageBox.Show("Dosya kaydetme hatası!"); }
        }

        private void ListeyiGuncelle()
        {
            lstNotlar.Items.Clear();
            foreach (Not n in notlar) lstNotlar.Items.Add(n);

            txtBaslik.Text = "";
            rtbIcerik.Text = "";
            lblTarih.Text = "Tarih: -";
        }

        private void btnYeni_Click(object sender, EventArgs e)
        {
            lstNotlar.SelectedIndex = -1;
            txtBaslik.Text = "";
            rtbIcerik.Text = "";
            lblTarih.Text = "Tarih: -";
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (txtBaslik.Text.Trim() == "") return;

            Not n = new Not();
            n.Baslik = txtBaslik.Text;
            n.Icerik = rtbIcerik.Text;
            n.OlusturmaTarihi = DateTime.Now;
            n.GuncellemeTarihi = DateTime.Now;

            notlar.Add(n);
            Kaydet();
        }

        private void lstNotlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstNotlar.SelectedIndex == -1) return;

            Not secili = (Not)lstNotlar.SelectedItem;
            txtBaslik.Text = secili.Baslik;
            rtbIcerik.Text = secili.Icerik;
            lblTarih.Text = secili.OlusturmaTarihi.ToString("g") + " / " + secili.GuncellemeTarihi.ToString("g");
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (lstNotlar.SelectedIndex == -1 || txtBaslik.Text.Trim() == "") return;

            Not secili = (Not)lstNotlar.SelectedItem;
            secili.Baslik = txtBaslik.Text;
            secili.Icerik = rtbIcerik.Text;
            secili.GuncellemeTarihi = DateTime.Now;

            Kaydet();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (lstNotlar.SelectedIndex == -1) return;

            notlar.Remove((Not)lstNotlar.SelectedItem);
            Kaydet();
        }

        private void btnDisaAktar_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog { Filter = "Metin Dosyası|*.txt", FileName = txtBaslik.Text };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(sfd.FileName, txtBaslik.Text + "\n\n" + rtbIcerik.Text);
                MessageBox.Show("Aktarıldı.");
            }
        }
    }
}