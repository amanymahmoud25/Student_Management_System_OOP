using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_MAnagement_System_OOP
{
    internal class Program
    {
          static  List<Student> students = new List<Student>();
          static List<Course> courses = new List<Course>();
          static List<Teacher> teachers = new List<Teacher>();
        public static void Welcome()
        {
            Console.WriteLine("####################################################");
            Console.WriteLine();
            Console.WriteLine("#   Welcome To My Student Management System ((:    #");
            Console.WriteLine();
            Console.WriteLine("####################################################");

        }

        public  static void Choice()
        {
           
            Console.WriteLine("Choice What Do You Want To Do (: ");
           
            Console.WriteLine("0 - TO Exit. "); // Done
            Console.WriteLine("1 - ADD a new Student. "); // Done
            Console.WriteLine("2 - ADD a new Teacher. ");// Done
            Console.WriteLine("3 - ADD a new Course. "); // Done
            Console.WriteLine("4 - Enroll Student in course. "); // Done
            Console.WriteLine("5 - Remove A student from a  Course. "); // Done
            Console.WriteLine("6 - Assign Course To Teacher. "); // Done
            Console.WriteLine("7 - Show All Students. ");// Done
            Console.WriteLine("8 - Show All Teachers. ");// Done
            Console.WriteLine("9 - Show All Courses. ");// Done
         
            Console.WriteLine("10 - Show Available Seats in a Course. ");// Done
            Console.WriteLine("11 - Show Student's GPA. ");// Done
            Console.WriteLine("12 - Show Student's all Enrolled Courses. "); // Done
            Console.WriteLine("13 - Show Student's all Enrolled Courses Grades. ");// Done
            Console.WriteLine("14 - Show Teacher's all Taught Courses. ");// Done


            Console.WriteLine();
            Console.WriteLine("-----------------------------------------------------------------------------");
            Console.WriteLine();

        }
        static void Main(string[] args)
        {


            Welcome();

            bool Contin = true;

            while (Contin)
            {
                Choice();
                Console.WriteLine("Enter your choice :  ");
                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        AddStudent();
                        break;
                    case 2:
                        AddTeacher();
                        break;
                    case 3:
                        AddCourse();
                        break;
                    case 4:
                        EnrollStudentToCourse();
                        break;
                    case 5:
                        RemoveStudentFromCourse();
                        break;
                    case 6:
                        AssignCourseToTeacher();
                        break;
                    case 7:
                        ShowAllStudents();
                        break;
                    case 8:
                        ShowAllTeachers();
                        break;
                    case 9:
                        ShowAllCourses();
                        break;
                 
                    case 10:
                        ShowAllAvailableSeatsInCourse();
                        break;
                    case 11:
                        ShowStudentGPA();
                        break;
                    case 12:
                        ShowStudentAllEnrolledCourses();
                        break;
                    case 13:
                        ShowStudentAllEnrolledCoursesGrades();
                        break;

                    case 14:
                        ShowTeacherAllTaughtCourses();
                        break;
                    case 0:
                        Console.WriteLine( "Exiting Program ....");
                        Contin = false;
                        break;

                    default:
                        Console.WriteLine("Invalid Choice ): ");
                        Console.WriteLine("Try Again.");
                        break;

                }
                Console.WriteLine("Press Any Key To Continue  ");
                Console.ReadKey();
                Console.Clear();
            }
        }
        public static void AddStudent()
        {
            Console.WriteLine("Enter Student Name  ");
            string name = Console.ReadLine();
            Console.WriteLine("Enter Student ID  ");
            string Id = Console.ReadLine();
            Console.WriteLine("Enter Student Age  ");
            int age =int.Parse( Console.ReadLine());
            Console.WriteLine("Enter Student Email  ");
            string email = Console.ReadLine();
            Console.WriteLine("Enter Student Year  ");
            string year = Console.ReadLine();
            Console.WriteLine("Enter Student Phone Number  ");
            string phone = Console.ReadLine();
            Console.WriteLine("Enter Student Major  ");
            string maj = Console.ReadLine();


            Student stu = new Student (name , Id  , email ,phone , age ,year , maj );

            students.Add( stu );
            Console.WriteLine("Student Added Successfully (:");


        }
        public static void AddTeacher()
        {
            Console.WriteLine("Enter Teacher Name  ");
            string name = Console.ReadLine();
            Console.WriteLine("Enter Teacher ID  ");
            string Id = Console.ReadLine();
            Console.WriteLine("Enter Teacher Age  ");
            int age = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Teacher Email  ");
            string email = Console.ReadLine();
            Console.WriteLine("Enter Teacher Phone Number  ");
            string phone = Console.ReadLine();
            Console.WriteLine("Enter Teacher Department  ");
            string dept = Console.ReadLine();
            Console.WriteLine("Enter Teacher Salary  ");
            double sal = double.Parse(Console.ReadLine());
            Console.WriteLine("Enter Teacher Hire Date  (e.g. 2025-10-01):  ");
            DateTime hd = DateTime.Parse( Console.ReadLine());


            Teacher teacher = new Teacher(name, Id, age, email, phone,dept , sal , hd);

            teachers.Add(teacher);

            Console.WriteLine("Teacher Added Successfully (:");

        }

        public static void AddCourse()
        {

            Console.WriteLine("Enter Course Name  ");
            string name = Console.ReadLine();
            Console.WriteLine("Enter Course Code  ");
            string code = Console.ReadLine();
            Console.WriteLine("Enter Course Hours  ");
            int hours = int.Parse(Console.ReadLine());

            Console.WriteLine("Available Teachers:  ");
            int c = 0;
            foreach (Teacher teacher in teachers)
            {
                c++;
                Console.WriteLine( $"{c} - {teacher.GetTeacherName()} , ID : {teacher.GetTeacherId()} ");
            }
            Teacher CTeacher = new Teacher();
            Console.WriteLine("Enter Course Teacher ID ");
            string teacherID = null;
            string id = Console.ReadLine();
            foreach (Teacher teacher in teachers)
            {
                if (teacher.GetTeacherId() == id)
                {
                    CTeacher = teacher;
                    teacherID = id; 
                    break;
                }

            }
            if (teacherID == null)
            {
                Console.WriteLine("This Teacher Isn't Exists , Add him And Try Again ): ");
                return;
            }
            else
            {
                Console.WriteLine("Enter Course Capacity  ");
                int cap = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter Course Description  ");
                string desc = Console.ReadLine();
                Console.WriteLine("Enter Course Schedule  ");
                string sch = Console.ReadLine();


                Course cr = new Course(name, code, hours, CTeacher, cap, desc, sch);

                courses.Add(cr);
                Console.WriteLine("Course Added Successfully (:");

            }
        }

        public static void EnrollStudentToCourse()
        {
            int c = 0;
            Console.WriteLine("Available Students :");
            foreach (Student stu in students)
            {
                c++;
                Console.WriteLine($"{c} - {stu.GetStudentName()} , ID : {stu.GetStudentID()}");
            }
            Console.WriteLine("Enter Student ID ");
            string sid = Console.ReadLine();
           Student student = null;
            c = 0;
            Console.WriteLine("Available Courses :");
            foreach (Course crs in courses)
            {
                c++;
                Console.WriteLine($"{c} - {crs.GetCourseName()} , Code : {crs.GetCourseCode()}");
            }
            Console.WriteLine("Enter Course Code ");
            string ccode = Console.ReadLine();
            Course course = null;
            foreach (Student stu in students)
            {
                if (sid == stu.GetStudentID())
                {
                    student=stu;
                    break;
                }
            }
            foreach (Course crs in courses)
            {
                if (ccode == crs.GetCourseCode())
                {
                    course = crs;
                    break;
                }
            }
            if (course != null && student != null)
            {
               course.EnrollStudent(student);
                student.AddCourse(course);

            }
            Console.WriteLine("Student Enrolled Successfully (:");

        }

        public static void RemoveStudentFromCourse()
        {
            int c = 0;
            Console.WriteLine("Available Students :");
            foreach (Student stu in students)
            {
                c++;
                Console.WriteLine($"{c} - {stu.GetStudentName()} , ID : {stu.GetStudentID()}");
            }
            Console.WriteLine("Enter Student ID ");
            string sid = Console.ReadLine();
            Student student = null;
            c = 0;
            Console.WriteLine("Available Courses :");
            foreach (Course crs in courses)
            {
                c++;
                Console.WriteLine($"{c} - {crs.GetCourseName()} , Code : {crs.GetCourseCode()}");
            }
            Console.WriteLine("Enter Course Code ");
            string ccode = Console.ReadLine();
            Course course = null;
            foreach (Student stu in students)
            {
                if (sid == stu.GetStudentID())
                {
                    student = stu;
                    break;
                }
            }
            foreach (Course crs in courses)
            {
                if (ccode == crs.GetCourseCode())
                {
                    course = crs;
                    break;
                }
            }
            if (course != null && student != null)
            {
                course.RemoveStudent(student);
                student.RemoveCourse(course);

            }
            Console.WriteLine("Student Removed Successfully (:");

        }
        public static void AssignCourseToTeacher()
        {
            int c = 0;
            Console.WriteLine("Available Teachers :");
            foreach (Teacher teacher in teachers)
            {
                c++;
                Console.WriteLine($"{c} - {teacher.GetTeacherName()} , ID : {teacher.GetTeacherId()}");
            }
            Console.WriteLine("Enter Teacher ID ");
            string Tid = Console.ReadLine();
            Teacher _teacher = null;
            c = 0;
            Console.WriteLine("Available Courses :");
            foreach (Course crs in courses)
            {
                c++;
                Console.WriteLine($"{c} - {crs.GetCourseName()} , Code : {crs.GetCourseCode()}");
            }
            Console.WriteLine("Enter Course Code ");
            string ccode = Console.ReadLine();
            Course course = null;
            foreach (Teacher teacher in teachers)
            {
                if (Tid == teacher.GetTeacherId())
                {
                    _teacher = teacher;
                    break;
                }
            }
            foreach (Course crs in courses)
            {
                if (ccode == crs.GetCourseCode())
                {
                    course = crs;
                    break;
                }
            }
            if (course != null && _teacher != null)
            {
                course.setCourseTeacher(_teacher);
                _teacher.AssignNewCourse(course);

            }
            Console.WriteLine("Course Assigned Successfully (:");

        }
        public static void ShowAllStudents()
        {
            int c = 0;
            foreach (Student student in students)
            {
                Console.WriteLine($"{c} - {student.GetStudentName()} , ID : {student.GetStudentID()}");
            }
        }
        public static void ShowAllTeachers()
        {
            int c = 0;
            foreach (Teacher teacher in teachers)
            {
                Console.WriteLine($"{c} - {teacher.GetTeacherName()} , ID : {teacher.GetTeacherId()}");
            }
        }
        public static void ShowAllCourses()
        {
            int c = 0;
            foreach (Course crs in courses)
            {
                Console.WriteLine($"{c} - {crs.GetCourseName()} , Code : {crs.GetCourseCode()}");
            }
        }
        public static void ShowAllAvailableSeatsInCourse()
        {
            int c = 0;
            Console.WriteLine("Available Courses :");
            foreach (Course crs in courses)
            {
                c++;
                Console.WriteLine($"{c} - {crs.GetCourseName()} , Code : {crs.GetCourseCode()}");
            }
            Console.WriteLine("Enter Course Code ");
            string ccode = Console.ReadLine();
            Course course = null;

            foreach (Course crs in courses)
            {
                if (ccode == crs.GetCourseCode())
                {
                    course = crs;
                    break;
                }
            }
            if (course != null)
            {
                Console.WriteLine($"Avaialble Seats in {course.GetCourseName()} = {course.GetAvailableSeats()}");
            }
            else
            {
                Console.WriteLine("This Course isn't Exists ):");
            }
        }

        public static void ShowStudentGPA()
        {
            int c = 0;
            Console.WriteLine("Available Students :");
            foreach (Student stu in students)
            {
                c++;
                Console.WriteLine($"{c} - {stu.GetStudentName()} , ID : {stu.GetStudentID()}");
            }
            Console.WriteLine("Enter Student ID ");
            string sid = Console.ReadLine();
            Student student = null;

            foreach (Student stu in students)
            {
                if (sid == stu.GetStudentID())
                {
                    student = stu;
                    break;
                }
            }

            if (student  != null)
            {
                Console.WriteLine($"{student.GetStudentName()} GPA = {student.GetStudentGPA()}");
            }
            else
            {
                Console.WriteLine("This Student isn't Exists ):");

            }
        }
        public static void ShowStudentAllEnrolledCourses()
        {
            int c = 0;
            Console.WriteLine("Available Students :");
            foreach (Student stu in students)
            {
                c++;
                Console.WriteLine($"{c} - {stu.GetStudentName()} , ID : {stu.GetStudentID()}");
            }
            Console.WriteLine("Enter Student ID ");
            string sid = Console.ReadLine();
            Student student = null;

            foreach (Student stu in students)
            {
                if (sid == stu.GetStudentID())
                {
                    student = stu;
                    break;
                }
            }

            if (student != null)
            {
                student.ShowAllCoursesEnrolled();
            }

            else
            {
                Console.WriteLine("This Student isn't Exists ):");

            }
        }
        public static void ShowStudentAllEnrolledCoursesGrades()
        {
            int c = 0;
            Console.WriteLine("Available Students :");
            foreach (Student stu in students)
            {
                c++;
                Console.WriteLine($"{c} - {stu.GetStudentName()} , ID : {stu.GetStudentID()}");
            }
            Console.WriteLine("Enter Student ID ");
            string sid = Console.ReadLine();
            Student student = null;

            foreach (Student stu in students)
            {
                if (sid == stu.GetStudentID())
                {
                    student = stu;
                    break;
                }
            }

            if (student != null)
            {
                student.ShowAllStudentGrades();
            }

            else
            {
                Console.WriteLine("This Student isn't Exists ):");

            }
        }
        public static void ShowTeacherAllTaughtCourses()
        {
            int c = 0;
            Console.WriteLine("Available Teachers :");
            foreach (Teacher teacher in teachers)
            {
                c++;
                Console.WriteLine($"{c} - {teacher.GetTeacherName()} , ID : {teacher.GetTeacherId()}");
            }
            Console.WriteLine("Enter Teacher ID ");
            string Tid = Console.ReadLine();
            Teacher _teacher = null;

            foreach (Teacher teacher in teachers)
            {
                if (Tid == teacher.GetTeacherId())
                {
                    _teacher = teacher;
                    break;
                }
            }

            if (_teacher != null)
            {
                _teacher.ShowAllCourses();
            }

            else
            {
                Console.WriteLine("This Teacher isn't Exists ):");

            }
        }
    }
}
