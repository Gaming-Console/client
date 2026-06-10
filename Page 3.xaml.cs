using ProjectDTO;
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
using static פרויקט.Window4;

namespace פרויקט
{
    /// <summary>
    /// Interaction logic for Page_3.xaml
    /// </summary>
    public partial class Page_3 : Page 
    {
        public UserDTO CurrentUser; // משתנה שישמור את פרטי המנהל
        public Page_3(UserDTO user)
        {
            InitializeComponent();
            if (user != null)
            {
                this.CurrentUser = user;
                txtWelcome.Text = "שלום, " + user.FirstName;
            }
        }

        // כפתור ניהול לקוחות
        private void BtnPatients_Click(object sender, RoutedEventArgs e)
        {
            if (this.NavigationService != null)
            {
                this.NavigationService.Navigate(new Window4());
            }
        }

        // כפתור ניהול תורים
        private void BtnAppointments_Click(object sender, RoutedEventArgs e)
        {
            if (this.NavigationService != null)
            {
                this.NavigationService.Navigate(new Window6());
            }
        }

        // יציאה
        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            // סוגר את כל התוכנה
            Application.Current.Shutdown();
        }
    }
}
