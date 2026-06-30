using System;
using System.Collections.Generic;
using System.Text;

namespace Factory
{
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
    //functie administrativă și de supervizare, neavând dreptul să opereze mașinile din fabrică.  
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
    //poate rula validări de prețuri pentru a se asigura că produsele nu au costuri de producție sau prețuri de vânzare negative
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
    //are responsabilitatea exclusivă de a lansa comenzi de producție
    //decide ce articole textile (cămăși, pantaloni, jachete) au prioritate
    public class ProductionManager:Employee
    {
        public ProductionManager(string lastName, string firstName):base(lastName, firstName)
        {
            Title = "Production Manager";
            Department = Department.Production;
        }
        public override void Work()
        {
            Console.WriteLine($"The {Title} is working.");
        }
    }
    //Monitorizează buna funcționare a sistemelor tehnologice și rulează programe de diagnosticare
    //un inginer trebuie să inspecteze obligatoriu o mașină înainte ca starea de mentenanță
    //a acesteia să poată fi finalizată de către tehnician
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
    //Este singurul angajat autorizat să pornească utilajele tehnologice
    //(cum ar fi mașina de cusut sau mașina de croit) pentru a începe execuția unei comenzi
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
    //Execută lucrările de reparație și întreținere programată pentru utilaje și înlocuiește componentele uzate (Machine Parts)
    //tehnicianul nu poate efectua reparații asupra unei mașini în timp ce aceasta este în stare de funcționare (Running)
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
    //După ce o mașină finalizează execuția unor articole vestimentare, operatorul de depozit
    //preia produsele și le transferă fizic și digital în stocul fabricii.
    public class WarehouseOperator: Employee
    {
        public WarehouseOperator(string lastName, string firstName): base(lastName, firstName)
        {
            Title = "Warehouse Operator";
            Department = Department.Warehouse;
        }
        public override void Work()
        {
            Console.WriteLine($"The {Title} is working.");
        }
    }
    //Gestionează relația cu clienții și procesează comenzile de livrare a hainelor către cumpărători.
    //Logica sa de business nu îi permite să vândă produse care nu figurează ca fiind disponibile în inventar ,
    //iar finalizarea cu succes a unei tranzacții scade automat cantitatea din stocul fabricii.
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
}

