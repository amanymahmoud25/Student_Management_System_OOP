using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_MAnagement_System_OOP
{
    public class Course
    {
        private string CourseName;
        private string CourseCode;
        private int CreditHourse;
        private Teacher CourseTeacher;
        private int MaxCapacity;
        private string CourseDesciption;
        private string CourseSchedule;

        List<Student> Enrolledstudents;
        public Course() // default ctor
        {
            Enrolledstudents = new List<Student>();

        }
        public Course(string _cname , string ccode , int chours , Teacher cteacher , int ccapacity ,string Desc , string sched)  // Parameterized ctor
        {
            Enrolledstudents = new List<Student>();
                CourseName = _cname;
                CourseCode = ccode;
                CreditHourse = chours;
                CourseTeacher = cteacher;
                MaxCapacity = ccapacity;
                CourseDesciption= Desc;
                CourseSchedule = sched;
        }
        public void setCourseTeacher(Teacher teacher)
        {
            CourseTeacher= teacher;
        }
        public string GetCourseName ()
        {
            return CourseName;
        }
        public string GetCourseCode()
        {
            return CourseCode;
        }
        public int GetCourseHourse()
        {
            return CreditHourse;
        }
        public Teacher GetCourseTeacher()
        {
            return CourseTeacher;
        }
        public int GetCourseCapacity()
        {
            return MaxCapacity;
        }
        public string GetCourseDesciption()
        {
            return CourseDesciption;
        }

        public string GetCourseSchedule()
        {
            return CourseSchedule;
        }

        public void EnrollStudent (Student student)
        {
            if (Enrolledstudents.Count < MaxCapacity)
            {
                if (!Enrolledstudents.Contains(student))
                {
                    Enrolledstudents.Add(student);
                    Console.WriteLine("Student Added Successfully (:");
                }
                else
                {
                    Console.WriteLine("This Student is Already Exists ): ");
                }
            }
            else
            {
                Console.WriteLine("The Course id Full , So You Can't Add new Students ): ");
            }
        }
        public void RemoveStudent(Student student)
        {
            if (Enrolledstudents.Contains(student))
            {
                Enrolledstudents.Remove(student);
                Console.WriteLine("Student Removeded Successfully (:");
            }
            else
            {
                Console.WriteLine("This Student isn't Exists ): ");
            }
        }

        public void ShowAllStudents ()
        {
            if (Enrolledstudents.Count() > 0)
            {
                int c = 0;
                foreach (Student student in Enrolledstudents)
                {
                    c++;
                    Console.WriteLine($"{c} - {student.GetStudentName()}    {student.GetStudentID()} ");
                }
            }
            else
            {
                Console.WriteLine("There is No Students in this Coourse ): ");
            }
        }

        public int GetAvailableSeats()
        {
            return MaxCapacity - Enrolledstudents.Count(); 
        }
        public  override string ToString ()
        {
            return $"Course Name : {CourseName} , Course Code : {CourseCode} , Course Description : {CourseDesciption} , Course Hourse : {CreditHourse} , Course Teacher : {CourseTeacher.GetTeacherName()} ";
        }
    }
}
