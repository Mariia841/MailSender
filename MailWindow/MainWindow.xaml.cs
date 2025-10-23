//using System.Text;
//using System.Windows;
//using System.Windows.Controls;
//using System.Windows.Data;
//using System.Windows.Documents;
//using System.Windows.Input;
//using System.Windows.Media;
//using System.Windows.Media.Imaging;
//using System.Windows.Navigation;
//using System.Windows.Shapes;

//namespace MailWindow
//{
//    /// <summary>
//    /// Interaction logic for MainWindow.xaml
//    /// </summary>
//    public partial class MainWindow : Window
//    {
//        public string Login { get; set; }
//        public MainWindow()
//        {
//            InitializeComponent();
//            LoginWindow loginWindow = new LoginWindow(Login);  
//            if( loginWindow.ShowDialog()== true)
//            {
//                MessageBox.Show(Login);
//            }
//        }
//    }
//}
using Microsoft.Win32;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace MailSender
{
    public partial class MainWindow : Window
    {
        private MailService mailService;
        private List<string> attachments = new List<string>();
       
        private object toBox;
        private object fromBox;
        private object bodyBox;
        private object subjectBox;
        private object importantCheckBox;

        public MainWindow()
        {
            InitializeComponent();

            LoginWindow loginWindow = new LoginWindow();
            if (loginWindow.ShowDialog() == true)
            {
                mailService = new MailService(loginWindow.Login, loginWindow.Password);
            }
            else
            {
                Close();
            }
        }

        private void InitializeComponent()
        {
            throw new NotImplementedException();
        }

        private void AttachFile_Click(object sender, RoutedEventArgs e)
        {
            ListBox attachmentsListBox = (ListBox)this.FindName("attachmentsListBox");
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Multiselect = true;
            if (dlg.ShowDialog() == true)
            {
                foreach (var file in dlg.FileNames)
                {
                    attachments.Add(file);
                    attachmentsListBox.Items.Add(System.IO.Path.GetFileName(file));
                }
            }
        }

        private void Send_Click(object sender, RoutedEventArgs e)
        {

            bool success = mailService.SendEmail(
                toBox.Text,
                subjectBox.Text,
                bodyBox.Text,
                fromBox.Text,
                attachments,
                importantCheckBox.IsChecked == true
            );

            MessageBox.Show(success ? "Email sent successfully!" : "Failed to send email.");
        }
    }
}