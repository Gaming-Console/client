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

namespace פרויקט
{
    public partial class Window7 : Page
    {
        // מחלקה פשוטה שעוזרת לנו להציג את נתוני התור והמטופל יחד ברשימה
        public class AppointmentDisplay
        {
            public int QueueCode { get; set; }
            public string PatientName { get; set; }
            public string AppointmentTime { get; set; }
            public string AppointmentDate { get; set; }
            public QueueDTO OriginalQueue { get; set; }
        }

        // רשימה שתשמור את כל התורים שהגיעו מהשרת
        private List<AppointmentDisplay> allAppointments = new List<AppointmentDisplay>();

        public Window7()
        {
            InitializeComponent();
            // קריאה לפונקציה שטוענת את הנתונים מהשרת ברגע שהעמוד עולה
            LoadDataFromServer();
        }

        // פונקציה שטוענת את הנתונים מהשרת
        private async void LoadDataFromServer()
        {
            try
            {
                HttpClient client = new HttpClient();

                // 1. מביאים את רשימת המשתמשים
                string usersAddress = "https://localhost:44335/api/User/GetUsers";
                HttpResponseMessage usersResponse = await client.GetAsync(usersAddress);

                // 2. מביאים את רשימת התורים
                string queuesAddress = "https://localhost:44335/api/Queue/GetAllQueues";
                HttpResponseMessage queuesResponse = await client.GetAsync(queuesAddress);

                if (usersResponse.IsSuccessStatusCode && queuesResponse.IsSuccessStatusCode)
                {
                    string usersJson = await usersResponse.Content.ReadAsStringAsync();
                    string queuesJson = await queuesResponse.Content.ReadAsStringAsync();

                    List<UserDTO> usersList = JsonConvert.DeserializeObject<List<UserDTO>>(usersJson);
                    List<QueueDTO> queuesList = JsonConvert.DeserializeObject<List<QueueDTO>>(queuesJson);

                    if (usersList != null && queuesList != null)
                    {
                        List<AppointmentDisplay> displayList = new List<AppointmentDisplay>();

                        // לולאה שעוברת על כל התורים ומחברת אותם לשם המטופל
                        foreach (QueueDTO queueItem in queuesList)
                        {
                            // עדכון: משתמשים ב-PatyentCode כפי שביקשת
                            UserDTO matchedUser = usersList.FirstOrDefault(u => u.UserId == queueItem.PatientCode);

                            AppointmentDisplay newItem = new AppointmentDisplay();
                            newItem.QueueCode = queueItem.QueueCode;
                            newItem.OriginalQueue = queueItem;

                            if (matchedUser != null)
                            {
                                newItem.PatientName = matchedUser.FullName;
                            }
                            else
                            {
                                newItem.PatientName = "מטופל לא ידוע";
                            }

                            newItem.AppointmentTime = queueItem.StartTime.ToString(@"hh\:mm");
                            newItem.AppointmentDate = queueItem.StarteDate.ToShortDateString();
                            displayList.Add(newItem);
                        }

                        // מיון והצגה
                        allAppointments = displayList.OrderBy(item => item.OriginalQueue.StarteDate).ToList();

                        PatientsComboBox.ItemsSource = usersList;
                        AppointmentsListBox.ItemsSource = allAppointments;

                        // בדיקה אם הרשימה ריקה כדי להראות הודעה מתאימה
                        UpdateEmptyState(allAppointments.Count);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בטעינת נתונים: " + ex.Message);
            }
        }

        // פונקציה לעדכון ההודעה "אין תורים"
        private void UpdateEmptyState(int count)
        {
            if (count == 0)
            {
                EmptyStatePanel.Visibility = Visibility.Visible;
            }
            else
            {
                EmptyStatePanel.Visibility = Visibility.Collapsed;
            }
        }

        // פונקציית מחיקה/ביטול תור - זו הפונקציה שחיפשת
        private async void DeleteAppointment_Click(object sender, RoutedEventArgs e)
        {
            Button clickedButton = sender as Button;
            if (clickedButton == null) return;

            AppointmentDisplay selectedApp = clickedButton.Tag as AppointmentDisplay;
            if (selectedApp == null) return;

            MessageBoxResult confirmResult = MessageBox.Show($"האם את בטוחה שברצונך לבטל את התור של {selectedApp.PatientName}?", "אישור ביטול", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (confirmResult == MessageBoxResult.Yes)
            {
                try
                {
                    HttpClient client = new HttpClient();
                    string address = $"https://localhost:44335/api/Queue/DeleteQueue?id={selectedApp.QueueCode}";
                    HttpResponseMessage response = await client.DeleteAsync(address);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("התור בוטל ונמחק בהצלחה.");
                        LoadDataFromServer(); // טעינה מחדש של הרשימה
                    }
                    else
                    {
                        MessageBox.Show("השרת לא הצליח למחוק את התור.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("שגיאה בתקשורת עם השרת: " + ex.Message);
                }
            }
        }

        // כשבוחרים מטופל מהקומבו-בוקס
        private void PatientsComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UserDTO selectedUser = PatientsComboBox.SelectedItem as UserDTO;
            if (selectedUser != null)
            {
                int selectedId = selectedUser.UserId;
                List<AppointmentDisplay> filteredList = new List<AppointmentDisplay>();

                foreach (AppointmentDisplay appointment in allAppointments)
                {
                    // שימוש ב-PatyentCode לסינון
                    if (appointment.OriginalQueue.PatientCode == selectedId)
                    {
                        filteredList.Add(appointment);
                    }
                }

                AppointmentsListBox.ItemsSource = filteredList;
                UpdateEmptyState(filteredList.Count);
            }
        }

        // כשמקלידים בתיבת החיפוש
        private void PatientsComboBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = PatientsComboBox.Text.ToLower().Trim();

            if (string.IsNullOrEmpty(searchText))
            {
                AppointmentsListBox.ItemsSource = allAppointments;
                UpdateEmptyState(allAppointments.Count);
                return;
            }

            List<AppointmentDisplay> searchResults = new List<AppointmentDisplay>();
            foreach (AppointmentDisplay app in allAppointments)
            {
                if (app.PatientName.ToLower().Contains(searchText))
                {
                    searchResults.Add(app);
                }
            }

            AppointmentsListBox.ItemsSource = searchResults;
            UpdateEmptyState(searchResults.Count);
        }

        // סינון לפי זמנים (היום, שבוע, חודש)
        private void FilterAppointments_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            string filterType = btn.Tag.ToString();
            DateTime today = DateTime.Today;
            DateTime endDate = DateTime.MaxValue;

            if (filterType == "Today")
            {
                endDate = today;
            }
            else if (filterType == "Week")
            {
                endDate = today.AddDays(7);
            }
            else if (filterType == "Month")
            {
                endDate = today.AddMonths(1);
            }

            List<AppointmentDisplay> filtered = new List<AppointmentDisplay>();
            foreach (AppointmentDisplay app in allAppointments)
            {
                DateTime appDate = app.OriginalQueue.StarteDate.Date;
                if (appDate >= today && appDate <= endDate)
                {
                    filtered.Add(app);
                }
            }

            AppointmentsListBox.ItemsSource = filtered;
            UpdateEmptyState(filtered.Count);
        }

        // כפתור חזור
        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            if (this.NavigationService.CanGoBack)
            {
                this.NavigationService.GoBack();
            }
            else
            {
                this.NavigationService.Navigate(new Window6());
            }
        }

        // כפתור "צפה בפרטים" (מעבר לסיכום טיפול)
        private void ViewDetails_Click(object sender, RoutedEventArgs e)
        {
            // חילוץ הכפתור והמידע המוצמד אליו (התור הספציפי)
            Button btn = sender as Button;
            if (btn == null) return;

            AppointmentDisplay selectedApp = btn.Tag as AppointmentDisplay;
            if (selectedApp == null) return;

            // בדיקת בטיחות: האם התור הוא עתידי? 
            if (selectedApp.OriginalQueue.StarteDate.Date > DateTime.Today)
            {
                MessageBox.Show("לא ניתן להזין סיכום או שיעורי בית לתור עתידי.", "מידע", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            Window8 summaryWindow = new Window8(selectedApp);

            // שימוש ב-ShowDialog גורם לקוד "לעצור" כאן עד שהמשתמש סוגר את Window8
            summaryWindow.ShowDialog();

            // 4. ריענון הנתונים
            // ברגע ש-Window8 נסגר, אנחנו רוצים ש-Window7 יתעדכן (למשל, יציג V ירוק אם התור סומן כבוצע)
            LoadDataFromServer();
        }
    }
    }



