using System.Windows;
using System.Windows.Controls;
using EduGrade.Data.Models;
using EduGrade.Data.Repositories;
using Microsoft.Data.SqlClient;

namespace EduGrade.App
{
    public partial class MainWindow : Window
    {
        private readonly StudentRepository _students = new();
        private readonly StudentGroupRepository _groups = new();
        private readonly GradeRepository _grades = new();

        public MainWindow()
        {
            InitializeComponent();
            try
            {
                LoadGroups();
                LoadStudents();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Не вдалося підключитися до бази даних: " + ex.Message);
            }
        }

        private void LoadGroups(int? selectGroupId = null)
        {
            var groups = _groups.GetAll();
            GroupComboBox.ItemsSource = groups;
            GroupComboBox.SelectedValue = selectGroupId ?? groups.FirstOrDefault()?.Id;
        }

        private void LoadStudents()
        {
            StudentsGrid.ItemsSource = _students.GetAllStudents();
        }

        private void AddGroup_Click(object sender, RoutedEventArgs e)
        {
            string name = NewGroupTextBox.Text.Trim();
            if (name.Length == 0)
            {
                MessageBox.Show("Введіть назву групи!");
                return;
            }

            try
            {
                int newId = _groups.Add(name);
                NewGroupTextBox.Clear();
                LoadGroups(newId);
            }
            catch (SqlException ex) when (ex.Number is 2627 or 2601)
            {
                MessageBox.Show("Така група вже існує!");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Помилка БД: " + ex.Message);
            }
        }

        private void AddStudent_Click(object sender, RoutedEventArgs e)
        {
            string fullName = FullNameTextBox.Text.Trim();
            if (fullName.Length == 0)
            {
                MessageBox.Show("Введіть ПІБ студента!");
                return;
            }
            if (GroupComboBox.SelectedValue is not int groupId)
            {
                MessageBox.Show("Виберіть групу!");
                return;
            }

            try
            {
                _students.AddStudent(fullName, groupId);
                FullNameTextBox.Clear();
                LoadStudents();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Помилка БД: " + ex.Message);
            }
        }

        private void DeleteStudent_Click(object sender, RoutedEventArgs e)
        {
            if (StudentsGrid.SelectedItem is not Student student)
            {
                MessageBox.Show("Будь ласка, виберіть студента в таблиці!");
                return;
            }

            var answer = MessageBox.Show(
                $"Видалити студента «{student.FullName}» разом з усіма його оцінками?",
                "Підтвердження", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (answer != MessageBoxResult.Yes) return;

            try
            {
                _students.DeleteStudent(student.Id);
                LoadStudents();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Помилка БД: " + ex.Message);
            }
        }

        private void AddGrade_Click(object sender, RoutedEventArgs e)
        {
            if (StudentsGrid.SelectedItem is not Student student)
            {
                MessageBox.Show("Спочатку виберіть студента в таблиці!");
                return;
            }

            string subject = SubjectTextBox.Text.Trim();
            if (subject.Length == 0)
            {
                MessageBox.Show("Введіть назву предмета!");
                return;
            }
            if (!int.TryParse(GradeValueTextBox.Text, out int gradeValue) || gradeValue < 0 || gradeValue > 100)
            {
                MessageBox.Show("Оцінка має бути цілим числом від 0 до 100!");
                return;
            }

            try
            {
                _grades.AddGrade(student.Id, subject, gradeValue);
                SubjectTextBox.Clear();
                GradeValueTextBox.Clear();
                GradesGrid.ItemsSource = _grades.GetGradesByStudent(student.Id);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Помилка БД: " + ex.Message);
            }
        }

        private void StudentsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (StudentsGrid.SelectedItem is Student student)
                GradesGrid.ItemsSource = _grades.GetGradesByStudent(student.Id);
            else
                GradesGrid.ItemsSource = null;
        }
    }
}