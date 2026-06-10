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

namespace פרויקט
{
    /// <summary>
    /// Interaction logic for AboutMe.xaml
    /// </summary>
    public partial class AboutMe : Window
    {
        public AboutMe()
        {
            InitializeComponent();
        }

        // כפתור הסגירה (ה-X או כפתור ה"סגור")
        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close(); // סוגר את החלון הנוכחי
        }

        // מאפשר לגרור את החלון עם העכבר (כי אין לו מסגרת רגילה)
        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }
        
    }
}
