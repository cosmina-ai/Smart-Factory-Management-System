using System;
using System.Collections.Generic;
using System.Text;

namespace AutomotiveFactory
{
    public enum Department
    {
        Production,
        Maintenance,
        Sales,
        Administration,
        Warehouse
    }
    public abstract class Employee
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Title { get; set; }
        public Department Department { get; set; }
       
        public Employee(string lastName, string firstName) 
        {
            LastName = lastName;
            FirstName = firstName;
        }
        public abstract void Work();
    }
    public class Director:Employee
    {
        public Director(string lastName, string firstName):base(lastName, firstName)
        {
            Title = "Director";
            Department = Department.Administration;
        }
        public override void Work()
        {
            Console.WriteLine($"The {Title} is working.");
        }
    }
    public class ProjectManager:Employee
    {
        public ProjectManager(string lastName, string firstName):base(lastName, firstName)
        {
            Title = "Project Manager";
            Department = Department.Administration;
        }
        public override void Work()
        {
            Console.WriteLine($"The {Title} is working.");
        }
    }

}

