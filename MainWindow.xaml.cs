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
using System.Net.Sockets;
using System.Windows.Threading;

namespace Chat_Client
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        TcpClient _client;
        NetworkStream _stream;

        public MainWindow()
        {
            InitializeComponent();
            ConnectToServer();
        }

        async void ConnectToServer()
        {
            _client = new TcpClient();
            await _client.ConnectAsync("127.0.0.1", 9000);
            _stream = _client.GetStream();

            _ = Task.Run(RecieveLoopAsync);
        }

        async Task RecieveLoopAsync()
        {
            var buffer = new byte[4096];

            try
            {
                while(true)
                {
                    int bytes = await _stream.ReadAsync(buffer, 0, buffer.Length);
                    if (bytes == 0) break;

                    string msg = Encoding.UTF8.GetString(buffer, 0, bytes).Trim();

                    this.Dispatcher.Invoke(() =>
                    {
                        MessagesPanel.Children.Add(new TextBlock
                        {
                            Text = msg,
                            Margin = new Thickness(2)
                        });
                    });
                }
            }
            catch { }
        }

        private async void SendButton_Click(object sender, RoutedEventArgs e)
        {
            if (_stream == null) return;

            string text = InputBox.Text;
            if (string.IsNullOrWhiteSpace(text)) return;

            string time = DateTime.Now.ToString("HH:mm:ss");
            string messageToSend = $"[{time}] You: {text}";

            byte[] data = Encoding.UTF8.GetBytes(messageToSend + "\n");
            await _stream.WriteAsync(data, 0, data.Length);

            InputBox.Clear();
        }

        private void InputBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && !Keyboard.IsKeyDown(Key.LeftShift) && 
                !Keyboard.IsKeyDown(Key.RightShift))
            {
                SendButton_Click(sender, e);
                e.Handled = true;
            }
        }
    }
}