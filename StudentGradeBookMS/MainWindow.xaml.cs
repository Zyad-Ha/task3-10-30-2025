using Microsoft.Data.SqlClient;
using StudentGradeBookMS.Data;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace StudentGradeBookMS
{
    public partial class MainWindow : Window
    {
        Context context = new Context();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(nametxtb.Text)||
                string.IsNullOrWhiteSpace(passtxtb.Password))
            {
                MessageBox.Show("please fill all boxes.","Error" ,MessageBoxButton.OK,MessageBoxImage.Error);
                return;
            }

            var check = (from x in context.User
                         where (x.Uname == nametxtb.Text && x.password == passtxtb.Password)
                         select x).FirstOrDefault();
            if (check != null)
            {
                if (check.role == "student")
                {
                    MessageBox.Show("Login successfully.", "Successfull task", MessageBoxButton.OK, MessageBoxImage.Information);
                    StudentWindow studentWindow = new StudentWindow();
                    studentWindow.Show();
                    this.Close();
                }
                else if (check.role == "admin")
                {
                    MessageBox.Show("Login successfully.", "Successfull task", MessageBoxButton.OK, MessageBoxImage.Information);
                    AdminWindow adminWindow = new AdminWindow();
                    adminWindow.Show();
                    this.Close();
                }
            }
            else
            {
                MessageBox.Show("invalid name or password");
            }

        }
    }
}