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
using System.Windows.Navigation;
using System.Windows.Shapes;
using AuthLab.Classes;
using AuthLab.Models;

namespace AuthLab.Pages
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void BtnSignIn_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text;
            string password = PasswordBox.Password;

            var currentUser = AppData.db.User.FirstOrDefault(
                u => u.Login == username && u.Password == password
            );

            if (currentUser == null)
            {
                MessageBox.Show("Такого пользователя нет в базе данных");
            }
            else
            {
                switch (currentUser.RoleID)
                {
                    case 1:
                        MainFrame.Navigate(new AdminPage());
                        break;
                    case 2:
                        MainFrame.Navigate(new UserPage());
                        break;
                }
            }
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            string userName = UsernameTextBox.Text;
            string password = PasswordBox.Password;

            int maxId = AppData.db.User.Any()
                ? AppData.db.User.Max(u => u.ID)
                : 0;

            var newUser = new User
            {
                ID = maxId + 1,
                Login = userName,
                Password = password,
                RoleID = 2
            };

            AppData.db.User.Add(newUser);
            AppData.db.SaveChanges();

            MessageBox.Show("Done");
        }

        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            TextBox tb = sender as TextBox;
            if (tb != null && tb.Text == "Имя пользователя")
            {
                tb.Text = "";
                tb.Foreground = Brushes.White;
            }
        }

        private void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            TextBox tb = sender as TextBox;
            if (tb != null && string.IsNullOrWhiteSpace(tb.Text))
            {
                tb.Text = "Имя пользователя";
                tb.Foreground = Brushes.Gray;
            }
        }
    }
}
