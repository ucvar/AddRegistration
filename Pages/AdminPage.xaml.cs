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

namespace AuthLab.Pages
{
    public partial class AdminPage : Page
    {
        public AdminPage()
        {
            InitializeComponent();
        }

        private void AddStudent_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция добавления студента");
        }

        private void AddGrade_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция добавления оценки");
        }

        private void StudentList_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция просмотра списка студентов");
        }

        private void EditGrade_Click(object sedner, RoutedEventArgs e)
        {
            MessageBox.Show("Функция редактирования оценки");
        }

        private void DeleteStudent_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция удаления студента");
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            if (Application.Current.MainWindow is MainWindow main)
            {
                main.MainFrame.Navigate(new LoginPage());
            }
        }
    }
}
