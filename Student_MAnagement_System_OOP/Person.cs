using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_MAnagement_System_OOP
{
    public abstract class Person
    {
        protected string ID;
        protected string Name;
        protected int Age;
        protected string Email;
        protected string Phone;

        public Person()
        {
            
        }
        public Person(string name , string id,string email , string phone , int age )
        {
            Name = name;
            ID = id;
            Email = email;
            Phone = phone;
            Age = age;
        }

    }
}
