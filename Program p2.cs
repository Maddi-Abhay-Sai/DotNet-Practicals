using System;

namespace Practical_2_Employee_Payroll
{
    // Interface
    interface IPayroll
    {
        void calcsal();
    }

    class employee
    {
        public int emplid;
        public string ename;
        public double bsal;

        public employee()
        {
            Console.WriteLine("************************");
            Console.WriteLine("Employee Payroll System");
            Console.WriteLine("************************");
        }

        public void acceptdet()
        {
            Console.Write("Enter Employee ID : ");
            emplid = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Employee Name : ");
            ename = Console.ReadLine();

            Console.Write("Enter Basic Salary : ");
            bsal = Convert.ToDouble(Console.ReadLine());
        }

        public void dispdet()
        {
            Console.WriteLine("\nEmployee ID : " + emplid);
            Console.WriteLine("Employee Name : " + ename);
            Console.WriteLine("Basic Salary : " + bsal);
        }
    }

    // Full-Time Employee
    class fulltimeemployee : employee, IPayroll
    {
        public void calcsal()
        {
            double hra = 0.40 * bsal;
            double da = 0.20 * bsal;
            double ma = 0.10 * bsal;
            double pf = 0.12 * bsal;

            double netsal = (bsal + hra + da + ma) - pf;

            Console.WriteLine("Employee Type : Full-Time");
            Console.WriteLine("Net Salary : " + netsal);
        }
    }

    // Part-Time Employee
    class parttimeemployee : employee, IPayroll
    {
        public void calcsal()
        {
            double hra = 0.30 * bsal;
            double da = 0.10 * bsal;
            double ma = 0.05 * bsal;
            double pf = 0.08 * bsal;

            double netsal = (bsal + hra + da + ma) - pf;

            Console.WriteLine("Employee Type : Part-Time");
            Console.WriteLine("Net Salary : " + netsal);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            IPayroll emp;

            Console.WriteLine("1. Full-Time Employee");
            Console.WriteLine("2. Part-Time Employee");
            Console.Write("Enter Choice : ");

            int ch = Convert.ToInt32(Console.ReadLine());

            if (ch == 1)
            {
                fulltimeemployee ft = new fulltimeemployee();
                ft.acceptdet();
                ft.dispdet();

                emp = ft;        // Polymorphism
                emp.calcsal();
            }
            else
            {
                parttimeemployee pt = new parttimeemployee();
                pt.acceptdet();
                pt.dispdet();

                emp = pt;        // Polymorphism
                emp.calcsal();
            }

            Console.ReadLine();
        }
    }
}