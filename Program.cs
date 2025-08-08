using System;
using System.Collections.Generic;
using task1_ack_end;

namespace task1_ack_end
{
    public enum Position
    {
        Employee,
        Manager,
        HR
    }
    public class employee
    {
        public string firstName { get; set; }
        public string lastName { get; set; }
        public Address Address { get; set; } = new Address();


        public string ID { get; set; }
        public double AGE { get; set; }
        public double salary { get; set; }
        public string department { set; get; }
        public Position position { get; set; }

        public employee(string firstName, string lastName, string iD, double aGE, string department, Position pOSITION)
        {
            this.firstName = firstName;
            this.lastName = lastName;
            ID = iD;
            AGE = aGE;
            this.department = department;
            position = pOSITION;
        }

        public virtual double calculateSalary()
        {
            return salary;
        }
    }



    public class parttime : employee
    {
        public double salaryForHour;
        public double hoursWorked;

        public parttime(string firstName, string lastName, string ID, double AGE, string department, Position POSITION, double salaryForHour, double hoursWorked)
            : base(firstName, lastName, ID, AGE, department, POSITION)
        {
            this.salaryForHour = salaryForHour;
            this.hoursWorked = hoursWorked;
        }
        public override double calculateSalary()
        {
            return salaryForHour * hoursWorked;
        }

    }
    public class fulltime : employee
    {
        public double fixedSalary;

        public fulltime(string firstName, string lastName, string ID, double AGE, string department, Position POSITION, double fixedSalary)
            : base(firstName, lastName, ID, AGE, department, POSITION)
        {
            this.fixedSalary = fixedSalary;
        }

        public override double calculateSalary()
        {
            return fixedSalary;
        }
    }




    public class Address
    {
        public string city { get; set; }
        public string street { get; set; }
        public string buildingNumber { get; set; }


    }
    class mangement
    {
        List<employee> employees = new List<employee>();
        public void addEmployee(employee emp)
        { employees.Add(emp); }
        public void delete(employee emp)
        { employees.Remove(emp); }
        public void update(employee emp, string firstName, string lastName, string ID, double AGE, string department, Address adress, Position POSITION)
        {
            emp.firstName = firstName;
            emp.lastName = lastName;
            emp.ID = ID;
            emp.AGE = AGE;

            emp.department = department;
            emp.Address = adress;
            emp.position = POSITION;

        }

        public void displayEmployees()
        {
            foreach (employee emp in employees)
            {
                System.Console.WriteLine($"Name: {emp.firstName} {emp.lastName}, ID: {emp.ID}, Age: {emp.AGE}, Salary: {emp.calculateSalary()}, Position: {emp.position}  ");
            }
        }
        public void FilterByDepartment(string dept)
        {
            foreach (employee emp in employees)
            {
                if (emp.department == dept)
                {
                    Console.WriteLine($"{emp.firstName} {emp.lastName} - {emp.department}");
                }
            }
        }
        public double GetTotalSalaries()
        {
            double total = 0;
            foreach (employee emp in employees)
            {
                total += emp.calculateSalary();
            }
            return total;
        }



    }
}




internal class Program
{
    static void Main(string[] args)

    {
        mangement manager = new mangement();
        fulltime emp1 = new fulltime("sama", "yaseen", "E001", 21, "IT", Position.Manager, 10000);
        var emp2 = new parttime("nada", "yaseen", "E002", 22, "HR", Position.Employee, 50, 120);
        manager.addEmployee(emp1);
        manager.addEmployee(emp2);
        manager.displayEmployees();
        Console.WriteLine($"Total Salaries: {manager.GetTotalSalaries()}");
        manager.FilterByDepartment("HR");

    }
}




