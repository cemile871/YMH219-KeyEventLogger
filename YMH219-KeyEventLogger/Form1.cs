
using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;

namespace YMH219_KeyEventLogger
{
    public partial class Form1 : Form
    {
        private ListBox lstKayitlar = new ListBox();
        private Button btnBaslat = new Button();
        private Button btnDurdur = new Button();
        private Button btnTemizle = new Button();
        private Button btnKaydet = new Button();
        private Label lblDurum = new Label();

        private bool kayitAktif = false;

        public Form1()
        {
            InitializeComponent();

            Text = "Key Event Logger";
            Size = new Size(650, 500);
            StartPosition = FormStartPosition.CenterScreen;
            KeyPreview = true;

            lblDurum.Text = "Durum: Durduruldu";
            lblDurum.Location = new Point(25, 20);
            lblDurum.Size = new Size(300, 30);
            lblDurum.Font = new Font("Arial", 12, FontStyle.Bold);

            lstKayitlar.Location = new Point(25, 65);
            lstKayitlar.Size = new Size(580, 280);
            lstKayitlar.Font = new Font("Consolas", 10);

            btnBaslat.Text = "Başlat";
            btnBaslat.Location = new Point(25, 370);
            btnBaslat.Size = new Size(120, 40);
            btnBaslat.Click += BtnBaslat_Click;

            btnDurdur.Text = "Durdur";
            btnDurdur.Location = new Point(170, 370);
            btnDurdur.Size = new Size(120, 40);
            btnDurdur.Click += BtnDurdur_Click;

            btnTemizle.Text = "Temizle";
            btnTemizle.Location = new Point(315, 370);
            btnTemizle.Size = new Size(120, 40);
            btnTemizle.Click += BtnTemizle_Click;

            btnKaydet.Text = "Dosyaya Kaydet";
            btnKaydet.Location = new Point(460, 370);
            btnKaydet.Size = new Size(145, 40);
            btnKaydet.Click += BtnKaydet_Click;

            Controls.Add(lblDurum);
            Controls.Add(lstKayitlar);
            Controls.Add(btnBaslat);
            Controls.Add(btnDurdur);
            Controls.Add(btnTemizle);
            Controls.Add(btnKaydet);

            KeyDown += Form1_KeyDown;
        }

        private void BtnBaslat_Click(object sender, EventArgs e)
        {
            kayitAktif = true;
            lblDurum.Text = "Durum: Kayıt Aktif";
            lblDurum.ForeColor = Color.Green;
            Focus();
        }

        private void BtnDurdur_Click(object sender, EventArgs e)
        {
            kayitAktif = false;
            lblDurum.Text = "Durum: Durduruldu";
            lblDurum.ForeColor = Color.Red;
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            lstKayitlar.Items.Clear();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (!kayitAktif)
                return;

            string tus = e.KeyCode.ToString();
            string zaman = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");

            string kayit = zaman + " - " + tus;

            lstKayitlar.Items.Add(kayit);

            lstKayitlar.TopIndex = lstKayitlar.Items.Count - 1;
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (lstKayitlar.Items.Count == 0)
            {
                MessageBox.Show("Kaydedilecek kayıt bulunmuyor.");
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Metin Dosyası (*.txt)|*.txt";
                dialog.FileName = "TusKayitlari.txt";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (StreamWriter writer =
                            new StreamWriter(dialog.FileName))
                        {
                            foreach (var kayit in lstKayitlar.Items)
                            {
                                writer.WriteLine(kayit.ToString());
                            }
                        }

                        MessageBox.Show("Kayıtlar başarıyla kaydedildi.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Dosya kaydedilemedi: " + ex.Message);
                    }
                }
            }
        }
    }
}
