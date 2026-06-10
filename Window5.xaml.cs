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
using System.Windows.Shapes;

namespace פרויקט
{
    /// <summary>
    /// Interaction logic for Window5.xaml
    /// </summary>
    public partial class Window5 : Page
    {
#pragma warning disable CS0169 // The field 'Window5.tbAge1' is never used
        int tbAge1;
#pragma warning restore CS0169 // The field 'Window5.tbAge1' is never used
#pragma warning disable CS0414 // The field 'Window5.rightNUserAge' is assigned but its value is never used
        bool rightNUserAge = true;
#pragma warning restore CS0414 // The field 'Window5.rightNUserAge' is assigned but its value is never used
        public Window5(UserDTO user = null)
        {
            InitializeComponent();

            // אם קיבלנו משתמש (כלומר אנחנו במצב "עריכה") - נמלא את השדות
            if (user != null)
            {
                tbPassword.Text = user.Password;
                tbId.Text = user.id;
                tbFirstName.Text = user.FirstName;
                tbLastName.Text = user.LastName;
                // בודקים שהגיל לא ריק לפני שהופכים אותו לטקסט
                if (user.Age != null)
                {
                    tbAge.Text = user.Age.ToString();
                }

                tbMedicalCenter.Text = user.MedicalCenter;
                tbPhoneNumber.Text = user.PhoneNumber;
                tbSecondPhoneNumber.Text = user.SecondPhoneNumber;
                tbEmail.Text = user.Email;

                if (user.Gender == "זכר") rbMale.IsChecked = true;
                else rbFemale.IsChecked = true;

                chkIsClient.IsChecked = (user.UserTypeId == 2);
            }
        }

        private async void SavePatient_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UserDTO user = new UserDTO();
                user.Password = tbPassword.Text;
                user.id = tbId.Text; // מספר זהות
                user.FirstName = tbFirstName.Text;
                user.LastName = tbLastName.Text;

                int realyAge;
                bool ageToInt = int.TryParse(tbAge.Text, out realyAge);
                if (ageToInt) { user.Age = realyAge; }
                else
                {
                    tbAge.BorderBrush = Brushes.Red;
                    MessageBox.Show("נא להזין גיל תקין");
                    return;
                }

                user.MedicalCenter = tbMedicalCenter.Text;
                user.PhoneNumber = tbPhoneNumber.Text;
                user.SecondPhoneNumber = tbSecondPhoneNumber.Text;
                user.Gender = rbMale.IsChecked == true ? "זכר" : "נקבה";
                user.Email = tbEmail.Text;

                // טיפול בסוג מטופל
                ComboBoxItem selectedItem = (ComboBoxItem)cbRegularPatient.SelectedItem;
                if (selectedItem != null)
                {
                    user.RegularPatient = selectedItem.Content.ToString() == "מטופל קבוע";
                }

                user.UserTypeId = chkIsClient.IsChecked == true ? 2 : 1;
                HttpClient httpClient = new HttpClient();
                // אם את רוצה שהקוד יתמוך גם בעדכון, כדאי להשתמש בכתובת שיוצרת "שמירה או עדכון"
                string address = "https://localhost:44335/api/User/Register";
                string stringParameter = JsonConvert.SerializeObject(user);
                StringContent content = new StringContent(stringParameter, Encoding.UTF8, "application/json");
                // שימוש ב-await במקום .Result כדי שהמסך לא יקפא
                HttpResponseMessage response = await httpClient.PostAsync(address, content);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("הנתונים נשמרו בהצלחה!", "אישור");

                    // חזרה לעמוד הקודם (רשימת המטופלים) אחרי השמירה
                    if (this.NavigationService.CanGoBack)
                        this.NavigationService.GoBack();
                }
                else
                {
                    MessageBox.Show("שגיאה בשמירת הנתונים: " + response.ReasonPhrase);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("וודאי שכל השדות מלאים כראוי: " + ex.Message);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            if (this.NavigationService.CanGoBack)
                this.NavigationService.GoBack();
        }

        private void ScheduleAppointment_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Window6());
        }

    }
}