using System;
using System.Collections.Generic;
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
using System.Windows.Shapes;
using WpfApp1.Models;

namespace WpfApp1.Windows
{
    /// <summary>
    /// Логика взаимодействия для StartWindow.xaml
    /// </summary>
    public partial class StartWindow : Window
    {
        public StartWindow()
        {
            InitializeComponent();
        }

        private void signInGuestBTN_Click(object sender, RoutedEventArgs e)
        {
            new CatalogWindow(null).Show();
            this.Close();
        }

        private void signInBTN_Click(object sender, RoutedEventArgs e)
        {
            Authorization();
        }

        void Authorization()
        {
            string mail = MailTB.Text;
            string password = PasswordTB.Password;

            User? user = EkzContext.Context.Users.FirstOrDefault(obj => obj.Mail == mail && obj.Password == password);
            if (user == null)
            {
                MessageBox.Show("Не корректный данные!", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else 
            {
                MessageBox.Show("Успешный вход!", "Поздравляем!", MessageBoxButton.OK, MessageBoxImage.Error);
                new CatalogWindow(user).Show();
                this.Close();
            }
        }
    }
}
