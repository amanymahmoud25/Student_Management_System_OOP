using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Student_MAnagement_System_OOP
{
    public class Student : Person
    {
       private string Year;
       private string major;
       private List<Course> Courses ;
       private Dictionary<string, Double> CoursesGrades ;


        public Student()
        {
            Courses = new List<Course>();
            CoursesGrades= new Dictionary<string, Double>();
        }
        public Student(string sname, string sid , string semail , string sphone , int age , string year , string smajor ) : base(sname, sid, semail, sphone, age)
        {
            
            Year = year;
            major= smajor;
            Courses = new List<Course>();
            CoursesGrades = new Dictionary<string, Double>();

        }
        public void setStudentName(string studentName)
        {
            this.Name = studentName;
        }
        public string GetStudentName()
        {
            return this.Name ;
        }
        public void setStudentId(string studentId)
        {
            this.ID = studentId;
        }
        public string GetStudentID()
        {
            return this.ID;
        }
        public void setStudentAge(int studentAge)
        {
            this.Age = studentAge;
        }
        public int GetStudentAge()
        {
            return this.Age;
        }
        public void setStudentEmail(string studentEmail)
        {
            this.Email = studentEmail;
        }
        public string GetStudentEmail()
        {
            return this.Email;
        }
        public void setStudentPhone(string studentPhone)
        {
            this.Phone = studentPhone;
        }
        public string GetStudentPhone()
        {
            return this.Phone;
        }
        public void setStudentYear(string StudentYear)
        {
            this.Year = StudentYear;
        }
        public string GetStudentYear()
        {
            return this.Year;
        }
        public void setStudentMajor(string studentMajor)
        {
            this.major = studentMajor;
        }

        public string GetStudentMajor()
        {
            return this.major;
        }
        public void AddCourse (Course course)
        {
            if (!Courses.Contains(course))
            {
                Courses.Add(course);
                CoursesGrades[course.GetCourseCode()]=0;
                Console.WriteLine($"The Course : {course.GetCourseName()} is Added Successfully (: ");

            }
            else
            {
                Console.WriteLine($"The Course : {course.GetCourseName()} is Already Exists ): ");

            }

        }

        public void RemoveCourse (Course course)
        {
            if (Courses.Contains(course))
            {
                Courses.Remove(course);
                CoursesGrades.Remove(course.GetCourseCode());
                Console.WriteLine($"The Course : {course.GetCourseName()} is Removed Successfully (: ");
            }
            else
            {
                Console.WriteLine($"The Course : {course.GetCourseName()} isn't Exists ): ");
      
            }
        }

        public void SetCourseGrade(Course course, double cGrade)
        {
            if (Courses.Contains(course))
            {
                if (cGrade >= 0 && cGrade <= 100)
                {
                    CoursesGrades[course.GetCourseCode()] = cGrade;
                    Console.WriteLine($"Student Grade Added Successfully (: ");
                }
                else
                {
                    Console.WriteLine("Invalid Grade ): ");
                }
            }
            else
            {
                Console.WriteLine($"Student isn't Enrolled in this Course , So You Can't Set The Grade ): ");
            }
        }
        public  double GetStudentGPA()
        {
            int counter = 0;
            double totalGrades = 0;
            foreach (var Key in CoursesGrades  )
            {
                counter++;
                totalGrades += Key.Value;
            }
            if (counter > 0 )
                 return (totalGrades /counter);
            
            else
                return 0;
        }

        public void ShowAllCoursesEnrolled()
        {
            if (Courses.Count > 0)
            {
                foreach (Course course in Courses)
                {
                    Console.WriteLine($"Course Name : {course.GetCourseName()} , Course Code : {course.GetCourseCode()} , Grade : {CoursesGrades[course.GetCourseCode()]} ");
                }
            }
            else
            {
                Console.WriteLine("There is No Courses Enrolled ):");
            }
        }
        public void ShowAllStudentGrades()
        {
            if (CoursesGrades.Count > 0)
            {
                foreach (var ke in CoursesGrades)
                {
                    Console.WriteLine($"Course Code : {ke.Key} , Grade : {ke.Value} ");
                }
            }
            else
            {
                Console.WriteLine("There is No Grades Yet ): ");
            }
        }

        public override string ToString ()
        {
            return $"Name : {Name} , ID : {ID} , Age : {Age} , Email : {Email} , Phone number : {Phone} , Acadimic Year : {Year} , Major : {major} , GPA : {GetStudentGPA()} ";
        }
    }
}
