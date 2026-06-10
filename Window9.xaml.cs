using System;
using System.Windows;
using ProjectDTO;

namespace פרויקט
{
    public partial class Window9 : Window
    {
        private UserDTO currentUser;
        public Window9()
        {
            InitializeComponent();
        }

        // הבנאי האמיתי שבו נשתמש כשנעבור ממסך ההתחברות
        public Window9(UserDTO user)
        {
            InitializeComponent();
            currentUser = user;

            // עדכון הודעת הברכה עם השם של המטופל מה-DTO
            if (currentUser != null)
            {
                TxtWelcome.Text = $"שלום, {currentUser.FirstName} {currentUser.LastName}";
            }
        }

        // לחיצה על "התורים שלי"
        private void BtnMyAppointments_Click(object sender, RoutedEventArgs e)
        {
            // כאן אנחנו פותחים את חלון 7 ושולחים לו את המשתמש כדי שידע לסנן רק את התורים שלו
            Window7 appointmentsWin = new Window7(currentUser);
            appointmentsWin.Show();
            this.Hide(); // מסתיר את התפריט הראשי בזמן שצופים בתורים
        }

        // לחיצה על "שיעורי הבית שלי"
        private void BtnMyHomework_Click(object sender, RoutedEventArgs e)
        {
            // יצירת חלון חדש (נניח Window10) שיציג רשימה של כל שיעורי הבית
            // נשלח לו את ה-ID של המשתמש כדי שימשוך רק את שיעורי הבית שלו מה-DB
            MessageBox.Show($"{currentUser.FirstName}, מיד נפתח לך דף עם כל שיעורי הבית שנרשמו עבורך.");

            // דוגמה לפתיחת חלון עתידי:
            // Window10 homeworkWin = new Window10(currentUser.UserId);
            // homeworkWin.Show();
        }
    }
}
