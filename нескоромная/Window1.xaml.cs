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
using нескоромная.Model;

namespace нескоромная
{
    /// <summary>
    /// Логика взаимодействия для Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        private List<Users> _user = App.context.Users.ToList();
        public Window1()
        {
            InitializeComponent();
            ListDg.ItemsSource = _user;
        }

        private void SearchBtn_Click(object sender, RoutedEventArgs e)
        {

                ListDg.ItemsSource = _user.Where(u => u.Name.ToLower().Contains(SearchTB.Text.ToLower()));

        }
    }
}
