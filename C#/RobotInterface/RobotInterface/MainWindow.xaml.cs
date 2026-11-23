using System.IO.Ports;
using System.Numerics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using ExtendedSerialPort_NS;
using RobotInterface;

namespace RobotInterface
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 

    public partial class MainWindow : Window
    {
        ExtendedSerialPort serialPort1;
        Robot robot = new Robot();

        int couleur = 0;
        int i = 0;
        public MainWindow()
        {

            InitializeComponent();

            DispatcherTimer timerAffichage;

            timerAffichage = new DispatcherTimer();
            timerAffichage.Interval = new TimeSpan(0, 0, 0, 0, 100);
            timerAffichage.Tick += TimerAffichage_Tick;
            timerAffichage.Start();

            serialPort1 = new ExtendedSerialPort("COM7", 115200, Parity.None, 8, StopBits.One);
            serialPort1.DataReceived += SerialPort1_DataReceived;
            serialPort1.Open();
        }
        private void TimerAffichage_Tick(object? sender, EventArgs e)
        {
            if (robot.receivedText != "")
            {
                // TextBoxRéception.Text += "Reçu : " + robot.receivedText;
                // robot.receivedText = "";
            }
            while (robot.byteListReceived.Count > 0)
            {
                byte donnee = robot.byteListReceived.Dequeue();

                byte[] tableau_donnee = new byte[4];


                TextBoxRéception.Text += " 0x" + donnee.ToString("X2");
            }
         

        }

        public void SerialPort1_DataReceived(object sender, DataReceivedArgs e)
        {
            robot.receivedText += Encoding.UTF8.GetString(e.Data, 0, e.Data.Length);

            foreach (byte b in e.Data)
            {
                robot.byteListReceived.Enqueue(b);
            }
        }

        private void buttonEnvoyer_Click(object sender, RoutedEventArgs e)
        {
            
            if (couleur == 0)
            {
                buttonEnvoyer.Background = Brushes.RoyalBlue;
                couleur = 1;
            }else if (couleur == 1)
            {
                buttonEnvoyer.Background = Brushes.Beige;
                couleur = 0;
            }
            SendMessage();
        }
        private void buttonClear_Click(object sender, RoutedEventArgs e)
        {
            TextBoxEmission.Clear();
            TextBoxRéception.Clear();
        }

        private void TextBoxEmission_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                SendMessage();
            }

        }
        private void SendMessage()
        {
            //TextBoxRéception.Text += "Recu : " + TextBoxEmission.Text + "\n";
            serialPort1.WriteLine(TextBoxEmission.Text);        
            TextBoxEmission.Text = "";
        }

        private void buttonTest_Click(object sender, RoutedEventArgs e)
        {
            byte[] byteList = new byte[20];

            for(int i = 0; i < byteList.Length; i++)
            {
                byteList[i] = (byte)(i*2);
                TextBoxRéception.Text += byteList[i];
            }
            serialPort1.Write(byteList, 0, byteList.Length);

        }
    }
}