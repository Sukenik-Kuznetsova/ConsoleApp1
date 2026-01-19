using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee emp = new Employee();
            emp.FIO = "Иванов Иван Иванович";
            emp.sal = 63500;
            emp.show();
            double d = emp.annualSalary();
            Console.WriteLine($"годовой размер зарплаты = {d}.");
            Console.ReadKey();
        }
    }
    class Employee
    {
        public string FIO;
        public double sal;
        
        public double SAL
        {
            get
            {
                return sal;
            }
            set
            {
                if (value > 0) sal = value;
            }
        }
        public Employee()
        {
            sal = 0;
        }
        public Employee (string a, double b)
        {
            
            sal = b;
        }
        public double annualSalary()
        {
            double asa = (sal * 12);
            return asa;
        }
        public void show()
        {
            Console.WriteLine($"ФИО = {FIO}, зарплата = {sal}");
            return;
        }

    }
    

}

