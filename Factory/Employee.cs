using System;
using System.Collections.Generic;
using System.Text;

namespace Factory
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
    public class ProductionManager:Employee
    {
        public ProductionManager(string lastName, string firstName):base(lastName, firstName)
        {
            Title = "Project Manager";
            Department = Department.Administration;
        }
        public override void Work()
        {
            Console.WriteLine($"The {Title} is working.");
        }
    }
    public class Engineer : Employee
    {
        public Engineer(string lastName, string firstName) : base(lastName, firstName)
        {
            Title = "Engineer";
            Department = Department.Production;
        }
        public override void Work()
        {
            Console.WriteLine($"The {Title} is working.");
        }
    }
    public class Technician : Employee
    {
        public Technician(string lastName, string firstName) : base(lastName, firstName)
        {
            Title = "Technician";
            Department = Department.Maintenance;
        }
        public override void Work()
        {
            Console.WriteLine($"The {Title} is working.");
        }
    }
    public class SalesAgent : Employee
    {
        public SalesAgent(string lastName, string firstName) : base(lastName, firstName)
        {
            Title = "Salesperson";
            Department = Department.Sales;
        }
        public override void Work()
        {
            Console.WriteLine($"The {Title} is working.");
        }
    }
    public class Accountant : Employee
    {
        public Accountant(string lastName, string firstName) : base(lastName, firstName)
        {
            Title = "Accountant";
            Department = Department.Administration;
        }
        public override void Work()
        {
            Console.WriteLine($"The {Title} is working.");
        }
    }
    public class MachineOperator : Employee
    {
        public MachineOperator(string lastName, string firstName) : base(lastName, firstName)
        {
            Title = "Machine Operator";
            Department = Department.Production;
        }
        public override void Work()
        {
            Console.WriteLine($"The {Title} is working.");
        }
    }
}

