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

                DecodeMessage(donnee);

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
            /*byte[] byteList = new byte[20];

            for(int i = 0; i < byteList.Length; i++)
            {
                byteList[i] = (byte)(i*2);
                //TextBoxRéception.Text += byteList[i];
            }
            serialPort1.Write(byteList, 0, byteList.Length);*/


            //Transmission de texte
            string texte = "Bonjour";
            byte[] payload_transmission = Encoding.ASCII.GetBytes(texte);
            int payloadLength_transmission = payload_transmission.Length;
            UartEncodeAndSendMessage(0x0080, payloadLength_transmission, payload_transmission);

            // Réglage LED :
            string texte_led = "10";
            byte[] payload_led = Encoding.ASCII.GetBytes(texte_led);
            int payloadLength_led = 2;
            UartEncodeAndSendMessage(0x0020, payloadLength_led, payload_led);

            //Distances télémètre IR
            string texte_ir = "";
            byte[] payload_ir = Encoding.ASCII.GetBytes(texte_ir);
            int payloadLength_ir = 3;
            UartEncodeAndSendMessage(0x0030, payloadLength_ir, payload_ir);

            //Consigne de vitesse
            string texte_vitesse = "";
            byte[] payload_vitesse = Encoding.ASCII.GetBytes(texte_vitesse);
            int payloadLength_vitesse = 2;
            UartEncodeAndSendMessage(0x0040, payloadLength_vitesse, payload_vitesse);

        }

        byte CalculateChecksum(int msgFunction, int msgPayloadLength, byte[] msgPayload)
        {
            byte checksum = 0x00;
            byte SOF = 0xFE;
            byte Command1 = (byte)(msgFunction >> 8);
            byte Command2 = (byte)(msgFunction);
            byte PayloadLength1 = (byte)(msgPayloadLength >> 8);
            byte PayloadLength2 = (byte)(msgPayloadLength);
            byte[] Payload = msgPayload;

            checksum ^= SOF;
            checksum ^= Command1;
            checksum ^= Command2;
            checksum ^= PayloadLength1;
            checksum ^= PayloadLength2;

            for (i = 0; i < msgPayloadLength; i++)
            {
                checksum ^= Payload[i];
            }
            
            return checksum;
        }
        void UartEncodeAndSendMessage(int msgFunction, int msgPayloadLength, byte[] msgPayload)
        {
            byte[] trame = new byte[msgPayloadLength+6];
            int pos = 0;
            trame[pos++] = 0xFE;
            trame[pos++] = (byte)(msgFunction >> 8);
            trame[pos++] = (byte)(msgFunction);
            trame[pos++] = (byte)(msgPayloadLength >> 8);
            trame[pos++] = (byte)(msgPayloadLength);
            for (i = 0; i < msgPayloadLength; i++)
                trame[pos++] = msgPayload[i];
            trame[pos++] = CalculateChecksum(msgFunction, msgPayloadLength, msgPayload);
            serialPort1.Write(trame, 0, trame.Length);

            /* byte SOF = 0xFE;
            byte Command1 = (byte)(msgFunction >> 8);
            byte Command2 = (byte)(msgFunction);
            byte PayloadLength1 = (byte)(msgPayloadLength >> 8);
            byte PayloadLength2 = (byte)(msgPayloadLength);
            byte[] Payload = msgPayload;
            byte checksum = CalculateChecksum(msgFunction, msgPayloadLength, msgPayload);

            int taille_trame = 6 + msgPayloadLength;
            byte[] trame = new byte[taille_trame];

            for (i = 0; i < msgPayloadLength; i++)
            {
                trame[5 + i] = Payload[i];
            }

            trame[0] = SOF;
            trame[1] = Command1;
            trame[2] = Command2;
            trame[3] = PayloadLength1;
            trame[4] = PayloadLength2;
            trame[5 + msgPayloadLength] = checksum;

            serialPort1.Write(trame, 0, trame.Length); */
        }

        public enum StateReception
        {
            Waiting,
            FunctionMSB,
            FunctionLSB,
            PayloadLengthMSB,
            PayloadLengthLSB,
            Payload,
            CheckSum
        }
        StateReception rcvState = StateReception.Waiting;
        int msgDecodedFunction = 0;
        int msgDecodedPayloadLength = 0;
        byte[] msgDecodedPayload;
        int msgDecodedPayloadIndex = 0;
        private void DecodeMessage(byte c)
        {
            switch (rcvState)
            {
                case StateReception.Waiting:
                    if (c == 0xFE)
                    {
                        rcvState = StateReception.FunctionMSB;
                    }
break;
                case StateReception.FunctionMSB:
                    msgDecodedFunction = c << 8;
                    rcvState = StateReception.FunctionLSB;
break;
                case StateReception.FunctionLSB:
                    msgDecodedFunction |= c;
                    rcvState = StateReception.PayloadLengthMSB;
break;
                case StateReception.PayloadLengthMSB:
                    msgDecodedPayloadLength = c << 8;
                    rcvState = StateReception.PayloadLengthLSB;
                    break;
                case StateReception.PayloadLengthLSB:
                    msgDecodedPayloadLength |= c;
                    if (msgDecodedPayloadLength == 0)
                    {
                        msgDecodedPayload = new byte[0];
                        rcvState = StateReception.CheckSum;
                    }else if (msgDecodedPayloadLength > 0 && msgDecodedPayloadLength < 1024)
                    {
                        msgDecodedPayload = new byte[msgDecodedPayloadLength];
                        msgDecodedPayloadIndex = 0;
                        rcvState = StateReception.Payload;
                    }
                    else
                    {
                        rcvState = StateReception.Waiting; 
                    }
                    break;
                case StateReception.Payload:
                    msgDecodedPayload[msgDecodedPayloadIndex] = c;
                    msgDecodedPayloadIndex++; 

                    if(msgDecodedPayloadIndex >= msgDecodedPayloadLength)
                    {
                        rcvState = StateReception.CheckSum; 
                    }
break;
                case StateReception.CheckSum:

                    byte receivedChecksum = c;
                    byte calculatedChecksum = CalculateChecksum(msgDecodedFunction, msgDecodedPayloadLength, msgDecodedPayload); 

if (calculatedChecksum == receivedChecksum)
                    {
                        TextBoxRéception.Text += " Message valide !";
                    }
                    rcvState = StateReception.Waiting;
break;
                default:
                    rcvState = StateReception.Waiting;
                    break;
            }
        }

    }

}