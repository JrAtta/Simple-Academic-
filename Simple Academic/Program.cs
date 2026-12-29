using simple_academic;

namespace simple_academic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var Person = new Person("ibrahim", 20);
            Person hekaStd = new Student("Heka", 20, 85);
            Person mohamedTeach = new Teacher("mohamed", 35, "Math");

            Person.Name = "Ibrahim Atta";
            //  Person.Age = 25; // compile time error: 'Person.Age' has a private setter
            Person.GetDetails();
            Console.WriteLine("###################");

            hekaStd.Name = "Heka Atta";
            //  hekaStd.Age = 21; // compile time error: 'Person.Age' has a private setter
            // hekaStd.Grade = 88;  // hekaStd is of type Person, which does not have a Grade property
            hekaStd.GetDetails();
            Console.WriteLine("###################");
            mohamedTeach.Name = "mohamed Atta";
            // mohamedTeach.Subject = "Physics"; // same the grade both are of type Person not Teacher
            mohamedTeach.GetDetails();
            Console.WriteLine("###################");

            var projectTeam = new ProjectTeam("Trio_Team");
            var stds = new List<Student>
                 {
                     new Student ("jrAtta", 23, 75) ,  // cant do this { Grade = 95} =>  its private setter
                     new    Student("Oka", 24, 80),
                     new Student("khatab", 24, 85),
                     new Student("Sara", 22, 95),
                 };
            var teaches = new List<Teacher>
                 {
                        new Teacher("Dr. Amr", 46, "Programming"),
                        new Teacher("Dr. Maher", 29, "Math"),
                        new Teacher("Dr. Naser", 54, "Computer Science"),
                 };

            // now will add the whole Member to the project team
                 foreach (var std in stds)
                     {
                         projectTeam.AddStudent(std);
                     }
                 foreach (var teach in teaches)
                    {
                        projectTeam.AddTeacher(teach);
                    }
            projectTeam.DisplayTeamDetails();
        }
    }
}
