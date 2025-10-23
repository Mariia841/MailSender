////using System.Text;
////using System.Windows;
////using System.Windows.Controls;
////using System.Windows.Data;
////using System.Windows.Documents;
////using System.Windows.Input;
////using System.Windows.Media;
////using System.Windows.Media.Imaging;
////using System.Windows.Navigation;
////using System.Windows.Shapes;

//namespace MailSender
//{
//    internal class MailService
//    {
//    }
//}
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Windows;

namespace MailSender
{
    public class MailService
    {
        private string login;
        private string password;

        public MailService(string login, string password)
        {
            this.login = login;
            this.password = password;
        }

        public bool SendEmail(string to, string subject, string body, string from, List<string> attachments, bool isImportant)
        {
            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(from);
                mail.To.Add(to);
                mail.Subject = subject;
                mail.Body = body;
                mail.Priority = isImportant ? MailPriority.High : MailPriority.Normal;

                foreach (var file in attachments)
                {
                    mail.Attachments.Add(new Attachment(file));
                }

                SmtpClient smtpClient = new SmtpClient("smtp.gmail.com", 587);
                smtpClient.Credentials = new NetworkCredential(login, password);
                smtpClient.EnableSsl = true;

                smtpClient.Send(mail);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                return false;
            }
        }

        internal bool SendEmail(object text1, object text2, object text3, object text4, List<string> attachments, bool v)
        {
            throw new NotImplementedException();
        }
    }
}