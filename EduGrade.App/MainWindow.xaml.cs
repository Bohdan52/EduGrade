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
        private readonly SubjectRepository _subjects = new();
        private readonly TeacherRepository _teachers = new();
        private readonly AcademicPeriodRepository _periods = new();
        private readonly CourseAssignmentRepository _assignments = new();

        public MainWindow()
        {
            InitializeComponent();
            try
            {
                LoadGroups();
                LoadSubjects();
                LoadStudents();
                LoadTeachers();
                LoadPeriods();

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
        private void LoadSubjects(int? selectSubjectId = null)
        {
            var subjects = _subjects.GetAll();
            SubjectComboBox.ItemsSource = subjects;
            SubjectComboBox.SelectedValue = selectSubjectId ?? subjects.FirstOrDefault()?.Id;
        }

        private void LoadStudents()
        {
            StudentsGrid.ItemsSource = _students.GetAllStudents();
        }
        private void LoadTeachers() => TeachersGrid.ItemsSource = _teachers.GetAll();
        private void LoadPeriods() => PeriodsGrid.ItemsSource = _periods.GetAll();

        private void AddTeacher_Click(object sender, RoutedEventArgs e)
        {
            string fullName = TeacherNameTextBox.Text.Trim();
            string position = TeacherPositionTextBox.Text.Trim();
            if (fullName.Length == 0)
            {
                MessageBox.Show("Введіть ПІБ викладача!");
                return;
            }

            try
            {
                _teachers.Add(fullName, position.Length == 0 ? null : position);
                TeacherNameTextBox.Clear();
                TeacherPositionTextBox.Clear();
                LoadTeachers();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Помилка БД: " + ex.Message);
            }
        }

        private void DeleteTeacher_Click(object sender, RoutedEventArgs e)
        {
            if (TeachersGrid.SelectedItem is not Teacher teacher)
            {
                MessageBox.Show("Виберіть викладача в таблиці!");
                return;
            }

            try
            {
                _teachers.Delete(teacher.Id);
                LoadTeachers();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("Не можна видалити: до викладача прив'язані інші записи.");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Помилка БД: " + ex.Message);
            }
        }

        private void AddPeriod_Click(object sender, RoutedEventArgs e)
        {
            string name = PeriodNameTextBox.Text.Trim();
            if (name.Length == 0)
            {
                MessageBox.Show("Введіть назву семестру!");
                return;
            }
            if (PeriodStartPicker.SelectedDate is not DateTime start || PeriodEndPicker.SelectedDate is not DateTime end)
            {
                MessageBox.Show("Вкажіть дати початку й кінця!");
                return;
            }
            if (end <= start)
            {
                MessageBox.Show("Дата кінця має бути пізніше за дату початку!");
                return;
            }

            try
            {
                _periods.Add(name, start, end);
                PeriodNameTextBox.Clear();
                PeriodStartPicker.SelectedDate = null;
                PeriodEndPicker.SelectedDate = null;
                LoadPeriods();
            }
            catch (SqlException ex) when (ex.Number is 2627 or 2601)
            {
                MessageBox.Show("Семестр з такою назвою вже існує!");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Помилка БД: " + ex.Message);
            }
        }

        private void DeletePeriod_Click(object sender, RoutedEventArgs e)
        {
            if (PeriodsGrid.SelectedItem is not AcademicPeriod period)
            {
                MessageBox.Show("Виберіть семестр у таблиці!");
                return;
            }

            try
            {
                _periods.Delete(period.Id);
                LoadPeriods();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("Не можна видалити: до семестру прив'язані інші записи.");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Помилка БД: " + ex.Message);
            }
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
        private void AddSubject_Click(object sender, RoutedEventArgs e)
        {
            string name = NewSubjectTextBox.Text.Trim();
            if (name.Length == 0)
            {
                MessageBox.Show("Введіть назву дисципліни!");
                return;
            }

            try
            {
                int newId = _subjects.Add(name);
                NewSubjectTextBox.Clear();
                LoadSubjects(newId);
            }
            catch (SqlException ex) when (ex.Number is 2627 or 2601)
            {
                MessageBox.Show("Така дисципліна вже існує!");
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

            if (SubjectComboBox.SelectedValue is not int subjectId)
            {
                MessageBox.Show("Виберіть дисципліну!");
                return;
            }
            if (!int.TryParse(GradeValueTextBox.Text, out int gradeValue) || gradeValue < 0 || gradeValue > 100)
            {
                MessageBox.Show("Оцінка має бути цілим числом від 0 до 100!");
                return;
            }

            try
            {
                _grades.AddGrade(student.Id, subjectId, gradeValue);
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
            {
                FullNameTextBox.Text = student.FullName;
                GroupComboBox.SelectedValue = student.GroupId;
                GradesGrid.ItemsSource = _grades.GetGradesByStudent(student.Id);
            }
            else
            {
                GradesGrid.ItemsSource = null;
            }
        }
        private void UpdateStudent_Click(object sender, RoutedEventArgs e)
        {
            if (StudentsGrid.SelectedItem is not Student student)
            {
                MessageBox.Show("Виберіть студента в таблиці!");
                return;
            }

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
                _students.UpdateStudent(student.Id, fullName, groupId);
                FullNameTextBox.Clear();
                LoadStudents();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Помилка БД: " + ex.Message);
            }
        }

        private void DeleteGrade_Click(object sender, RoutedEventArgs e)
        {
            if (GradesGrid.SelectedItem is not Grade grade)
            {
                MessageBox.Show("Виберіть оцінку в таблиці!");
                return;
            }

            try
            {
                _grades.DeleteGrade(grade.Id);
                GradesGrid.ItemsSource = _grades.GetGradesByStudent(grade.StudentId);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Помилка БД: " + ex.Message);
            }
        }
        private void AddGroupWithStudent_Click(object sender, RoutedEventArgs e)
        {
            string groupName = NewGroupTextBox.Text.Trim();
            string fullName = FullNameTextBox.Text.Trim();
            if (groupName.Length == 0)
            {
                MessageBox.Show("Введіть назву нової групи!");
                return;
            }
            if (fullName.Length == 0)
            {
                MessageBox.Show("Введіть ПІБ першого студента (поле «ПІБ» у блоці «Студенти»)!");
                return;
            }

            try
            {
                var (groupId, _) = _students.AddGroupWithStudent(groupName, fullName);
                NewGroupTextBox.Clear();
                FullNameTextBox.Clear();
                LoadGroups(groupId);
                LoadStudents();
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
        private void MainTabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.OriginalSource != MainTabs) return;

            if (MainTabs.SelectedItem == AssignmentsTab)
                LoadAssignmentsTab();
        }

        private void LoadAssignmentsTab()
        {
            try
            {
                AssignGroupCombo.ItemsSource = _groups.GetAll();
                AssignSubjectCombo.ItemsSource = _subjects.GetAll();
                AssignTeacherCombo.ItemsSource = _teachers.GetAll();
                AssignPeriodCombo.ItemsSource = _periods.GetAll();
                AssignGroupCombo.SelectedIndex = 0;
                AssignSubjectCombo.SelectedIndex = 0;
                AssignTeacherCombo.SelectedIndex = 0;
                AssignPeriodCombo.SelectedIndex = 0;
                AssignmentsGrid.ItemsSource = _assignments.GetAll();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Помилка БД: " + ex.Message);
            }
        }

        private void AddAssignment_Click(object sender, RoutedEventArgs e)
        {
            if (AssignGroupCombo.SelectedValue is not int groupId ||
                AssignSubjectCombo.SelectedValue is not int subjectId ||
                AssignTeacherCombo.SelectedValue is not int teacherId ||
                AssignPeriodCombo.SelectedValue is not int periodId)
            {
                MessageBox.Show("Виберіть групу, дисципліну, викладача та семестр!");
                return;
            }

            string controlType = ((ComboBoxItem)AssignControlCombo.SelectedItem).Content.ToString()!;

            try
            {
                _assignments.Add(groupId, subjectId, teacherId, periodId, controlType);
                AssignmentsGrid.ItemsSource = _assignments.GetAll();
            }
            catch (SqlException ex) when (ex.Number is 2627 or 2601)
            {
                MessageBox.Show("Ця група вже вивчає цю дисципліну в обраному семестрі!");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Помилка БД: " + ex.Message);
            }
        }

        private void DeleteAssignment_Click(object sender, RoutedEventArgs e)
        {
            if (AssignmentsGrid.SelectedItem is not CourseAssignment assignment)
            {
                MessageBox.Show("Виберіть призначення в таблиці!");
                return;
            }

            try
            {
                _assignments.Delete(assignment.Id);
                AssignmentsGrid.ItemsSource = _assignments.GetAll();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("Не можна видалити: за цим призначенням уже є заняття.");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Помилка БД: " + ex.Message);
            }
        }
    }
}