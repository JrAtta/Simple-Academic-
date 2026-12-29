using System;
using System.Collections.Generic;
using System.Text;

namespace simple_academic
{
    internal class Student:Person
    {
        public int Grade { get; private set; }
        public Student(string name, int age, int grade) : base(name, age)
        {
            if(grade < 0 || grade > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(Grade), "Grade must be between 0 and 100.");
            }
            Grade = grade;
        }
    
        
        public override void GetDetails()
        {
            base.GetDetails();
            Console.WriteLine($"Grade: {Grade} ");
        }

    
    }


}
