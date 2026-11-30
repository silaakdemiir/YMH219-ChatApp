using System.Net;
using System.Net.Sockets;

namespace ChatServer
{
    public partial class Form1 : Form
    {
        TcpListener dinleyici;
        bool calisiyor = false;
        List<TcpClient> baglantilar = new List<TcpClient>();
        List<StreamWriter> yazicilar = new List<StreamWriter>();

        public Form1()
        {
            InitializeComponent();
            CheckForIllegalCrossThreadCalls = false;
            btnBaslat.Click += btnBaslat_Click;
            btnDurdur.Click += btnDurdur_Click;
            FormClosing += Form1_FormClosing;
        }
       
        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            calisiyor = false;
        }

        private string Zaman()
        {
            return "[" + DateTime.Now.ToString("HH:mm:ss") + "] ";
        }

        private void btnBaslat_Click(object sender, EventArgs e)
        {
            if (calisiyor) return;

            int port;
            if (!int.TryParse(txtPort.Text, out port))
            {
                MessageBox.Show("Geçerli bir port girin.");
                return;
            }

            try
            {
                dinleyici = new TcpListener(IPAddress.Any, port);
                dinleyici.Start();
                calisiyor = true;
                lblDurum.Text = "Durum: " + port + " portunda dinleniyor";
                lstMesajlar.Items.Add(Zaman() + "Sunucu başlatıldı.");

                Thread t = new Thread(BaglantiBekle);
                t.IsBackground = true;
                t.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sunucu başlatılamadı: " + ex.Message);
            }
        }

        private void btnDurdur_Click(object sender, EventArgs e)
        {
            calisiyor = false;
            if (dinleyici != null)
            {
                dinleyici.Stop();
            }
            foreach (TcpClient b in baglantilar.ToArray())
            {
                b.Close();
            }
            lstIstemciler.Items.Clear();
            lblDurum.Text = "Durum: Kapalı";
            lstMesajlar.Items.Add(Zaman() + "Sunucu durduruldu.");
        }
        private void BaglantiBekle()
        {
            while (calisiyor)
            {
                try
                {
                    TcpClient baglanti = dinleyici.AcceptTcpClient();
                    Thread t = new Thread(IstemciyiOku);
                    t.IsBackground = true;
                    t.Start(baglanti);
                }
                catch
                {
                    break;
                }
            }
        }

        private void IstemciyiOku(object nesne)
        {
            TcpClient baglanti = (TcpClient)nesne;
            StreamReader okuyucu = new StreamReader(baglanti.GetStream());
            StreamWriter yazici = new StreamWriter(baglanti.GetStream());
            yazici.AutoFlush = true;
            string ad = "?";

            try
            {
                ad = okuyucu.ReadLine();
                if (ad == null) ad = "?";

                baglantilar.Add(baglanti);
                yazicilar.Add(yazici);
                lstIstemciler.Items.Add(ad);
                lstMesajlar.Items.Add(Zaman() + ad + " bağlandı.");
                Yayinla("* " + ad + " sohbete katıldı");

                string satir;
                while ((satir = okuyucu.ReadLine()) != null)
                {
                    lstMesajlar.Items.Add(Zaman() + ad + ": " + satir);
                    Yayinla(ad + ": " + satir);
                }
            }
            catch (Exception ex)
            {
                lstMesajlar.Items.Add(Zaman() + "İstemci hatası: " + ex.Message);
            }
            finally
            {
                baglantilar.Remove(baglanti);
                yazicilar.Remove(yazici);
                lstIstemciler.Items.Remove(ad);
                baglanti.Close();
                lstMesajlar.Items.Add(Zaman() + ad + " ayrıldı.");
                Yayinla("* " + ad + " sohbetten ayrıldı");
            }
        }

        private void Yayinla(string mesaj)
        {
            foreach (StreamWriter y in yazicilar.ToArray())
            {
                try
                {
                    y.WriteLine(mesaj);
                }
                catch
                {
                }
            }
        }
    }
}