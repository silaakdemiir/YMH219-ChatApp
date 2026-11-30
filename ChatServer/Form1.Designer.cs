namespace ChatServer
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
            txtPort = new TextBox();
            btnBaslat = new Button();
            btnDurdur = new Button();
            label2 = new Label();
            lstIstemciler = new ListBox();
            lstMesajlar = new ListBox();
            label3 = new Label();
            lblDurum = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(44, 34);
            label1.Name = "label1";
            label1.Size = new Size(46, 20);
            label1.TabIndex = 0;
            label1.Text = "Port : ";
            // 
            // txtPort
            // 
            txtPort.Location = new Point(118, 31);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(125, 27);
            txtPort.TabIndex = 1;
            txtPort.Text = "5000";
            // 
            // btnBaslat
            // 
            btnBaslat.Location = new Point(295, 31);
            btnBaslat.Name = "btnBaslat";
            btnBaslat.Size = new Size(143, 29);
            btnBaslat.TabIndex = 2;
            btnBaslat.Text = "Sunucuyu Başlat";
            btnBaslat.UseVisualStyleBackColor = true;
            // 
            // btnDurdur
            // 
            btnDurdur.Location = new Point(488, 31);
            btnDurdur.Name = "btnDurdur";
            btnDurdur.Size = new Size(142, 29);
            btnDurdur.TabIndex = 3;
            btnDurdur.Text = "Sunucuyu Durdur";
            btnDurdur.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(44, 94);
            label2.Name = "label2";
            label2.Size = new Size(118, 20);
            label2.TabIndex = 4;
            label2.Text = "Bağlı istemciler :";
            // 
            // lstIstemciler
            // 
            lstIstemciler.FormattingEnabled = true;
            lstIstemciler.Location = new Point(44, 126);
            lstIstemciler.Name = "lstIstemciler";
            lstIstemciler.Size = new Size(586, 104);
            lstIstemciler.TabIndex = 5;
            // 
            // lstMesajlar
            // 
            lstMesajlar.FormattingEnabled = true;
            lstMesajlar.Location = new Point(44, 279);
            lstMesajlar.Name = "lstMesajlar";
            lstMesajlar.Size = new Size(586, 104);
            lstMesajlar.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(51, 243);
            label3.Name = "label3";
            label3.Size = new Size(66, 20);
            label3.TabIndex = 7;
            label3.Text = "Kayıtlar :";
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(46, 399);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(103, 20);
            lblDurum.TabIndex = 8;
            lblDurum.Text = "Durum: Kapalı";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblDurum);
            Controls.Add(label3);
            Controls.Add(lstMesajlar);
            Controls.Add(lstIstemciler);
            Controls.Add(label2);
            Controls.Add(btnDurdur);
            Controls.Add(btnBaslat);
            Controls.Add(txtPort);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Chat Sunucusu";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtPort;
        private Button btnBaslat;
        private Button btnDurdur;
        private Label label2;
        private ListBox lstIstemciler;
        private ListBox lstMesajlar;
        private Label label3;
        private Label lblDurum;
    }
}
