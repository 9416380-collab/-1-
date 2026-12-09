using System;
using System.Collections.Generic;
using System.Text;

namespace Lab3_1.Domain
{
    public abstract class Person : IStudyable
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Passport { get; set; }

        protected Person(string firstName, string lastName, string passport)
        {
            FirstName = firstName;
            LastName = lastName;
            Passport = passport;
        }

        public abstract string GetUniqueId();
        public abstract string Study();
    }

    public class Student : Person, IBicycleRider
    {
        public string StudentId { get; set; }
        public double Height { get; set; }
        public double Weight { get; set; }
        public int Course { get; set; }

        public Student(string firstName, string lastName, string passport,
                       string studentId, double height, double weight, int course = 1)
            : base(firstName, lastName, passport)
        {
            StudentId = studentId;
            Height = height;
            Weight = weight;
            Course = course;
        }

        public override string GetUniqueId() => StudentId;

        
        public bool HasIdealWeight() => Math.Abs((Height - 110.0) - Weight) < 0.001;

        public void PromoteToNextCourse()
        {
            if (Course < 6) Course++;
        }

        public override string Study() => $"{FirstName} {LastName} навчається в університеті на {Course} курсі.";

        public string RideBicycle() => $"{FirstName} {LastName} (студент) катається на велосипеді після пар.";
    }

    public class Librarian : Person, IWorkable
    {
        public string LibraryId { get; set; }

        public Librarian(string firstName, string lastName, string passport, string libraryId)
            : base(firstName, lastName, passport)
        {
            LibraryId = libraryId;
        }

        public override string GetUniqueId() => LibraryId;

        public override string Study() => $"{FirstName} {LastName} вивчає нові каталоги літератури (самонавчання).";

        public string Work() => $"{FirstName} {LastName} видає книги у бібліотеці.";
    }

    public class SoftwareDeveloper : Person, IWorkable, IBicycleRider
    {
        public string EmployeeId { get; set; }
        public string ProgrammingLanguage { get; set; }

        public SoftwareDeveloper(string firstName, string lastName, string passport,
                                 string employeeId, string programmingLanguage = "C#")
            : base(firstName, lastName, passport)
        {
            EmployeeId = employeeId;
            ProgrammingLanguage = programmingLanguage;
        }

        public override string GetUniqueId() => EmployeeId;

        public override string Study() => $"{FirstName} {LastName} вивчає нові фреймворки {ProgrammingLanguage}.";

        public string Work() => $"{FirstName} {LastName} пише код на {ProgrammingLanguage}.";

        public string RideBicycle() => $"{FirstName} {LastName} (розробник) їде на велосипеді в офіс.";
    }
}