using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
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


namespace fam
{
    /// <summary>
    /// Логика взаимодействия для NewForm.xaml
    /// </summary>
    public partial class NewForm : Window
    {
        public NewForm(string ConnectString)
        {
            InitializeComponent();
            this.ConnectString = ConnectString;
        }
        public String ConnectString;


        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();

        }
        private void Type_Click(object sender, RoutedEventArgs e)
        {
            Types Types = new Types(ConnectString); Types.Show();

        }

        private void Tov_Click(object sender, RoutedEventArgs e)
        {
            Tovary Tovary = new Tovary(ConnectString); Tovary.Show();
        }

        private void Platez_Click(object sender, RoutedEventArgs e)
        {
            Platezh Platezh = new Platezh(ConnectString); Platezh.Show();
        }

        private void Famil_Click(object sender, RoutedEventArgs e)
        {
            Family Family = new Family(ConnectString); Family.Show(); 
        }
    }
}
