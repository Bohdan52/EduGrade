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
        private readonly LessonRepository _lessons = new();
        private readonly JournalEntryRepository _journal = new();
        private readonly List<int> _lessonIds = new();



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
        private (int AssignmentId, int GroupId, List<int> StudentIds) NewJournalSetup(int studentCount = 2)
        {
            int groupId = NewGroup();
            var studentIds = Enumerable.Range(0, studentCount).Select(_ => NewStudent(groupId)).ToList();
            int assignmentId = _assignments.Add(groupId, NewSubject(), NewTeacher(), NewPeriod(), "залік");
            _assignmentIds.Add(assignmentId);
            return (assignmentId, groupId, studentIds);
        }

        private int NewLesson(int assignmentId)
        {
            int id = _lessons.CreateWithJournal(assignmentId, NewLessonType(), new DateTime(2030, 10, 1), "Тема");
            _lessonIds.Add(id);
            return id;
        }

        /// <summary>Прибирає тестові дані: спочатку студенти (оцінки видаляються каскадно), потім дисципліни й групи.</summary>
        public void Dispose()
        {
            foreach (var id in _lessonIds) _lessons.Delete(id);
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
        [Fact]
        public void Subject_UsedInAssignment_CannotBeDeleted()
        {
            int assignmentId = NewAssignment();
            int subjectId = _assignments.GetAll().Single(a => a.Id == assignmentId).SubjectId;

            var ex = Assert.Throws<SqlException>(() => _subjects.Delete(subjectId));
            Assert.Equal(547, ex.Number);
        }

        // ---------- заняття ----------

        [Fact]
        public void Lesson_Create_MakesJournalRowForEveryStudentOfGroup()
        {
            var setup = NewJournalSetup(studentCount: 3);

            int lessonId = NewLesson(setup.AssignmentId);

            var entries = _journal.GetByLesson(lessonId);
            Assert.Equal(3, entries.Count);
            Assert.All(entries, j => Assert.True(j.IsPresent));
            Assert.All(entries, j => Assert.Null(j.GradeValue));
            Assert.Equal(setup.StudentIds.OrderBy(x => x), entries.Select(j => j.StudentId).OrderBy(x => x));
        }

        [Fact]
        public void Lesson_Create_DateOutsidePeriod_CreatesNothing()
        {
            var setup = NewJournalSetup();

            var ex = Assert.Throws<SqlException>(() =>
                _lessons.CreateWithJournal(setup.AssignmentId, NewLessonType(), new DateTime(2040, 1, 1), null));

            Assert.Equal(50001, ex.Number);
            Assert.Empty(_lessons.GetByAssignment(setup.AssignmentId));
        }

        [Fact]
        public void Lesson_Update_And_Delete_RemovesJournalRows()
        {
            var setup = NewJournalSetup();
            int lessonId = NewLesson(setup.AssignmentId);

            int newType = NewLessonType();
            _lessons.Update(lessonId, newType, new DateTime(2030, 11, 5), null);
            var lesson = _lessons.GetByAssignment(setup.AssignmentId).Single();
            Assert.Equal(newType, lesson.LessonTypeId);
            Assert.Equal(new DateTime(2030, 11, 5), lesson.LessonDate);
            Assert.Null(lesson.Topic);

            _lessons.Delete(lessonId);
            Assert.Empty(_lessons.GetByAssignment(setup.AssignmentId));
            Assert.Empty(_journal.GetByLesson(lessonId));   // рядки журналу видалені каскадно
        }

        [Fact]
        public void Assignment_WithLessons_CannotBeDeleted()
        {
            var setup = NewJournalSetup();
            NewLesson(setup.AssignmentId);

            var ex = Assert.Throws<SqlException>(() => _assignments.Delete(setup.AssignmentId));
            Assert.Equal(547, ex.Number);
        }

        // ---------- журнал ----------

        [Fact]
        public void Journal_Update_SavesAttendanceGradeAndComment()
        {
            var setup = NewJournalSetup();
            int lessonId = NewLesson(setup.AssignmentId);
            var entries = _journal.GetByLesson(lessonId);

            _journal.Update(entries[0].Id, true, 95, "Відмінно");
            _journal.Update(entries[1].Id, false, null, "Хворіє");

            var saved = _journal.GetByLesson(lessonId).ToDictionary(j => j.Id);
            Assert.Equal(95, saved[entries[0].Id].GradeValue);
            Assert.Equal("Відмінно", saved[entries[0].Id].Comment);
            Assert.False(saved[entries[1].Id].IsPresent);
            Assert.Null(saved[entries[1].Id].GradeValue);
        }

        [Fact]
        public void Journal_AbsentStudentWithGrade_ViolatesCheck()
        {
            var setup = NewJournalSetup();
            var entry = _journal.GetByLesson(NewLesson(setup.AssignmentId))[0];

            var ex = Assert.Throws<SqlException>(() => _journal.Update(entry.Id, false, 80, null));
            Assert.Equal(547, ex.Number);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(101)]
        public void Journal_GradeOutOfRange_ViolatesCheck(int value)
        {
            var setup = NewJournalSetup();
            var entry = _journal.GetByLesson(NewLesson(setup.AssignmentId))[0];

            var ex = Assert.Throws<SqlException>(() => _journal.Update(entry.Id, true, value, null));
            Assert.Equal(547, ex.Number);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(100)]
        public void Journal_GradeBoundaries_AreAccepted(int value)
        {
            var setup = NewJournalSetup();
            int lessonId = NewLesson(setup.AssignmentId);
            var entry = _journal.GetByLesson(lessonId)[0];

            _journal.Update(entry.Id, true, value, null);

            Assert.Equal(value, _journal.GetByLesson(lessonId).Single(j => j.Id == entry.Id).GradeValue);
        }

        [Fact]
        public void Journal_UpdateMany_IsAtomic()
        {
            var setup = NewJournalSetup();
            int lessonId = NewLesson(setup.AssignmentId);
            var entries = _journal.GetByLesson(lessonId);

            var batch = new[]
            {
        new JournalEntry { Id = entries[0].Id, IsPresent = true,  GradeValue = 90 },     // коректний
        new JournalEntry { Id = entries[1].Id, IsPresent = false, GradeValue = 50 }      // порушує CHECK
    };

            Assert.Throws<SqlException>(() => _journal.UpdateMany(batch));

            // перший рядок теж не збережений
            Assert.Null(_journal.GetByLesson(lessonId).Single(j => j.Id == entries[0].Id).GradeValue);
        }

        [Fact]
        public void Journal_Add_Delete_ForStudentWhoJoinedLater()
        {
            var setup = NewJournalSetup();
            int lessonId = NewLesson(setup.AssignmentId);
            int lateStudentId = NewStudent(setup.GroupId);      // з'явився вже після створення заняття

            int entryId = _journal.Add(lessonId, lateStudentId, true, 77, "Пізніше");
            Assert.Equal(3, _journal.GetByLesson(lessonId).Count);

            _journal.Delete(entryId);
            Assert.Equal(2, _journal.GetByLesson(lessonId).Count);
        }

        [Fact]
        public void Journal_Add_SameStudentTwice_ViolatesUnique()
        {
            var setup = NewJournalSetup();
            int lessonId = NewLesson(setup.AssignmentId);

            var ex = Assert.Throws<SqlException>(() =>
                _journal.Add(lessonId, setup.StudentIds[0], true, null, null));
            Assert.True(ex.Number is 2627 or 2601);
        }

        [Fact]
        public void Student_Delete_RemovesHisJournalRows()
        {
            var setup = NewJournalSetup();
            int lessonId = NewLesson(setup.AssignmentId);

            _students.DeleteStudent(setup.StudentIds[0]);

            Assert.DoesNotContain(_journal.GetByLesson(lessonId), j => j.StudentId == setup.StudentIds[0]);
        }

        [Fact]
        public void Journal_GetByStudent_ReturnsLessonsWithSubjectAndGrade()
        {
            var setup = NewJournalSetup();
            int lessonId = NewLesson(setup.AssignmentId);
            var entry = _journal.GetByLesson(lessonId).Single(j => j.StudentId == setup.StudentIds[0]);
            _journal.Update(entry.Id, true, 88, null);

            var record = _journal.GetByStudent(setup.StudentIds[0]).Single();

            Assert.Equal(88, record.GradeValue);
            Assert.True(record.IsPresent);
            Assert.Equal(_assignments.GetAll().Single(a => a.Id == setup.AssignmentId).SubjectName, record.SubjectName);
        }
    }
}