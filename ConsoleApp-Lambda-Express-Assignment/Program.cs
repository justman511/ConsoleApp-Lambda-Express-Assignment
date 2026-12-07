using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_Lambda_Express_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Create a list of 10 employees with Id, FirstName, LastName
            List<Employee> employees = new List<Employee>()
            {
                new Employee() { Id = 1, FirstName = "John", LastName = "Doe" },
                new Employee() { Id = 2, FirstName = "Jane", LastName = "Smith" },
                new Employee() { Id = 3, FirstName = "Michael", LastName = "Johnson" },
                new Employee() { Id = 4, FirstName = "Emily", LastName = "Walker" },
                new Employee() { Id = 5, FirstName = "David", LastName = "Wilson" },
                new Employee() { Id = 6, FirstName = "Sarah", LastName = "Brown" },
                new Employee() { Id = 7, FirstName = "Joe", LastName = "Taylor" },
                new Employee() { Id = 8, FirstName = "Olivia", LastName = "Anderson" },
                new Employee() { Id = 9, FirstName = "Joe", LastName = "Smith" },
                new Employee() { Id = 10, FirstName = "Sophia", LastName = "Jackson" }
            };

            //Using a foreach loop, create a new list of employees with the first name "Joe" and display their full names on the console.
            List<Employee> joeEmployees = new List<Employee>();
            foreach (Employee employee in employees)
            {
                if(employee.FirstName == "Joe")
                {
                    joeEmployees.Add(employee);
                    Console.WriteLine(employee.FirstName + " " + employee.LastName);
                }

            }


            //Using a lambda expression, create a new list of employees with the first name "Joe" and display their full names on the console.
            List<Employee> joeEmployees_1 = employees.Where(e => e.FirstName == "Joe").ToList();
            joeEmployees_1.ForEach(e => Console.WriteLine($"Id: {e.Id}, FirstName: {e.FirstName}, LastName: {e.LastName}"));

            //Using a lambda expression, create a new list of employees with an Id greater than 5 and display their full names on the console.
            employees.Where(e => e.Id > 5).ToList().ForEach(e => Console.WriteLine($"Id: {e.Id}, FirstName: {e.FirstName}, LastName: {e.LastName}"));
        }
    }
}
