using System;

namespace Task06_Structs
{
    #region Question 1 - Point struct
    public struct Point
    {
        public int X { get; set; }
        public int Y { get; set; }

        // default constructor
        public Point() : this(0, 0) { }

        // parameterized
        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }

        public override string ToString()
        {
            return $"({X}, {Y})";
        }
    }
    #endregion

    #region Question 2 - TypeA access modifiers
    public class TypeA
    {
        private int F = 10;       // only inside class
        internal int G = 20;      // same assembly
        public int H = 30;        // everywhere

        public int GetF() { return F; } // expose F through method
    }
    #endregion

    #region Question 3 - Employee struct with encapsulation
    public struct Employee
    {
        private int empId;
        private string name;
        private double salary;

        public Employee(int id, string n, double s)
        {
            empId = id;
            name = n;
            salary = s;
        }

        // properties
        public int EmpId
        {
            get { return empId; }
            set { empId = value; }
        }

        public double Salary
        {
            get { return salary; }
            set
            {
                if (value >= 0)
                    salary = value;
                else
                    Console.WriteLine("Salary can't be negative");
            }
        }

        // method style access
        public string GetName() { return name; }
        public void SetName(string n) { name = n; }

        public override string ToString()
        {
            return $"ID: {empId}, Name: {name}, Salary: {salary}";
        }
    }
    #endregion

    #region Question 4 - Point with constructor overloading
    public struct Point2
    {
        public int X { get; set; }
        public int Y { get; set; }

        // sets X to specific value, Y stays 0
        public Point2(int x) : this(x, 0) { }

        // sets both
        public Point2(int x, int y)
        {
            X = x;
            Y = y;
        }

        public override string ToString()
        {
            return $"({X}, {Y})";
        }
    }
    #endregion

    #region Question 5 - custom ToString in Point
    // already done in Question 1 struct, let's make another version
    public struct Point3
    {
        public double X { get; set; }
        public double Y { get; set; }

        public Point3(double x, double y)
        {
            X = x;
            Y = y;
        }

        public override string ToString()
        {
            return $"Point at X={X:F2}, Y={Y:F2}";
        }
    }
    #endregion

    #region Question 6 - Value type vs Reference type behavior
    public struct PointStruct
    {
        public int X;
        public PointStruct(int x) { X = x; }
    }

    public class EmployeeClass
    {
        public string Name;
        public EmployeeClass(string name) { Name = name; }
    }

    #endregion

    internal class Program
    {
        static void Main(string[] args)
        {
            Question1();
            Question2();
            Question3();
            Question4();
            Question5();
            Question6();
        }

        #region Question 1 - Test Point struct
        static void Question1()
        {
            Console.WriteLine("=== Question 1 ===");

            Point p1 = new Point();       // default
            Point p2 = new Point(3, 7);   // parameterized

            Console.WriteLine("p1 = " + p1);
            Console.WriteLine("p2 = " + p2);

            Console.WriteLine();
        }
        #endregion

        #region Question 2 - Access Modifiers
        static void Question2()
        {
            Console.WriteLine("=== Question 2 ===");

            TypeA obj = new TypeA();

            // F is private - can't access directly, use method
            Console.WriteLine("F (via method) = " + obj.GetF());

            // G is internal - accessible in same assembly
            Console.WriteLine("G (internal) = " + obj.G);

            // H is public - accessible everywhere
            Console.WriteLine("H (public) = " + obj.H);

            Console.WriteLine();
        }
        #endregion

        #region Question 3 - Employee encapsulation
        static void Question3()
        {
            Console.WriteLine("=== Question 3 ===");

            Employee emp = new Employee(1, "Ahmed", 5000);
            Console.WriteLine(emp);

            // use setter
            emp.SetName("Mohamed");
            emp.Salary = 6000;
            Console.WriteLine("After update: " + emp);

            // try negative salary
            emp.Salary = -100;

            Console.WriteLine();
        }
        #endregion

        #region Question 4 - Constructor overloading
        static void Question4()
        {
            Console.WriteLine("=== Question 4 ===");

            Point2 p1 = new Point2(5);     // Y will be 0
            Point2 p2 = new Point2(3, 8);  // both set

            Console.WriteLine("p1 = " + p1);
            Console.WriteLine("p2 = " + p2);

            Console.WriteLine();
        }
        #endregion

        #region Question 5 - Custom formatting in ToString
        static void Question5()
        {
            Console.WriteLine("=== Question 5 ===");

            Point3 p1 = new Point3(1.5, 2.75);
            Point3 p2 = new Point3(10, 0.333);
            Point3 p3 = new Point3(-3, 9.1);

            Console.WriteLine(p1);
            Console.WriteLine(p2);
            Console.WriteLine(p3);

            Console.WriteLine();
        }
        #endregion

        #region Question 6 - Value type vs Reference type
        static void ChangeStruct(PointStruct p)
        {
            p.X = 999; // this won't affect original - it's a copy
        }

        static void ChangeClass(EmployeeClass e)
        {
            e.Name = "Changed!"; // this WILL affect original - it's a reference
        }

        static void Question6()
        {
            Console.WriteLine("=== Question 6 ===");

            PointStruct ps = new PointStruct(10);
            Console.WriteLine("Before ChangeStruct: " + ps.X);
            ChangeStruct(ps);
            Console.WriteLine("After ChangeStruct: " + ps.X); // still 10 - struct is value type

            EmployeeClass ec = new EmployeeClass("Sara");
            Console.WriteLine("Before ChangeClass: " + ec.Name);
            ChangeClass(ec);
            Console.WriteLine("After ChangeClass: " + ec.Name); // changed - class is ref type

            Console.WriteLine();
        }
        #endregion
    }
}
