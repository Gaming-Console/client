using פרויקט;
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
using ProjectDTO;
using Newtonsoft.Json;
using System.Net.Http;

namespace פרויקט
{
    /// <summary>
    /// Interaction logic for Window4.xaml
    /// </summary>
    public partial class Window4 : Page
    {
        public DateTime NextAppointment { get; set; }
        List<UserDTO> allPatients = new List<UserDTO>();
        public Window4()
        {
            InitializeComponent();
            LoadPatientsFromServer();
        }
        private void LoadPatientsFromServer()
        {
            try
            {
                HttpClient client = new HttpClient();
                string address = "https://localhost:44335/api/User/GetPatientsOnly";
                HttpResponseMessage response = client.GetAsync(address).Result;
                if (response.IsSuccessStatusCode)
                {
                    string data = response.Content.ReadAsStringAsync().Result;
                    List<UserDTO> allUsers = JsonConvert.DeserializeObject<List<UserDTO>>(data);
                    if (allUsers == null || allUsers.Count == 0)
                    {
                        MessageBox.Show("לא נמצאו משתמשים במערכת");
                    }
                    else
                    {
                        List<UserDTO> patientsOnly = allUsers.Where(u => u.UserTypeId == 2).ToList();
                        PatientsGrid.ItemsSource = patientsOnly;
                        this.allPatients = patientsOnly;
                    }
                }
                else
                {
                    MessageBox.Show("השרת החזיר שגיאה: " + response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בתקשורת: " + ex.Message);
            }
        }
        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (SearchPlaceholder != null)
            {
                // בודק אם המשתמש לא כתב כלום בתיבת החיפוש
                if (SearchTextBox.Text == "")
                {
                    // אם התיבה ריקה, נציג את הטקסט "חפש מטופל..."
                    SearchPlaceholder.Visibility = Visibility.Visible;
                }
                else
                {
                    // אם המשתמש התחיל לכתוב, נסתיר את טקסט הרקע
                    SearchPlaceholder.Visibility = Visibility.Collapsed;
                }
            }

            // --- חלק 2: הכנת משתנים לחיפוש ---

            // קבלת הטקסט שהמשתמש הקליד
            string textFromUser = SearchTextBox.Text;

            // הפיכת הטקסט לאותיות קטנות (כדי שהחיפוש לא יהיה רגיש לאותיות גדולות/קטנות)
            string searchText = textFromUser.ToLower();

            // יצירת רשימה חדשה וריקה שתכיל רק את התוצאות שמתאימות לחיפוש
            List<UserDTO> filteredList = new List<UserDTO>();

            // עוברים על כל מטופל אחד-אחד מתוך הרשימה הכללית ששמרנו (allPatients)
            foreach (UserDTO patient in allPatients)
            {
                if (patient.FirstName != null)
                {
                    // הופכים את השם הפרטי של המטופל הנוכחי לאותיות קטנות לצורך השוואה
                    string firstNameLow = patient.FirstName.ToLower();

                    // בודקים אם השם הפרטי מכיל את מה שהמשתמש הקליד בחיפוש
                    if (firstNameLow.Contains(searchText))
                    {
                        // אם מצאנו התאמה, נוסיף את המטופל לרשימת התוצאות
                        filteredList.Add(patient);

                        // עוברים למטופל הבא (כדי לא להוסיף אותו פעמיים אם גם השם משפחה מתאים)
                        continue;
                    }
                }

                // אם לא מצאנו התאמה בשם הפרטי, נבדוק את שם המשפחה
                if (patient.LastName != null)
                {
                    string lastNameLow = patient.LastName.ToLower();

                    if (lastNameLow.Contains(searchText))
                    {
                        filteredList.Add(patient);
                    }
                }
            }
            // מעדכנים את הטבלה (DataGrid) שתציג רק את הרשימה המסוננת שיצרנו
            PatientsGrid.ItemsSource = filteredList;
        }
           //פונקציה לחזור לדף קודם
        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            if (this.NavigationService != null && this.NavigationService.CanGoBack)
            {
                this.NavigationService.GoBack();
            }
        }
        private void ViewDetails_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Window8());
        }

        private void ScheduleAppointment_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Window6());
        }

        private void EditPatient_Click(object sender, RoutedEventArgs e)
        {
            // מקבלים את המטופל מהשורה שנלחצה
            UserDTO selectedPatient = (UserDTO)((Button)sender).DataContext;

            NavigationService.Navigate(new Window5(selectedPatient));
        }

        private void AddPatient_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Window5());
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            
                try
                {
                    // 1. נחלץ את הרשימה המעודכנת מהטבלה
                    List<UserDTO> updatedPatients = (List<UserDTO>)PatientsGrid.ItemsSource;

                    if (updatedPatients == null || updatedPatients.Count == 0) return;

                    // 2. הכנת הלקוח לתקשורת (HttpClient)
                    HttpClient client = new HttpClient();
                    string address = "https://localhost:44335/api/User/UpdateUsersList"; // ודאי שיש לך נקודת קצה כזו בשרת

                    // 3. הפיכת הרשימה לפורמט JSON
                    string json = JsonConvert.SerializeObject(updatedPatients);
                    StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                    // 4. שליחת הבקשה לשרת (בדרך כלל POST או PUT לעדכון)
                    HttpResponseMessage response = client.PutAsync(address, content).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("השינויים נשמרו בהצלחה בשרת!");
                    }
                    else
                    {
                        MessageBox.Show("שגיאה בשמירה: " + response.StatusCode);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("קרתה שגיאה בזמן השמירה: " + ex.Message);
                }
            
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            //  המרת ה'sender' לאובייקט מסוג כפתור כדי שנוכל לגשת למידע שלו
            Button btn = (Button)sender;

            //  חילוץ הקוד של המטופל שנמצא בתוך ה-Tag של הכפתור
            int idToDelete = (int)btn.Tag;
            MessageBoxResult result = MessageBox.Show("האם את בטוחה שברצונך למחוק מטופל זה?", "אישור מחיקה", MessageBoxButton.YesNo);
            // בדיקה האם המשתמש לחץ על כפתור "Yes"
            if (result == MessageBoxResult.Yes)
            {
                HttpClient client = new HttpClient();
                string url = "https://localhost:44335/api/User/DeleteUser/" + idToDelete;
                HttpResponseMessage response = await client.DeleteAsync(url);
                if (response.IsSuccessStatusCode == true)
                {
                    MessageBox.Show("המטופל נמחק בהצלחה");

                    // קריאה לפונקציה שטוענת את הרשימה מחדש כדי שהמטופל ייעלם מהמסך
                    LoadPatientsFromServer();
                }
                else
                {
                    MessageBox.Show("קרתה שגיאה במחיקה");
                }
            }
        }
    }
}




