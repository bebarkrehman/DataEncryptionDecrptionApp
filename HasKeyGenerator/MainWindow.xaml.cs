using System.Security.AccessControl;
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

namespace HasKeyGenerator
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Decrypt_Click(object sender, RoutedEventArgs e)
        {
            string DecryptText = new TextRange(
                   textAfterEncrystionDecryption.Document.ContentStart,
                   textAfterEncrystionDecryption.Document.ContentEnd
                ).Text.Trim();
            txtCheaperText.Document.Blocks.Clear();
            txtCheaperText.AppendText(CryptoHelper.Decrypt(DecryptText));
        }

        private void Encrypt_Click(object sender, RoutedEventArgs e)
        {
            string CheaperText = new TextRange(
                   txtCheaperText.Document.ContentStart,
                   txtCheaperText.Document.ContentEnd
                ).Text.Trim();
            textAfterEncrystionDecryption.Document.Blocks.Clear();
            textAfterEncrystionDecryption.AppendText(CryptoHelper.Encrypt(CheaperText));
        }

    }
}