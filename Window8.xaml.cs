using Newtonsoft.Json;
using ProjectDTO;
using System;
using System.Net.Http;
using System.Text;
using System.Windows;

namespace פרויקט
{
    public partial class Window8 : Window
    {
        private Window7.AppointmentDisplay currentApp;
        private bool _isPatient;
        public Window8(Window7.AppointmentDisplay selectedApp, bool isPatient)
        {
            InitializeComponent();

            currentApp = selectedApp;
            _isPatient = isPatient;

            // מילוי פרטים בסיסיים
            TxtPatientName.Text = currentApp.PatientName;
            TxtDate.Text = currentApp.AppointmentDate;
            TxtTime.Text = currentApp.AppointmentTime;

            // קריאה לפונקציה שטוענת את הנתונים מהשרת
            LoadExistingData();

            // בדיקה: אם זה מטופל, נסתיר את מה שצריך
            if (_isPatient)
            {
                TxtNotes.Visibility = Visibility.Collapsed;    // הסתרת תיבת ההערות
                LblNotes.Visibility = Visibility.Collapsed;    // הסתרת הכותרת "הערות"
                BtnSave.Visibility = Visibility.Collapsed;     // מטופל לא יכול לשמור
                BtnUpload.Visibility = Visibility.Collapsed;   // מטופל לא מעלה קבצים
                TxtHomework.IsReadOnly = true;                 // מטופל רק קורא

                TxtTitle.Text = "צפייה בסיכום טיפול";        // שינוי כותרת העמוד
                this.Title = "צפייה בסיכום טיפול";
            }
        }

        private async void LoadExistingData()
        {
            try
            {
                HttpClient client = new HttpClient();
                string url = "https://localhost:44335/api/DoneQueue/GetByCode/" + currentApp.OriginalQueue.QueueCode;

                var response = await client.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    DoneQueueDTO existingData = JsonConvert.DeserializeObject<DoneQueueDTO>(content);

                    if (existingData != null)
                    {
                        TxtNotes.Text = existingData.CourseOfTreatment;
                        TxtHomework.Text = existingData.Exercise;
                        ChkCompleted.IsChecked = existingData.ProgressStatus == "True";
                    }
                }
            }
            catch { /* במקרה של שגיאה יישאר ריק */ }
        }

        private async void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DoneQueueDTO currentDone = new DoneQueueDTO();
                currentDone.QueueCode = currentApp.OriginalQueue.QueueCode;
                currentDone.CourseOfTreatment = TxtNotes.Text;
                currentDone.Exercise = TxtHomework.Text;
                currentDone.ProgressStatus = ChkCompleted.IsChecked.ToString();

                HttpClient client = new HttpClient();
                string url = "https://localhost:44335/api/DoneQueue/Update";

                string json = JsonConvert.SerializeObject(currentDone);
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PutAsync(url, content);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("הסיכום נשמר בהצלחה!", "מערכת", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("השרת לא הצליח לשמור.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאת תקשורת: " + ex.Message);
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e) { }
        private void BtnUpload_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}

