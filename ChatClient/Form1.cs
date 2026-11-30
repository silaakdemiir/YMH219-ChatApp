using System.Net.Sockets;

namespace ChatClient
{
    public partial class Form1 : Form
    {
        TcpClient istemci;
        StreamReader okuyucu;
        StreamWriter yazici;

        public Form1()
        {
            InitializeComponent();
            txtIp.Text = "127.0.0.1";
            txtPort.Text = "5000";
            btnBaglan.Click += btnBaglan_Click;
            btnKes.Click += btnKes_Click;
            btnGonder.Click += btnGonder_Click;
            FormClosing += Form1_FormClosing;
            btnKes.Enabled = false;
            btnGonder.Enabled = false;
        }

        private string Zaman()
        {
            return "[" + DateTime.Now.ToString("HH:mm:ss") + "] ";
        }

        private async void btnBaglan_Click(object sender, EventArgs e)
        {
            int port;
            if (txtAd.Text.Trim() == "")
            {
                MessageBox.Show("Lütfen bir kullanıcı adı girin.");
                return;
            }
            if (!int.TryParse(txtPort.Text, out port))
            {
                MessageBox.Show("Geçerli bir port girin.");
                return;
            }

            try
            {
                istemci = new TcpClient();
                await istemci.ConnectAsync(txtIp.Text, port);

                okuyucu = new StreamReader(istemci.GetStream());
                yazici = new StreamWriter(istemci.GetStream());
                yazici.AutoFlush = true;

                yazici.WriteLine(txtAd.Text.Trim());

                btnBaglan.Enabled = false;
                btnKes.Enabled = true;
                btnGonder.Enabled = true;
                lblDurum.Text = "Durum: Bağlandı";
                lstMesajlar.Items.Add(Zaman() + "Sunucuya bağlanıldı.");

                await MesajlariOku();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sunucuya bağlanılamadı: " + ex.Message);
                BaglantiyiKapat();
            }
        }

        private async Task MesajlariOku()
        {
            try
            {
                string satir;
                while ((satir = await okuyucu.ReadLineAsync()) != null)
                {
                    lstMesajlar.Items.Add(Zaman() + satir);
                }
            }
            catch
            {
            }
            lstMesajlar.Items.Add(Zaman() + "Bağlantı sona erdi.");
            BaglantiyiKapat();
        }

        private void btnGonder_Click(object sender, EventArgs e)
        {
            if (txtMesaj.Text.Trim() == "") return;

            try
            {
                yazici.WriteLine(txtMesaj.Text);
                txtMesaj.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mesaj gönderilemedi: " + ex.Message);
                BaglantiyiKapat();
            }
        }

        private void btnKes_Click(object sender, EventArgs e)
        {
            BaglantiyiKapat();
        }

        private void BaglantiyiKapat()
        {
            if (istemci != null)
            {
                istemci.Close();
                istemci = null;
            }
            btnBaglan.Enabled = true;
            btnKes.Enabled = false;
            btnGonder.Enabled = false;
            lblDurum.Text = "Durum: Bağlı değil";
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            BaglantiyiKapat();
        }
    }
}