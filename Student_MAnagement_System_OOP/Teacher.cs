using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Student_MAnagement_System_OOP
{
    public class Teacher : Person
    {
        private string Department;
        private double salary;
        private DateTime HireDate;
        List<Course> CoursesTaught;

        public Teacher()
        {
            CoursesTaught = new List<Course>();

        }
        public Teacher( string tname , string tID , int tAge , string temail , string tPhone,string Dept , double sal , DateTime hiredate ) : base(tname, tID, temail, tPhone, tAge)
        {
            CoursesTaught = new List<Course>();
           
            Department = Dept;
            salary = sal;
            HireDate = hiredate;

        }
        public string GetTeacherName()
        {
            return Name;
        }
        public string GetTeacherId()
        {
            return ID;
        }
        public int GetTeacherAge()
        {
            return Age;
        }
        public string GetTeacherEmail()
        {
            return Email;
        }
        public string GetTeacherPhone()
        {
            return Phone;
        }

        public string GetTeacherDepartment()
        {
            return Department;
        }
        public double GetTeachersalary()
        {
            return salary;
        }
        public DateTime GetHireDate()
        {
            return HireDate;
        }

        public void AssignNewCourse (Course course)
        {
            if (!CoursesTaught.Contains(course))
            {
                CoursesTaught.Add(course);
                course.setCourseTeacher(this);
                Console.WriteLine("Course Assigned Successfully (:");
            }
            else
            {
                Console.WriteLine("This Course is Already Assigned to This Teacher ):");
            }
        }

        public void ShowAllCourses()
        {
            if (CoursesTaught.Count > 0)
            {
                int c = 0;
                foreach (Course course in CoursesTaught)
                {
                    c++;
                    Console.WriteLine($"{c} - {course.GetCourseCode()} , {course.GetCourseName()} ");
                }
            }
            else
            {
                Console.WriteLine("There is No Courses Yet ):");
            }
        }

        public override string ToString()
        {
            return $"Teacher's Name : {Name} , Teacher's ID : {ID} ,Teacher's Age : {Age} , Teacher's Salary : {salary} , Teacher's HiringDate : {HireDate} , Teacher's Department  : {Department} , Teacher's Email : {Email} , Teacher's Phone Number : {Phone} " ;
        }
    }
}
