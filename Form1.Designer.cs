namespace Esp32_Panel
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
            txtDeviceId = new TextBox();
            txtSsid = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            AyarGondermeDurumuLabel = new Label();
            BaudrateSecimi = new ComboBox();
            label7 = new Label();
            txtPassword = new TextBox();
            txtStaticIp = new TextBox();
            btnGonder = new Button();
            btnSerialOku = new Button();
            BaglantiDurumuLabel = new Label();
            richTextBox1 = new RichTextBox();
            btnBaglan = new Button();
            label9 = new Label();
            ComPortSecimi = new ComboBox();
            label6 = new Label();
            txtGateway = new TextBox();
            txtSubnet = new Label();
            textBox2 = new TextBox();
            btnReset = new Button();
            SuspendLayout();
            // 
            // txtDeviceId
            // 
            txtDeviceId.Location = new Point(118, 167);
            txtDeviceId.Name = "txtDeviceId";
            txtDeviceId.Size = new Size(163, 23);
            txtDeviceId.TabIndex = 0;
            // 
            // txtSsid
            // 
            txtSsid.Location = new Point(118, 197);
            txtSsid.Name = "txtSsid";
            txtSsid.Size = new Size(163, 23);
            txtSsid.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F);
            label1.Location = new Point(8, 226);
            label1.Name = "label1";
            label1.Size = new Size(104, 17);
            label1.TabIndex = 4;
            label1.Text = "Wi-Fi Password :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F);
            label2.Location = new Point(42, 197);
            label2.Name = "label2";
            label2.Size = new Size(70, 17);
            label2.TabIndex = 5;
            label2.Text = "Wi-Fi SSID:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F);
            label3.Location = new Point(50, 255);
            label3.Name = "label3";
            label3.Size = new Size(61, 17);
            label3.TabIndex = 6;
            label3.Text = "Static Ip :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F);
            label4.Location = new Point(42, 168);
            label4.Name = "label4";
            label4.Size = new Size(69, 17);
            label4.TabIndex = 7;
            label4.Text = "Device ID :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label5.Location = new Point(187, 41);
            label5.Name = "label5";
            label5.Size = new Size(399, 32);
            label5.TabIndex = 8;
            label5.Text = "ESP32 AYAR GONDERME PROGRAMI";
            // 
            // AyarGondermeDurumuLabel
            // 
            AyarGondermeDurumuLabel.AutoSize = true;
            AyarGondermeDurumuLabel.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            AyarGondermeDurumuLabel.ForeColor = Color.LimeGreen;
            AyarGondermeDurumuLabel.Location = new Point(267, 484);
            AyarGondermeDurumuLabel.Name = "AyarGondermeDurumuLabel";
            AyarGondermeDurumuLabel.Size = new Size(0, 25);
            AyarGondermeDurumuLabel.TabIndex = 12;
            // 
            // BaudrateSecimi
            // 
            BaudrateSecimi.FormattingEnabled = true;
            BaudrateSecimi.Location = new Point(118, 138);
            BaudrateSecimi.Name = "BaudrateSecimi";
            BaudrateSecimi.Size = new Size(163, 23);
            BaudrateSecimi.TabIndex = 13;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F);
            label7.Location = new Point(38, 110);
            label7.Name = "label7";
            label7.Size = new Size(73, 17);
            label7.TabIndex = 14;
            label7.Text = "COM Port :";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(118, 226);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(163, 23);
            txtPassword.TabIndex = 2;
            // 
            // txtStaticIp
            // 
            txtStaticIp.Location = new Point(118, 254);
            txtStaticIp.Name = "txtStaticIp";
            txtStaticIp.Size = new Size(163, 23);
            txtStaticIp.TabIndex = 3;
            // 
            // btnGonder
            // 
            btnGonder.Location = new Point(206, 369);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(75, 23);
            btnGonder.TabIndex = 9;
            btnGonder.Text = "Gönder";
            btnGonder.UseVisualStyleBackColor = true;
            // 
            // btnSerialOku
            // 
            btnSerialOku.Location = new Point(118, 369);
            btnSerialOku.Name = "btnSerialOku";
            btnSerialOku.Size = new Size(75, 23);
            btnSerialOku.TabIndex = 11;
            btnSerialOku.Text = "Oku";
            btnSerialOku.UseVisualStyleBackColor = true;
            // 
            // BaglantiDurumuLabel
            // 
            BaglantiDurumuLabel.AutoSize = true;
            BaglantiDurumuLabel.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            BaglantiDurumuLabel.ForeColor = SystemColors.WindowText;
            BaglantiDurumuLabel.Location = new Point(294, 416);
            BaglantiDurumuLabel.Name = "BaglantiDurumuLabel";
            BaglantiDurumuLabel.Size = new Size(0, 25);
            BaglantiDurumuLabel.TabIndex = 15;
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(343, 109);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(359, 283);
            richTextBox1.TabIndex = 16;
            richTextBox1.Text = "";
            richTextBox1.TextChanged += richTextBox1_TextChanged;
            // 
            // btnBaglan
            // 
            btnBaglan.Location = new Point(118, 341);
            btnBaglan.Name = "btnBaglan";
            btnBaglan.Size = new Size(75, 23);
            btnBaglan.TabIndex = 17;
            btnBaglan.Text = "Bağlan";
            btnBaglan.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.75F);
            label9.Location = new Point(41, 138);
            label9.Name = "label9";
            label9.Size = new Size(70, 17);
            label9.TabIndex = 19;
            label9.Text = "BaudRate :";
            // 
            // ComPortSecimi
            // 
            ComPortSecimi.FormattingEnabled = true;
            ComPortSecimi.Location = new Point(118, 109);
            ComPortSecimi.Name = "ComPortSecimi";
            ComPortSecimi.Size = new Size(163, 23);
            ComPortSecimi.TabIndex = 18;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F);
            label6.Location = new Point(48, 284);
            label6.Name = "label6";
            label6.Size = new Size(64, 17);
            label6.TabIndex = 21;
            label6.Text = "Gateway :";
            // 
            // txtGateway
            // 
            txtGateway.Location = new Point(118, 283);
            txtGateway.Name = "txtGateway";
            txtGateway.Size = new Size(163, 23);
            txtGateway.TabIndex = 20;
            // 
            // txtSubnet
            // 
            txtSubnet.AutoSize = true;
            txtSubnet.Font = new Font("Segoe UI", 9.75F);
            txtSubnet.Location = new Point(56, 313);
            txtSubnet.Name = "txtSubnet";
            txtSubnet.Size = new Size(55, 17);
            txtSubnet.TabIndex = 23;
            txtSubnet.Text = "Subnet :";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(118, 312);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(163, 23);
            textBox2.TabIndex = 22;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(206, 340);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(75, 23);
            btnReset.TabIndex = 24;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(731, 548);
            Controls.Add(btnReset);
            Controls.Add(txtSubnet);
            Controls.Add(textBox2);
            Controls.Add(label6);
            Controls.Add(txtGateway);
            Controls.Add(label9);
            Controls.Add(ComPortSecimi);
            Controls.Add(btnBaglan);
            Controls.Add(richTextBox1);
            Controls.Add(BaglantiDurumuLabel);
            Controls.Add(label7);
            Controls.Add(BaudrateSecimi);
            Controls.Add(AyarGondermeDurumuLabel);
            Controls.Add(btnSerialOku);
            Controls.Add(btnGonder);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtStaticIp);
            Controls.Add(txtPassword);
            Controls.Add(txtSsid);
            Controls.Add(txtDeviceId);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtDeviceId;
        private TextBox txtSsid;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label AyarGondermeDurumuLabel;
        private ComboBox BaudrateSecimi;
        private Label label7;
        private TextBox txtPassword;
        private TextBox txtStaticIp;
        private Button btnGonder;
        private Button btnSerialOku;
        private Label BaglantiDurumuLabel;
        private RichTextBox richTextBox1;
        private Button btnBaglan;
        private Label label9;
        private ComboBox ComPortSecimi;
        private Label label6;
        private TextBox txtGateway;
        private Label txtSubnet;
        private TextBox textBox2;
        private Button btnReset;
    }
}
