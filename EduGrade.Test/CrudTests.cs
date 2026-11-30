using EduGrade.Data.Models;
using EduGrade.Data.Repositories;
using Microsoft.Data.SqlClient;
using Xunit;

namespace EduGrade.Tests
{
    public class CrudTests : IDisposable
    {
        private readonly StudentGroupRepository _groups = new();
        private readonly StudentRepository _students = new();
        private readonly SubjectRepository _subjects = new();
        private readonly GradeRepository _grades = new();

        private readonly string _tag = Guid.NewGuid().ToString("N")[..8];
        private int _counter;

        private readonly List<int> _groupIds = new();
        private readonly List<int> _subjectIds = new();
        private readonly List<int> _studentIds = new();
        private readonly TeacherRepository _teachers = new();
        private readonly AcademicPeriodRepository _periods = new();
        private readonly List<int> _teacherIds = new();
        private readonly List<int> _periodIds = new();
        private readonly LessonTypeRepository _lessonTypes = new();
        private readonly CourseAssignmentRepository _assignments = new();
        private readonly List<int> _lessonTypeIds = new();
        private readonly List<int> _assignmentIds = new();



        // ---------- допоміжні методи ----------

        private string NextName(string prefix) => $"{prefix}_{_tag}_{++_counter}";

        private int NewGroup()
        {
            int id = _groups.Add(NextName("G"));
            _groupIds.Add(id);
            return id;
        }

        private int NewSubject()
        {
            int id = _subjects.Add(NextName("S"));
            _subjectIds.Add(id);
            return id;
        }

        private int NewStudent(int groupId)
        {
            string name = NextName("Student");
            _students.AddStudent(name, groupId);
            int id = _students.GetAllStudents().Single(s => s.FullName == name).Id;
            _studentIds.Add(id);
            return id;
        }

        private int NewTeacher()
        {
            int id = _teachers.Add(NextName("Teacher"), "доцент");
            _teacherIds.Add(id);
            return id;
        }

        private int NewPeriod()
        {
            int id = _periods.Add(NextName("P"), new DateTime(2030, 9, 1), new DateTime(2031, 1, 31));
            _periodIds.Add(id);
            return id;
        }
        private int NewLessonType()
        {
            int id = _lessonTypes.Add(NextName("LT"));
            _lessonTypeIds.Add(id);
            return id;
        }

        private int NewAssignment(string controlType = "залік")
        {
            int id = _assignments.Add(NewGroup(), NewSubject(), NewTeacher(), NewPeriod(), controlType);
            _assignmentIds.Add(id);
            return id;
        }

        /// <summary>Прибирає тестові дані: спочатку студенти (оцінки видаляються каскадно), потім дисципліни й групи.</summary>
        public void Dispose()
        {
            foreach (var id in _assignmentIds) _assignments.Delete(id);
            foreach (var id in _studentIds) _students.DeleteStudent(id);
            foreach (var id in _lessonTypeIds) _lessonTypes.Delete(id);
            foreach (var id in _subjectIds) _subjects.Delete(id);
            foreach (var id in _groupIds) _groups.Delete(id);
            foreach (var id in _teacherIds) _teachers.Delete(id);
            foreach (var id in _periodIds) _periods.Delete(id);
        }

        // ---------- групи ----------

        [Fact]
        public void Group_Add_Update_Delete()
        {
            int id = NewGroup();
            Assert.Contains(_groups.GetAll(), g => g.Id == id);

            string newName = NextName("Renamed");
            _groups.Update(id, newName);
            Assert.Equal(newName, _groups.GetAll().Single(g => g.Id == id).Name);

            _groups.Delete(id);
            Assert.DoesNotContain(_groups.GetAll(), g => g.Id == id);
        }

        [Fact]
        public void Group_DuplicateName_ViolatesUnique()
        {
            string name = NextName("Dup");
            _groupIds.Add(_groups.Add(name));

            var ex = Assert.Throws<SqlException>(() => _groups.Add(name));
            Assert.True(ex.Number is 2627 or 2601);
        }

        [Fact]
        public void Group_WithStudents_CannotBeDeleted()
        {
            int groupId = NewGroup();
            NewStudent(groupId);

            var ex = Assert.Throws<SqlException>(() => _groups.Delete(groupId));
            Assert.Equal(547, ex.Number);  
        }

        // ---------- дисципліни ----------

        [Fact]
        public void Subject_Add_Update_Delete()
        {
            int id = NewSubject();
            Assert.Contains(_subjects.GetAll(), s => s.Id == id);

            string newName = NextName("Renamed");
            _subjects.Update(id, newName);
            Assert.Equal(newName, _subjects.GetAll().Single(s => s.Id == id).Name);

            _subjects.Delete(id);
            Assert.DoesNotContain(_subjects.GetAll(), s => s.Id == id);
        }

        [Fact]
        public void Subject_WithGrades_CannotBeDeleted()
        {
            int studentId = NewStudent(NewGroup());
            int subjectId = NewSubject();
            _grades.AddGrade(studentId, subjectId, 90);

            var ex = Assert.Throws<SqlException>(() => _subjects.Delete(subjectId));
            Assert.Equal(547, ex.Number);
        }

        // ---------- студенти ----------

        [Fact]
        public void Student_Add_Update_Delete()
        {
            int groupA = NewGroup();
            int groupB = NewGroup();
            int id = NewStudent(groupA);

            string newName = NextName("Updated");
            _students.UpdateStudent(id, newName, groupB);

            var student = _students.GetAllStudents().Single(s => s.Id == id);
            Assert.Equal(newName, student.FullName);
            Assert.Equal(groupB, student.GroupId);

            _students.DeleteStudent(id);
            Assert.DoesNotContain(_students.GetAllStudents(), s => s.Id == id);
        }

        [Fact]
        public void Student_Add_WithUnknownGroup_ViolatesForeignKey()
        {
            var ex = Assert.Throws<SqlException>(() => _students.AddStudent(NextName("X"), -1));
            Assert.Equal(547, ex.Number);
        }

        [Fact]
        public void Student_Delete_RemovesGradesCascade()
        {
            int studentId = NewStudent(NewGroup());
            int subjectId = NewSubject();
            _grades.AddGrade(studentId, subjectId, 80);
            Assert.Single(_grades.GetGradesByStudent(studentId));

            _students.DeleteStudent(studentId);

            Assert.Empty(_grades.GetGradesByStudent(studentId));
        }

        // ---------- оцінки ----------

        [Fact]
        public void Grade_Add_Update_Delete()
        {
            int studentId = NewStudent(NewGroup());
            int subjectA = NewSubject();
            int subjectB = NewSubject();

            _grades.AddGrade(studentId, subjectA, 70);
            Grade grade = _grades.GetGradesByStudent(studentId).Single();
            Assert.Equal(subjectA, grade.SubjectId);
            Assert.Equal(70, grade.GradeValue);

            _grades.UpdateGrade(grade.Id, subjectB, 95);
            grade = _grades.GetGradesByStudent(studentId).Single();
            Assert.Equal(subjectB, grade.SubjectId);
            Assert.Equal(95, grade.GradeValue);

            _grades.DeleteGrade(grade.Id);
            Assert.Empty(_grades.GetGradesByStudent(studentId));
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(101)]
        public void Grade_OutOfRange_ViolatesCheck(int value)
        {
            int studentId = NewStudent(NewGroup());
            int subjectId = NewSubject();

            var ex = Assert.Throws<SqlException>(() => _grades.AddGrade(studentId, subjectId, value));
            Assert.Equal(547, ex.Number); 
        }

        [Theory]
        [InlineData(0)]
        [InlineData(100)]
        public void Grade_Boundaries_AreAccepted(int value)
        {
            int studentId = NewStudent(NewGroup());
            int subjectId = NewSubject();

            _grades.AddGrade(studentId, subjectId, value);

            Assert.Equal(value, _grades.GetGradesByStudent(studentId).Single().GradeValue);
        }

        // ---------- збережена процедура ----------

        [Fact]
        public void AddGrade_UnknownStudent_RaisesError()
        {
            int subjectId = NewSubject();

            var ex = Assert.Throws<SqlException>(() => _grades.AddGrade(-1, subjectId, 50));
            Assert.Contains("Студента", ex.Message);
        }

        [Fact]
        public void AddGrade_UnknownSubject_RaisesError()
        {
            int studentId = NewStudent(NewGroup());

            var ex = Assert.Throws<SqlException>(() => _grades.AddGrade(studentId, -1, 50));
            Assert.Contains("Дисципліни", ex.Message);
        }
        // ---------- процедура на дві таблиці ----------

        [Fact]
        public void AddGroupWithStudent_CreatesBothRows()
        {
            string groupName = NextName("G");
            string studentName = NextName("Student");

            var (groupId, studentId) = _students.AddGroupWithStudent(groupName, studentName);
            _groupIds.Add(groupId);
            _studentIds.Add(studentId);

            Assert.Contains(_groups.GetAll(), g => g.Id == groupId && g.Name == groupName);
            var student = _students.GetAllStudents().Single(s => s.Id == studentId);
            Assert.Equal(studentName, student.FullName);
            Assert.Equal(groupId, student.GroupId);
        }

        [Fact]
        public void AddGroupWithStudent_DuplicateGroup_CreatesNothing()
        {
            string groupName = NextName("G");
            _groupIds.Add(_groups.Add(groupName));
            string studentName = NextName("Student");

            var ex = Assert.Throws<SqlException>(() => _students.AddGroupWithStudent(groupName, studentName));

            Assert.True(ex.Number is 2627 or 2601);
            Assert.DoesNotContain(_students.GetAllStudents(), s => s.FullName == studentName);
        }

        [Fact]
        public void AddGroupWithStudent_InvalidStudent_RollsBackGroup()
        {
            string groupName = NextName("G");

            Assert.Throws<SqlException>(() => _students.AddGroupWithStudent(groupName, null));

            Assert.DoesNotContain(_groups.GetAll(), g => g.Name == groupName);
        }
        // ---------- викладачі ----------

        [Fact]
        public void Teacher_Add_Update_Delete()
        {
            int id = NewTeacher();
            Assert.Contains(_teachers.GetAll(), t => t.Id == id);

            string newName = NextName("Updated");
            _teachers.Update(id, newName, null);
            var teacher = _teachers.GetAll().Single(t => t.Id == id);
            Assert.Equal(newName, teacher.FullName);
            Assert.Null(teacher.Position);

            _teachers.Delete(id);
            Assert.DoesNotContain(_teachers.GetAll(), t => t.Id == id);
        }

        // ---------- семестри ----------

        [Fact]
        public void Period_Add_Update_Delete()
        {
            int id = NewPeriod();
            Assert.Contains(_periods.GetAll(), p => p.Id == id);

            string newName = NextName("Renamed");
            _periods.Update(id, newName, new DateTime(2030, 9, 2), new DateTime(2031, 2, 1));
            var period = _periods.GetAll().Single(p => p.Id == id);
            Assert.Equal(newName, period.Name);
            Assert.Equal(new DateTime(2030, 9, 2), period.StartDate);
            Assert.Equal(new DateTime(2031, 2, 1), period.EndDate);

            _periods.Delete(id);
            Assert.DoesNotContain(_periods.GetAll(), p => p.Id == id);
        }

        [Fact]
        public void Period_EndNotAfterStart_ViolatesCheck()
        {
            var ex = Assert.Throws<SqlException>(() =>
                _periods.Add(NextName("P"), new DateTime(2030, 9, 1), new DateTime(2030, 9, 1)));
            Assert.Equal(547, ex.Number);
        }
        // ---------- типи занять ----------

        [Fact]
        public void LessonType_Add_Update_Delete()
        {
            int id = NewLessonType();
            Assert.Contains(_lessonTypes.GetAll(), t => t.Id == id);

            string newName = NextName("Renamed");
            _lessonTypes.Update(id, newName);
            Assert.Equal(newName, _lessonTypes.GetAll().Single(t => t.Id == id).Name);

            _lessonTypes.Delete(id);
            Assert.DoesNotContain(_lessonTypes.GetAll(), t => t.Id == id);
        }

        // ---------- призначення викладання ----------

        [Fact]
        public void Assignment_Add_Update_Delete()
        {
            int id = NewAssignment("залік");
            var created = _assignments.GetAll().Single(a => a.Id == id);
            Assert.Equal("залік", created.ControlType);

            int newGroup = NewGroup();
            int newSubject = NewSubject();
            int newTeacher = NewTeacher();
            int newPeriod = NewPeriod();
            _assignments.Update(id, newGroup, newSubject, newTeacher, newPeriod, "іспит");

            var updated = _assignments.GetAll().Single(a => a.Id == id);
            Assert.Equal(newGroup, updated.GroupId);
            Assert.Equal(newSubject, updated.SubjectId);
            Assert.Equal(newTeacher, updated.TeacherId);
            Assert.Equal(newPeriod, updated.PeriodId);
            Assert.Equal("іспит", updated.ControlType);

            _assignments.Delete(id);
            Assert.DoesNotContain(_assignments.GetAll(), a => a.Id == id);
        }

        [Fact]
        public void Assignment_SameGroupSubjectPeriod_ViolatesUnique()
        {
            int groupId = NewGroup();
            int subjectId = NewSubject();
            int periodId = NewPeriod();

            _assignmentIds.Add(_assignments.Add(groupId, subjectId, NewTeacher(), periodId, "залік"));

            var ex = Assert.Throws<SqlException>(() =>
                _assignments.Add(groupId, subjectId, NewTeacher(), periodId, "іспит"));
            Assert.True(ex.Number is 2627 or 2601);
        }

        [Fact]
        public void Assignment_InvalidControlType_ViolatesCheck()
        {
            var ex = Assert.Throws<SqlException>(() =>
                _assignments.Add(NewGroup(), NewSubject(), NewTeacher(), NewPeriod(), "екзамен"));
            Assert.Equal(547, ex.Number);
        }

        [Fact]
        public void Assignment_BlocksDeletingGroup()
        {
            int assignmentId = NewAssignment();
            int groupId = _assignments.GetAll().Single(a => a.Id == assignmentId).GroupId;

            var ex = Assert.Throws<SqlException>(() => _groups.Delete(groupId));
            Assert.Equal(547, ex.Number);
        }
    }
}