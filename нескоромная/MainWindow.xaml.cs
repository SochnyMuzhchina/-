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
using нескоромная.Model;

namespace нескоромная
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void NoAccBtn_Click(object sender, RoutedEventArgs e)
        {

        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(PhonesTB.Text) || string.IsNullOrEmpty(PassPB.Password))
            {
                MessageBox.Show("Заполните все поля !","Информация",MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
               var user = App.context.Users.FirstOrDefault(d=>d.Phone==PhonesTB.Text && d.Password == PassPB.Password);
                if (user != null)
                {
                    Window1 window1 = new Window1();
                    window1.Show();
                    this.Close();
                }
                else
                {
                MessageBox.Show("Данные введены неверно !","Ошибка",MessageBoxButton.OK, MessageBoxImage.Error);

                }
            }
        }
    }
}
