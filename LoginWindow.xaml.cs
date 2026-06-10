using Newtonsoft.Json;
using ProjectDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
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

namespace פרויקט
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            ProjectDTO.UserDTO user = new UserDTO();
            user.FirstName = tbUserName.Text;
            user.Password = TxtPassword.Password;
        }
        //כניסה
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string passwordToSearch = "";

            if (_isPasswordVisible == true)
            {
                // אם המשתמש בחר לראות את הסיסמה, ניקח אותה מהתיבה הרגילה (TextBox)
                passwordToSearch = TxtPasswordVisible.Text;
            }
            else
            {
                // אם הסיסמה מוסתרת, ניקח אותה מתיבת הסיסמה (PasswordBox)
                passwordToSearch = TxtPassword.Password;
            }
            UserDTO user = new UserDTO();
            user.FirstName = tbUserName.Text;
            user.Password = passwordToSearch;
            UserDTO currentUser = checkValidUser(user);
            if (currentUser != null)
            {
                if (currentUser.UserTypeId == 1) // מנהל
                {
                    MessageBox.Show("שלום מנהל!");

                    // 1. יצירת החלון הראשי
                    MainWindow main = new MainWindow();

                    // 2. שימוש בשם המדויק שנתת ב-XAML (frmmain)
                    main.frmmain.Navigate(new Page_3(currentUser));

                    // 3. הצגת החלון וסגירת הלוגין
                    main.Show();
                    this.Close();
                }
                else if (currentUser.UserTypeId == 2) // מקרה של לקוח - עובר ל-Window (חלון 9)
                {
                    MessageBox.Show("שלום לקוח, פותח את החלון האישי.");
                    Window9 clientWin = new Window9();

                    clientWin.Show();
                }
            }
            else
            {
                // אם השרת החזיר null (לא מצא משתמש כזה)
                TxtError.Text = "שם משתמש או סיסמה שגויים, נסה שוב.";
            }
        }

        private UserDTO checkValidUser(UserDTO user)
        {
            HttpClient httpClient = new HttpClient();
            string address = "https://localhost:44335/api/User/Login";
            string stringParameter = JsonConvert.SerializeObject(user);
            StringContent content = new StringContent(stringParameter, Encoding.UTF8, "application/json");
            HttpResponseMessage response = httpClient.PostAsync(address, content).Result;
            if (response.IsSuccessStatusCode)
            {
                string userAsString = response.Content.ReadAsStringAsync().Result;
                UserDTO resultUser = JsonConvert.DeserializeObject<UserDTO>(userAsString);
                if (resultUser != null)
                    return resultUser;
                else
                {
                    MessageBox.Show("משתמש לא נמצא");
                    return null;
                }
            }
            else
                return null;
        }

        private bool _isPasswordVisible = false;

        private void BtnShowPassword_Click(object sender, RoutedEventArgs e)
        {
            if (_isPasswordVisible)
            {
                // מעבר למצב נסתר: מעתיקים מהתיבה הגלויה לתיבת הסיסמה
                TxtPassword.Password = TxtPasswordVisible.Text;
                TxtPasswordVisible.Visibility = Visibility.Collapsed;
                TxtPassword.Visibility = Visibility.Visible;
            }
            else
            {
                // מעבר למצב גלוי: מעתיקים מתיבת הסיסמה לתיבה הגלויה
                TxtPasswordVisible.Text = TxtPassword.Password;
                TxtPassword.Visibility = Visibility.Collapsed;
                TxtPasswordVisible.Visibility = Visibility.Visible;
            }
            _isPasswordVisible = !_isPasswordVisible;
        }

        //הרשמה

        private void BtnAbout_Click(object sender, RoutedEventArgs e)
        {
            // שורה חדשה: יוצרת את החלון שעיצבת
            AboutMe aboutWindow = new AboutMe();

            // שורה חדשה: מקשרת אותו לחלון הראשי
            aboutWindow.Owner = this;

            // שורה חדשה: פותחת אותו על המסך
            aboutWindow.ShowDialog();
        }

  private void RegisterButtom_Click(object sender, RoutedEventArgs e)
        {

            MainWindow main = new MainWindow();
            main.Owner = this;
            main.ShowDialog();
            
             
           

        }
    }
}
