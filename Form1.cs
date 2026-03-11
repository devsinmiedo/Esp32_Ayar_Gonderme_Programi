using System.IO.Ports;
using System.Text.Json;

namespace Esp32_Panel
{
    public partial class Form1 : Form
    {
        private SerialPort? _serialPort;

        public Form1()
        {
            InitializeComponent();
            btnBaglan.Click += btnBaglan_Click;
            btnGonder.Click += btnGonder_Click;
            btnSerialOku.Click += btnSerialOku_Click;
            btnReset.Click += btnReset_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ComPortSecimi.Items.Clear();
            ComPortSecimi.Items.AddRange(SerialPort.GetPortNames());
            if (ComPortSecimi.Items.Count > 0)
                ComPortSecimi.SelectedIndex = 0;

            BaudrateSecimi.Items.AddRange(new object[] { "9600", "19200", "38400", "57600", "115200" });
            BaudrateSecimi.SelectedIndex = 4; // 115200
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void btnBaglan_Click(object sender, EventArgs e)
        {
            if (_serialPort?.IsOpen == true)
            {
                _serialPort.DataReceived -= SerialPort_DataReceived;
                _serialPort.Close();
                _serialPort.Dispose();
                _serialPort = null;
                BaglantiDurumuLabel.Text = "Bağlantı kesildi.";
                return;
            }

            if (ComPortSecimi.SelectedItem is not string portName || string.IsNullOrEmpty(portName))
            {
                MessageBox.Show(this, "COM port seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (BaudrateSecimi.SelectedItem is not string baudStr || !int.TryParse(baudStr, out int baudRate))
            {
                MessageBox.Show(this, "Baudrate seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _serialPort = new SerialPort(portName, baudRate);
                _serialPort.DataReceived += SerialPort_DataReceived;
                _serialPort.Open();
                BaglantiDurumuLabel.Text = "Bağlantı kuruldu!";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Bağlantı hatası: " + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (_serialPort?.IsOpen != true) return;
            try
            {
                string data = _serialPort.ReadExisting();
                if (string.IsNullOrEmpty(data)) return;
                if (richTextBox1.InvokeRequired)
                    richTextBox1.Invoke(() => richTextBox1.AppendText(data));
                else
                    richTextBox1.AppendText(data);
            }
            catch { /* port kapatılmış olabilir */ }
        }

        private void btnGonder_Click(object sender, EventArgs e)
        {
            if (_serialPort == null || !_serialPort.IsOpen)
            {
                AyarGondermeDurumuLabel.Text = "Ayar Gönderme Başarısız!";
                AyarGondermeDurumuLabel.ForeColor = Color.Red;
                AyarGondermeDurumuLabel.Visible = true;
                MessageBox.Show(this, "Önce serial port bağlantısı kurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var json = new
            {
                cmd = "config",
                SSID = txtSsid.Text ?? "",
                Password = txtPassword.Text ?? "",
                IP = txtStaticIp.Text ?? "",
                Gateway = txtGateway.Text ?? "",
                Subnet = textBox2.Text ?? ""
            };

            string jsonString = JsonSerializer.Serialize(json);

            try
            {
                _serialPort.WriteLine(jsonString);
                AyarGondermeDurumuLabel.Text = "Ayar Gönderme Başarılı!";
                AyarGondermeDurumuLabel.ForeColor = Color.LimeGreen;
                AyarGondermeDurumuLabel.Visible = true;
            }
            catch (Exception ex)
            {
                AyarGondermeDurumuLabel.Text = "Ayar Gönderme Başarısız!";
                AyarGondermeDurumuLabel.ForeColor = Color.Red;
                AyarGondermeDurumuLabel.Visible = true;
                MessageBox.Show(this, "Gönderim hatası: " + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSerialOku_Click(object sender, EventArgs e)
        {
            if (_serialPort == null || !_serialPort.IsOpen)
            {
                MessageBox.Show(this, "Önce serial port bağlantısı kurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string data = _serialPort.ReadExisting();
                if (!string.IsNullOrEmpty(data))
                    richTextBox1.AppendText(data);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Okuma hatası: " + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (_serialPort == null || !_serialPort.IsOpen)
            {
                MessageBox.Show(this, "Önce serial port bağlantısı kurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                _serialPort.WriteLine("{\"cmd\":\"clear\"}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Reset gönderim hatası: " + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_serialPort != null)
            {
                _serialPort.DataReceived -= SerialPort_DataReceived;
                _serialPort.Close();
                _serialPort.Dispose();
                _serialPort = null;
            }
            base.OnFormClosing(e);
        }
    }
}
