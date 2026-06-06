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

namespace YastrebovMebel
{
    /// <summary>
    /// Логика взаимодействия для EntraceWindow.xaml
    /// </summary>
    public partial class EntraceWindow : Window
    {
        public List<Users> currentUsers;
        public EntraceWindow()
        {
            InitializeComponent();
            currentUsers = YastrebovMebelEntities.GetContext().Users.ToList();
        }
        private void EntranceButton_Click(object sender, RoutedEventArgs e)
        {
            string login = Login.Text;
            string password = Password.Text;

            foreach (var user in currentUsers)
            {
                if (login == user.Login && password == user.Password)
                {
                    Manager.User = user;
                    OpenMain();
                    return;
                }
            }

            MessageBox.Show("Такого пользователя не существует. Проверьте логин или пароль",
                "Ошибка", MessageBoxButton.OK);
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            Manager.User = new Users { RoleID = 1, FirstName = "Гость", SecondName = "", Patronymic = "" };
            OpenMain();
        }

        private void OpenMain()
        {
            MainWindow mainWindow = new MainWindow();
            Application.Current.MainWindow = mainWindow;
            mainWindow.Show();
            this.Close();
        }
    }
}
