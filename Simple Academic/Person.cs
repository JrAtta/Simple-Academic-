using System;
using System.Collections.Generic;
using System.Text;

namespace simple_academic
{
    internal class Person
    {
        public string Name { get; set; }
        public int Age { get; private set; }
        
        public Person(string name, int age)
        {
            if(age  <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(Age), "Age must be a positive integer.");
            }

            Name = name;
            Age = age;
        }

        public virtual void GetDetails()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}");
        }
    }
}
