using System;

namespace Course_Management_Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CourseManager course = new CourseManager();
            course.run();
        }
    }
    class CourseCategory
    {
        private string categoryID;
        private string name;
        private string description;

        public CourseCategory(string _categoryID, string _name, string _description)
        {
            categoryID = _categoryID;
            name = _name;
            description = _description;
        }

        public virtual void PrintDetails()
        {
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Description: {description}");
        }

        public string getCategoryID() { return categoryID; }
        public string getName() { return name; }
        public string getDescription() { return description; }
    }

    class ProgrammingCourse : CourseCategory
    {
        private string programmingLanguage;

        public ProgrammingCourse(string _categoryID, string _name, string _description, string _programmingLanguage)
            : base(_categoryID, _name, _description)
        {
            programmingLanguage = _programmingLanguage;
        }
        public string getlanguage() { return programmingLanguage; }


        public void CheckLanguage()
        {
            Console.Write("The Course Covers ");
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"{programmingLanguage} Language");
            Console.ResetColor();
        }

        public override void PrintDetails()
        {
            base.PrintDetails();
            CheckLanguage();
        }
    }
    class BusinessCourse : CourseCategory
    {
        private string managementSkill;

        public BusinessCourse(string _categoryID, string _name, string _description, string _managementSkill)
           : base(_categoryID, _name, _description)
        {
            managementSkill = _managementSkill;
        }
        public string getskill() { return managementSkill; }
        public void CheckManagementSkills()
        {
            Console.Write("The Course Focuses on ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"{managementSkill} Skills");
            Console.ResetColor();
        }

        public override void PrintDetails()
        {
            base.PrintDetails();
            CheckManagementSkills();
        }
    }

    class CourseManager
    {
        private static ProgrammingCourse[] Pcourses = new ProgrammingCourse[100];
        private static BusinessCourse[] Bcourses = new BusinessCourse[100];
        private static int courseCount = 0;
        private static int courseCount1 = 0;

        public string id;
        public string name;
        public string description;
        private void InitializeData()
        {
            Pcourses[courseCount] = new ProgrammingCourse("CS101", "C# Basics", "Introduction to OOP", "C#");
            courseCount++;

            Bcourses[courseCount1] = new BusinessCourse("BUS201", "Digital Marketing", "SEO Strategies", "Marketing");
            courseCount1++;
        }

        public void run()
        {
            InitializeData();

            Console.Write("Welcome to ");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("Course Management System");
            Console.ResetColor();

            Console.WriteLine("\n---------------------------------");
            PrintMenuOption("1", "Offer Course");
            PrintMenuOption("2", "View Course Details");
            PrintMenuOption("3", "Enroll Student");
            PrintMenuOption("4", "Assign Instructor");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write("5.");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Exit");
            Console.ResetColor();

            bool running = true;
            
            while (running)
            {


                Console.Write("\nEnter your choice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        OfferCourse(); break;
                    case "2":
                        ViewCoursesDetails(); break;
                    case "3":
                        EnrollStudent(); break;
                    case "4":
                        AssignInstructor(); break;
                    case "5":
                        running = false;
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        Console.WriteLine("Thank You for using Course Management System");
                        Console.ResetColor(); break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice.");
                        Console.ResetColor();
                        break;
                }
            }
        }
        private void OfferCourse()
        {
            if (courseCount >= Pcourses.Length && courseCount1 >= Bcourses.Length)
            {
                Console.WriteLine("Error: Storage Full!");
                return;
            }

            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("\n--- Offering New Course ---");
            Console.ResetColor();

            Console.Write("Choose Category:\n");
            PrintMenuOption("1", "Programming");
            PrintMenuOption("2", "Business");

            Console.Write("Enter Your choice: ");
            string type = Console.ReadLine();
            Console.WriteLine();

             if (type == "1")
             {
                Console.Write("Enter Course ID: ");
                id = Console.ReadLine();
                Console.Write("Enter Course Name: ");
                name = Console.ReadLine();
                Console.Write("Enter Description: ");
                description = Console.ReadLine();
                Console.Write("Enter Programming Language: ");
                string language = Console.ReadLine();

                Pcourses[courseCount] = new ProgrammingCourse(id, name, description, language);
                courseCount++;

                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                Console.Write($"Programming Course {name} ");
                Console.ResetColor();
                Console.WriteLine($" (ID: {id}) offered successfully!");
             }
            else if (type == "2")
            {
                Console.Write("Enter Course ID: ");
                id = Console.ReadLine();
                Console.Write("Enter Course Name: ");
                name = Console.ReadLine();
                Console.Write("Enter Description: ");
                description = Console.ReadLine();

                Console.Write("Enter Management Skill: ");
                string managementSkill = Console.ReadLine();

                Bcourses[courseCount1] = new BusinessCourse(id, name, description, managementSkill);
                courseCount1++;

                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                Console.Write($"Business Course {name} ");
                Console.ResetColor();
                Console.WriteLine($" (ID: {id}) offered successfully!");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid choice.");
                Console.ResetColor();
            }
        }

        private void ViewCoursesDetails()
        {
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("\n--- Select a Course to View ---");
            Console.ResetColor();



            Console.WriteLine("The Programming Courses:");
            foreach (var course in Pcourses)
            {
                if (course != null)
                {
                    Console.WriteLine($" ID: {course.getCategoryID()} ------ Course Language:{course.getlanguage()} ------  Name: {course.getName()}");
                }
            }

            Console.WriteLine();

            Console.WriteLine("The Business Courses:");
            foreach (var course in Bcourses)
            {
                if (course != null)
                {
                    Console.WriteLine($" ID: {course.getCategoryID()} ------ Course skill:{course.getskill()} ------  Name: {course.getName()}");
                }
            }

            Console.Write("\nEnter Course ID to view full details: ");
            string selectedId = Console.ReadLine();

            CourseCategory selectedCourse = null;

            foreach (var course in Pcourses)
            {

                if (course != null && course.getCategoryID() == selectedId)
                {
                    selectedCourse = course;
                    break;
                }
            }

            foreach (var course in Bcourses)
            {

                if (course != null && course.getCategoryID() == selectedId)
                {
                    selectedCourse = course;
                    break;
                }
            }

            if (selectedCourse != null)
            {
                Console.WriteLine($"Details For {selectedCourse.getName()}");
                Console.WriteLine("=================================");
                selectedCourse.PrintDetails();
                Console.WriteLine("=================================");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                Console.WriteLine("Error: Course ID not found!");
                Console.ResetColor();
            }
        }
        private void EnrollStudent()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n--- Enrolling Student ---");
            Console.ResetColor();

            Console.Write("\nEnter Course ID: ");
            string selectedId = Console.ReadLine();

            bool courseFound = false;

            foreach (var course in Pcourses)
            {
                if (course != null && course.getCategoryID() == selectedId)
                {
                    Console.Write("Enter Student ID: ");
                    string studentId = Console.ReadLine();
                    Console.Write($"Student {studentId} enrolled in Course {selectedId} successfully! \n");
                    courseFound = true;
                    break;
                }
            }
            if (!courseFound)
            {
                foreach (var course in Bcourses)
                {
                    if (course != null && course.getCategoryID() == selectedId)
                    {
                        Console.Write("Enter Student ID: ");
                        string studentId = Console.ReadLine();
                        Console.Write($"Student {studentId} enrolled in Course {selectedId} successfully! \n");
                        courseFound = true;
                        break;
                    }
                }
            }
            if (!courseFound)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error: Course ID not found!");
                Console.ResetColor();
            }
        }
        private void AssignInstructor()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n--- Assigning Instructor ---\n");
            Console.ResetColor();

            Console.Write("Enter Course ID: ");
            string selectedId = Console.ReadLine();

            bool courseFound = false;

            foreach (var course in Pcourses)
            {
                if (course != null && course.getCategoryID() == selectedId)
                {
                    Console.Write("Enter Instructor ID: ");
                    string instructorId = Console.ReadLine();
                    Console.Write($"Student {instructorId} enrolled in Course {selectedId} successfully! \n");
                    courseFound = true;
                    break;
                }
            }
            if (!courseFound)
            {
                foreach (var course in Bcourses)
                {
                    if (course != null && course.getCategoryID() == selectedId)
                    {
                        Console.Write("Enter Instructor ID: ");
                        string instructorId = Console.ReadLine();
                        Console.Write($"Student {instructorId} enrolled in Course {selectedId} successfully! \n");
                        courseFound = true;
                        break;
                    }
                }
            }
            if (!courseFound)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error: Course ID not found!");
                Console.ResetColor();
            }
        }
        private void PrintMenuOption(string number, string text)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write($"{number}. ");
            Console.ResetColor();
            Console.WriteLine(text);
        }
    }
}