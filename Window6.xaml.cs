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
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using static System.Net.WebRequestMethods;
using static פרויקט.Window4;


namespace פרויקט
{
    /// <summary>
    /// Interaction logic for Window6.xaml
    /// </summary>
    public partial class Window6 : Page
    {
        private DateTime selectedDate;
        private Button lastSelectedTimeButton = null;
        string selectedHour = "";

        // 6. שמירת התור עם סיכום
        private void SaveAppointment_Click(object sender, RoutedEventArgs e)
        {
            עUserDTO user = (UserDTO)PatientsComboBox.SelectedItem;

            if (user == null || string.IsNullOrEmpty(selectedHour))
            {
                MessageBox.Show("בבקשה תבחרי מטופל ושעה");
                return;
            }
            if (!int.TryParse(NumOfTreatmentsTextBox.Text, out int totalTreatments) || totalTreatments <= 0)
            {
                totalTreatments = 1; // ברירת מחדל לטיפול אחד
            }
            bool allSaved = true;

            // הלולאה שרצה כמספר הטיפולים המבוקש
            for (int i = 0; i < totalTreatments; i++)
            {
                QueueDTO queueDTO = new QueueDTO();
                DateTime currentAppointmentDate = selectedDate.AddDays(i * 7);

                queueDTO.QueueCode = LocalCashe.CntQueue++;
                queueDTO.Day = currentAppointmentDate.DayOfWeek.ToString();
                queueDTO.StarteDate = currentAppointmentDate;
                queueDTO.StartTime = TimeSpan.Parse(selectedHour);
                queueDTO.PatientCode = user.UserId;

                HttpClient httpClient = new HttpClient();
                string address = "https://localhost:44335/api/User/AddQueue";
                string stringParameter = JsonConvert.SerializeObject(queueDTO);
                StringContent content = new StringContent(stringParameter, Encoding.UTF8, "application/json");
                HttpResponseMessage response = httpClient.PostAsync(address, content).Result;

                if (!response.IsSuccessStatusCode)
                {
                    allSaved = false;
                }
            }
            // הודעה סופית למשתמש אחרי שהלולאה נגמרה
            if (allSaved)
            {
                MessageBox.Show($"נקבעו {totalTreatments} תורים בהצלחה!");

                // רענון התצוגה וניקוי שדות
                MainCalendar_SelectedDatesChanged(null, null);
                PatientsComboBox.SelectedIndex = -1;
                selectedHour = "";
                lastSelectedTimeButton = null;
                NumOfTreatmentsTextBox.Text = "1";
            }
            else
            {
                MessageBox.Show("נרשמה שגיאה חלקית בשמירת חלק מהתורים. מומלץ לבדוק את היומן.");
            }
        }

        // 7. סינון תאריכים שבוע/חודש
        private void FilterTime_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            string filterType = btn.Tag.ToString();

            // תמיד נתחיל מהיום
            Calendar.DisplayDateStart = DateTime.Today;

            if (filterType == "Week")
            {
                // שבוע קרוב: מהיום + 7 ימים
                Calendar.DisplayDateEnd = DateTime.Today.AddDays(7);
            }
            else if (filterType == "Month")
            {
                // חודש קרוב: מהיום + 30 ימים (או חודש אחד)
                Calendar.DisplayDateEnd = DateTime.Today.AddMonths(1);
            }
            else if (filterType == "All")
            {
                // הכל: מבטלים את הגבלת הסוף )
                Calendar.DisplayDateEnd = null;
            }
        }
        private void MainCalendar_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
        {
            // זה שורת בחירת יום או שהמשתמש בחר תאריך או אם לא בחר אז ארי ?? זה אומר שאוטומטית נבחר היום
            selectedDate = Calendar.SelectedDate ?? DateTime.Today;
            // אנחנו הופכים את התאריך לטקסט בפורמט שהשרת מבין
            string dateForServer = selectedDate.ToString("yyyy-MM-dd");
            HttpClient client = new HttpClient();
            string address = $"https://localhost:44335/api/User/GetHours?date={dateForServer}";
            HttpResponseMessage response = client.GetAsync(address).Result;
            if (response.IsSuccessStatusCode)
            {
                string data = response.Content.ReadAsStringAsync().Result;
                List<QueueDTO> TimeDTOs = JsonConvert.DeserializeObject<List<QueueDTO>>(data);
                if (TimeDTOs == null)
                {
                    MessageBox.Show("לא נמצאו תורים");
                }
                else
                {
                    foreach (var child in Time.Children)
                    {
                        //  נבדוק אם הפקד הוא כפתור
                        if (child is Button btn)
                        {
                            //  נשמור את השעה שכתובה על הכפתור
                            string hourOnButton = btn.Content.ToString();
                            bool isTaken = false;
                            foreach (QueueDTO q in TimeDTOs)
                            {
                                // נהפוך את השעה מהשרת לטקסט ")
                                string hourFromServer = q.StartTime.ToString(@"hh\:mm");

                                // נבדוק: האם השעה מהשרת שווה לשעה שעל הכפתור?
                                if (hourFromServer == hourOnButton)
                                {
                                    isTaken = true; // מצאנו שהשעה תפוסה!
                                    break;
                                }
                            }
                            if (isTaken == true)
                            {
                                // אם השעה תפוסה - אדום ולא ניתן ללחיצה
                                btn.Background = Brushes.Red;
                                btn.IsEnabled = false;
                            }
                            else
                            {
                                // אם השעה פנויה - ירוק וניתן ללחיצה
                                btn.Background = Brushes.LightGreen;
                                btn.IsEnabled = true;
                            }
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("לא הצליח בעיה בשרת");
            }
        }
        private void TimeButton_Click(object sender, RoutedEventArgs e)
        {

          if (lastSelectedTimeButton != null && lastSelectedTimeButton.IsEnabled)
          {
            lastSelectedTimeButton.Background = Brushes.LightGreen;
          }
          Button btn = (Button)sender;
          selectedHour = btn.Content.ToString();
          btn.Background = Brushes.Blue; 
          lastSelectedTimeButton = btn;
        }



        // 8. כפתור חזור
        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            if (this.NavigationService.CanGoBack)
                this.NavigationService.GoBack();
        }


        private void Page_Loaded(object sender, RoutedEventArgs e)
        {

            try
            {
                HttpClient client = new HttpClient();

                string address = "https://localhost:44335/api/User/GetUsers";

                HttpResponseMessage response = client.GetAsync(address).Result;


                if (response.IsSuccessStatusCode)
                {
                    string data = response.Content.ReadAsStringAsync().Result;

                    List<UserDTO> groupDTOs = JsonConvert.DeserializeObject<List<UserDTO>>(data);
                    if (groupDTOs == null)
                    {
                        MessageBox.Show("לא נמצאו לקוחות");
                    }
                    else
                    PatientsComboBox.DisplayMemberPath = "FullName";
                    PatientsComboBox.ItemsSource = groupDTOs;



                }
                else
                {
                    MessageBox.Show("לא הצליח בעיה בשרת");
                }
            }
            catch
            {
                MessageBox.Show("לא הצליח בעיה בשרת");
            }

        }

        //private void Button_Click(object sender, RoutedEventArgs e)
        //{

           
        //    HttpClient client = new HttpClient();

        //    string address = "https://localhost:44335/api/User/GetUsers";
        //    HttpResponseMessage response = client.GetAsync(address).Result;
        //    string data = response.Content.ReadAsStringAsync().Result;
        //    List<UserDTO> groupDTOs = JsonConvert.DeserializeObject<List<UserDTO>>(data);
        //    if (groupDTOs == null)
        //    {
        //        MessageBox.Show("לא נמצאו לקוחות");
        //    }
        //    foreach (UserDTO item in groupDTOs)
        //    {
        //        if (item.FirstName == PatientsComboBox.Text)
        //        {
        //            LocalCashe.CurrentUser=item;
        //        }
        //    }
        //}
        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            // כרגע ריק, או לתוסיף כאן לוגיקת סינון
        }
    }
}


