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
using EduGrade.Data.Repositories;

namespace EduGrade.App  
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var repo = new StudentRepository();
            var students = repo.GetAllStudents();

            StudentsGrid.ItemsSource = students;
        }
        private void AddStudent_Click(object sender, RoutedEventArgs e)
        {
            string fullName = FullNameTextBox.Text;
            string groupName = GroupNameTextBox.Text;

            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(groupName))
            {
                MessageBox.Show("Будь ласка, заповніть усі поля!");
                return;
            }

            var repo = new StudentRepository();
            repo.AddStudent(fullName, groupName);

            FullNameTextBox.Clear();
            GroupNameTextBox.Clear();

            StudentsGrid.ItemsSource = repo.GetAllStudents();
        }
        private void DeleteStudent_Click(object sender, RoutedEventArgs e)
        {
            var selectedStudent = StudentsGrid.SelectedItem as EduGrade.Data.Models.Student;

            if (selectedStudent == null)
            {
                MessageBox.Show("Будь ласка, виберіть студента в таблиці!");
                return;
            }

            var repo = new StudentRepository();
            repo.DeleteStudent(selectedStudent.Id);

            StudentsGrid.ItemsSource = repo.GetAllStudents();
        }
        private void AddGrade_Click(object sender, RoutedEventArgs e)
        {
            var selectedStudent = StudentsGrid.SelectedItem as EduGrade.Data.Models.Student;
            if (selectedStudent == null)
            {
                MessageBox.Show("Спочатку виберіть студента в таблиці!");
                return;
            }

            string subject = SubjectTextBox.Text;
            if (!int.TryParse(GradeValueTextBox.Text, out int gradeValue))
            {
                MessageBox.Show("Оцінка має бути числом!");
                return;
            }

            var repo = new GradeRepository();
            try
            {
                repo.AddGrade(selectedStudent.Id, subject, gradeValue);
                MessageBox.Show("Оцінку успішно додано!");

                SubjectTextBox.Clear();
                GradeValueTextBox.Clear();
                GradesGrid.ItemsSource = repo.GetGradesByStudent(selectedStudent.Id);
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                MessageBox.Show("Помилка БД: " + ex.Message);
            }
        }
        private void StudentsGrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            var selectedStudent = StudentsGrid.SelectedItem as EduGrade.Data.Models.Student;

            if (selectedStudent != null)
            {
                var repo = new GradeRepository();
                GradesGrid.ItemsSource = repo.GetGradesByStudent(selectedStudent.Id);
            }
            else
            {
                GradesGrid.ItemsSource = null;
            }
        }
    }
}