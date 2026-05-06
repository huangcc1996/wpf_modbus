using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp1
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            if (App.CurrentSerialPort != null && App.CurrentSerialPort.IsOpen)
            {
                tbStatus.Text = $"串口 {App.CurrentSerialPort.PortName} 已打开\n波特率: {App.CurrentSerialPort.BaudRate}";
            }
            else
            {
                tbStatus.Text = "主窗口已加载（无可用串口）";
            }
        }
    }
}
