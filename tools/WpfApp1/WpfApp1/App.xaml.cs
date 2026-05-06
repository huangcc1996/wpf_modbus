using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO.Ports;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace WpfApp1
{
    /// <summary>
    /// App.xaml 的交互逻辑
    /// </summary>
    public partial class App : Application
    {
        public static SerialPort CurrentSerialPort { get; set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                MainWindow mainWindow = new MainWindow();
                SerialConfigDialog dialog = new SerialConfigDialog();
                bool? result = dialog.ShowDialog();

                if (result == true)
                {
                    CurrentSerialPort = dialog.SerialPort;
                    mainWindow.Show();
                   
                }
                else
                {
                    Shutdown();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("启动异常：" + ex.Message + "\n\n" + ex.StackTrace, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            if (CurrentSerialPort != null && CurrentSerialPort.IsOpen)
            {
                try
                {
                    CurrentSerialPort.Close();
                }
                catch { }
                CurrentSerialPort.Dispose();
            }
            base.OnExit(e);
        }
    }
}
