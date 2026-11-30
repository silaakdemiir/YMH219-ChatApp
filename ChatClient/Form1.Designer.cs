namespace ChatClient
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
            label1 = new Label();
            txtIp = new TextBox();
            txtMesajlar = new Label();
            label3 = new Label();
            txtPort = new TextBox();
            txtAd = new TextBox();
            btnBaglan = new Button();
            btnKes = new Button();
            btnGonder = new Button();
            lstMesajlar = new ListBox();
            txtMesaj = new TextBox();
            lblDurum = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(39, 22);
            label1.Name = "label1";
            label1.Size = new Size(79, 20);
            label1.TabIndex = 0;
            label1.Text = "Sunucu IP :";
            // 
            // txtIp
            // 
            txtIp.Location = new Point(142, 20);
            txtIp.Name = "txtIp";
            txtIp.Size = new Size(125, 27);
            txtIp.TabIndex = 1;
            txtIp.Text = "127.0.0.1";
            // 
            // txtMesajlar
            // 
            txtMesajlar.AutoSize = true;
            txtMesajlar.Location = new Point(39, 60);
            txtMesajlar.Name = "txtMesajlar";
            txtMesajlar.Size = new Size(46, 20);
            txtMesajlar.TabIndex = 2;
            txtMesajlar.Text = "Port : ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(39, 106);
            label3.Name = "label3";
            label3.Size = new Size(97, 20);
            label3.TabIndex = 3;
            label3.Text = "Kullanıcı adı :";
            // 
            // txtPort
            // 
            txtPort.Location = new Point(142, 60);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(125, 27);
            txtPort.TabIndex = 4;
            txtPort.Text = "5000";
            // 
            // txtAd
            // 
            txtAd.Location = new Point(142, 99);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(125, 27);
            txtAd.TabIndex = 5;
            // 
            // btnBaglan
            // 
            btnBaglan.Location = new Point(464, 20);
            btnBaglan.Name = "btnBaglan";
            btnBaglan.Size = new Size(144, 29);
            btnBaglan.TabIndex = 7;
            btnBaglan.Text = "Bağlan";
            btnBaglan.UseVisualStyleBackColor = true;
            // 
            // btnKes
            // 
            btnKes.Location = new Point(464, 60);
            btnKes.Name = "btnKes";
            btnKes.Size = new Size(144, 29);
            btnKes.TabIndex = 8;
            btnKes.Text = "Bağlantıyı Kes";
            btnKes.UseVisualStyleBackColor = true;
            // 
            // btnGonder
            // 
            btnGonder.Location = new Point(464, 223);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(144, 27);
            btnGonder.TabIndex = 9;
            btnGonder.Text = "Mesaj Gönder";
            btnGonder.UseVisualStyleBackColor = true;
            // 
            // lstMesajlar
            // 
            lstMesajlar.FormattingEnabled = true;
            lstMesajlar.Location = new Point(39, 157);
            lstMesajlar.Name = "lstMesajlar";
            lstMesajlar.Size = new Size(569, 44);
            lstMesajlar.TabIndex = 10;
            // 
            // txtMesaj
            // 
            txtMesaj.Location = new Point(39, 223);
            txtMesaj.Name = "txtMesaj";
            txtMesaj.Size = new Size(228, 27);
            txtMesaj.TabIndex = 11;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(39, 274);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(133, 20);
            lblDurum.TabIndex = 12;
            lblDurum.Text = "Durum: Bağlı değil";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblDurum);
            Controls.Add(txtMesaj);
            Controls.Add(lstMesajlar);
            Controls.Add(btnGonder);
            Controls.Add(btnKes);
            Controls.Add(btnBaglan);
            Controls.Add(txtAd);
            Controls.Add(txtPort);
            Controls.Add(label3);
            Controls.Add(txtMesajlar);
            Controls.Add(txtIp);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Chat İstemcisi";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtIp;
        private Label txtMesajlar;
        private Label label3;
        private TextBox txtPort;
        private TextBox txtAd;
        private Button btnBaglan;
        private Button btnKes;
        private Button btnGonder;
        private ListBox lstMesajlar;
        private TextBox txtMesaj;
        private Label lblDurum;
    }
}
