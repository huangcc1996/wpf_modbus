using System;
using System.IO.Ports;
using System.Windows;

namespace WpfApp1
{
    /// <summary>
    /// SerialConfigDialog.xaml 的交互逻辑
    /// </summary>
    public partial class SerialConfigDialog : Window
    {
        public SerialPort SerialPort { get; private set; }

        public SerialConfigDialog()
        {
            InitializeComponent();
            LoadSerialPorts();
            SetDefaultValues();
        }

        private void LoadSerialPorts()
        {
            string[] ports = SerialPort.GetPortNames();
            foreach (string port in ports)
            {
                cbPortName.Items.Add(port);
            }
            if (cbPortName.Items.Count > 0)
            {
                cbPortName.SelectedIndex = 0;
            }
        }

        private void SetDefaultValues()
        {
            cbBaudRate.SelectedIndex = 0;  // 9600
            cbDataBits.SelectedIndex = 3;  // 8
            cbParity.SelectedIndex = 0;    // 无
            cbStopBits.SelectedIndex = 0;  // 1
        }

        private void btnConfirm_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cbPortName.SelectedItem == null)
                {
                    MessageBox.Show("请选择串口号！", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string portName = cbPortName.SelectedItem.ToString();
                int baudRate = int.Parse(((System.Windows.Controls.ComboBoxItem)cbBaudRate.SelectedItem).Content.ToString());
                int dataBits = int.Parse(((System.Windows.Controls.ComboBoxItem)cbDataBits.SelectedItem).Content.ToString());
                Parity parity = GetParityFromSelection(cbParity.SelectedIndex);
                StopBits stopBits = GetStopBitsFromSelection(cbStopBits.SelectedIndex);

                SerialPort = new SerialPort(portName, baudRate, parity, dataBits, stopBits)
                {
                    ReadTimeout = 500,
                    WriteTimeout = 500
                };
                SerialPort.Open();

                if (SerialPort.IsOpen)
                {
                    this.DialogResult = true;
                }
                else
                {
                    MessageBox.Show("串口打开失败！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("串口打开失败：" + ex.Message + "\n\n" + ex.StackTrace, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }

        private Parity GetParityFromSelection(int index)
        {
            switch (index)
            {
                case 0: return Parity.None;
                case 1: return Parity.Odd;
                case 2: return Parity.Even;
                case 3: return Parity.Mark;
                case 4: return Parity.Space;
                default: return Parity.None;
            }
        }

        private StopBits GetStopBitsFromSelection(int index)
        {
            switch (index)
            {
                case 0: return StopBits.One;
                case 1: return StopBits.OnePointFive;
                case 2: return StopBits.Two;
                default: return StopBits.One;
            }
        }
    }
}
