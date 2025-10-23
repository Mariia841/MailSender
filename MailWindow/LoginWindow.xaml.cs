//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows;
//using System.Windows.Controls;
//using System.Windows.Data;
//using System.Windows.Documents;
//using System.Windows.Input;
//using System.Windows.Media;
//using System.Windows.Media.Imaging;
//using System.Windows.Shapes;

//namespace MailWindow
//{
//    /// <summary>
//    /// Interaction logic for LoginWindow.xaml
//    /// </summary>
//    public partial class LoginWindow : Window
//    {
//        public string Login { get; set; }
//        public LoginWindow()
//        {
//            InitializeComponent();
//        }
//        public LoginWindow(string login)
//        {
//            InitializeComponent();
//            this.Login = login; 
//        }

//        private void Button_Click(object sender, RoutedEventArgs e)
//        {
//            Login = login.Text;
//            this.Hide();
//        }
//    }
//}
using System.Windows;
using System.Windows.Controls;

namespace MailSender
{
    public partial class LoginWindow : Window
    {
        private object loginBox;
        private object passwordBox;

        public string Login { get; private set; }
        public string Password { get; private set; }

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            throw new NotImplementedException();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            Login = loginBox.Text;
            Password = passwordBox.Password;
            DialogResult = true;
        }
    }
}