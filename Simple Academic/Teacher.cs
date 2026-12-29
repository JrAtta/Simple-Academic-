using simple_academic;
using System;
using System.Collections.Generic;
using System.Text;

namespace simple_academic
{
    internal class Teacher: Person
    {

        public string Subject { get; set; }
        public Teacher(string name, int age, string subject) : base(name, age)
        {
            Subject = subject;
        }


        public override void GetDetails()
        {
            base.GetDetails();
            Console.WriteLine($"Subject: {Subject}");
        }
    }
}
