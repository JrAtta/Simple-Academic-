using simple_academic;
using System;
using System.Collections.Generic;
using System.Text;

namespace simple_academic
{
    internal class ProjectTeam
    {
        public string TeamName { get; set; }
        public List<Teacher> Teachers { get; private set; }
        public List<Student> Students { get; private set; }

        public ProjectTeam(string teamName)
        {
            TeamName = teamName;
            Teachers = new List<Teacher>();
            Students = new List<Student>();
        }

        public void AddTeacher(Teacher teacher)
        {
            Teachers.Add(teacher);
        }

        public void AddStudent(Student student)
        {
            Students.Add(student);
        }

        public void DisplayTeamDetails()
        {
            Console.WriteLine($"Project Team: {TeamName}");
            Console.WriteLine("Teachers:");
            foreach (var teacher in Teachers)
            {
                teacher.GetDetails();
            }
            Console.WriteLine("Students:");
            foreach (var student in Students)
            {
                student.GetDetails();
            }
        }
    }
}
