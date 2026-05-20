using demkaaa20_05.helpers;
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

namespace demkaaa20_05.page
{
    /// <summary>
    /// Логика взаимодействия для AuthWindow.xaml
    /// </summary>
    public partial class AuthWindow : Window
    {
        public AuthWindow()
        {
            InitializeComponent();
        }

        private void AuthButton(object sender, RoutedEventArgs e)
        {
            var Login = LoginBox.Text;
            var Pass = PassBox.Password;

            if(string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Pass))
            {
                MessageHelper.ShowWarring("Заполните все поля");
                return;
            }

            try
            {
                var user = DbHelper.GetContext().Userss.FirstOrDefault(x => x.Login == Login && x.Pass == Pass);

                if(user == null)
                {
                    MessageHelper.ShowError("Неправильный логин или пароль");
                    return;
                }

                helpers.AppContext.userss = user;

                MessageHelper.ShowInfo("Успешная авторизация");

                var MainWindow = new MainWindow();
                MainWindow.Show();
                Close();
            }
            catch (Exception x)
            {
                MessageHelper.ShowError(x.Message);
            }

        }

        private void GoustButton(object sender, RoutedEventArgs e)
        {
            helpers.AppContext.userss = null;

            var MainWindow = new MainWindow();
            MainWindow.Show();
            Close();
        }
    }
}
