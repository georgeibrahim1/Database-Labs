using System;

/*
    - Theoritical Stuff
        - Data Types between c++ & c#
            - Value Types:
                - stored in stack
                - same behaviour in both but only some data in c# are by default a value type like : 
                    - struct
                    - enums
                    - primitave data types
                - value types are destroyed when thier context is destroyed
                - Not Declared with new operator
            - Reference Type: 
                - In C++ : 
                    - Availabe with reference and pointers
                - In C# :
                    - some default types like : 
                        - Classes
                            - Attributes inside
                        - Arrays
                        - Interfaces
                        - String
                            - they are immutable, if changed -> new one, new refernce
                    - reference types are destroyed by the garbage collector at an unspecified time after the last reference to them is removed.
                    - Declared with new operator
            - Pointer Type:
                - Available for both but not recommended in C#
        
        - Classes in C# : 
            - Only Public Inherit && One Class Parent
            - Can Inherit many interfaces
            - Virtual AND Override also exist in classes
        
        - Interfaces in C# : 
            - It contains the signature of methods without the implementations as once you inherit them, you need to implement all of functions
            - Interfaces may derive from other interfaces
            - Implicit Casting
            - Two Kinds : 
                - Implicit
                - Explicit
        
        - Loops in C# :
            - same as c++ 
            - foreach(int el in numbers) {}
            - arr.Length
        
        - Passing to functions in C# : 
            - pass by value
            - pass by reference using :
                - func(ref int x) { // code}
                    - func(ref num)
        
        - Properties Vs Fields in C#
            - public string Title { get; set; } ===
                private string _title;
                public string Title
                {
                    get { return _title; }  // getter
                    set { _title = value; } // setter (خد بالك)
                }
            - get -> read-only
            - set -> write-only
            - or add your own logic like : 
                private int _year;
                public int PublicationYear
                {
                    get { return _year; }
                    set 
                    { 
                        if (value < 0) throw new ArgumentException("Year can’t be negative");
                        _year = value; 
                    }
                }
            - public string Secret { private get; set; } // write-only from outside
                - public string Title { get; private set; }
            - If not written -> Fields    
*/


namespace Example1
{
    struct Books
    {
        public string title; // private by default as classes not like structs in cpp
        public string author;
        public string subject;
        public string book_id;
    }
    class Program
    {
        static void Main(string[] args)
        {

            // primitive Data Types
            int age = 20;
            notInitalized = "4";
            var message = "ok"; // like auto, but the type will not change
            const int ok = 10;
            double pi = 10, ji = 3, fd = 2;

            // Arrays
            double[] balance = new double[10];
            int[] arr = new int[3] { 1, 2, 3 }; // intialized

            int[,] array = new int[4, 2] { { 1, 2 }, { 1, 2 }, { 1, 2 }, { 1, 2 } };
            int[,] matrix = new int[3, 3];
            // Initializing the matrix
            matrix[0, 0] = 1; matrix[0, 1] = 2; matrix[0, 2] = 3;
            matrix[1, 0] = 4; matrix[1, 1] = 5; matrix[1, 2] = 6;
            matrix[2, 0] = 7; matrix[2, 1] = 8; matrix[2, 2] = 9;

            int[][] jaggedArray = new int[2][]; // array of arrays ( like hash tables)
            jaggedArray[0] = new int[4];
            jaggedArray[1] = new int[2];

            int[][] f = new int[2][];
            f[0] = new int[2] { 1, 2 };
            f[1] = new int[3] { 1, 2 , 3};
            f[2] = new int[4] { 1, 2 , 4,3};


            // struct instances
            Books Book1;
            Books Book2;
            Book1.author = "fff";


            // IO 
            string input = Console.ReadLine();
            int number = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("a = {0}, b = {1}, sum = {2}", a, b, a + b);
            Console.WriteLine($"Your number is: {number}");
            Console.ReadKey();  // use if console terminates automatically

            // String
            string s1 = "Hello";
            string s2 = s1;   // s2 points to the same string object as s1

            Console.WriteLine(Object.ReferenceEquals(s1, s2)); // True

            s1 = s1 + " World";  // creates a new string "Hello World"
                                // s1 now points to the new string
                                // s2 still points to "Hello"

            Console.WriteLine(s1); // Hello World
            Console.WriteLine(s2); // Hello

        }
    }
}

namespace Example2
{
    class Box
    {
        public double length;
        public double breadth;
        public double height;
    }

    class Boxtester
    {
        static void Main(string[] args)
        {
            Box box1 = new Box();
            Box box2 = new Box();
            box1.height = 4;
            box2.height = 2;
        }
    }
}

// Interfaces
// Implicit
namespace Example3
{
    interface IWalk
    {
        void Walk();
    }

    interface ITalk
    {
        void Talk();
    }

    class Person : IWalk, ITalk
    {
        public void Walk()
        {
            Console.WriteLine("I am walking.");
        }

        public void Talk()
        {
            Console.WriteLine("I am talking.");
        }
    }

    class Program
    {
        static void Main()
        {
            Person p = new Person();
            p.Walk();
            p.Talk();
        }
    }
}
    // Explicit
interface ISampleInterface {
    void SampleMethod();
}

class ImplementationClass : ISampleInterface {
    // Explicit interface member implementation
    void ISampleInterface.SampleMethod() {
        Console.WriteLine("Explicit implementation called.");
    }
}

class Program {
    static void Main() {
        // Must use interface reference
        ISampleInterface obj = new ImplementationClass();
        obj.SampleMethod();  // Works ✅

        // new ImplementationClass().SampleMethod(); ❌ ERROR
    }
}


    // Interfaces may derive from other interfaces
interface IMove
{
    void Move();
}

interface IFly : IMove {   // IFly extends IMove
    void Fly();
}

class Bird : IFly
{
    public void Move()
    {
        Console.WriteLine("Bird moves.");
    }
    public void Fly()
    {
        Console.WriteLine("Bird flies.");
    }
}

    // Implicit casting
interface IAnimal
{
    void Speak();
}

class Dog : IAnimal
{
    public void Speak()
    {
        Console.WriteLine("Woof!");
    }
}

class Program
{
    static void Main()
    {
        Dog myDog = new Dog();

        // Implicit casting
        IAnimal animal = myDog;

        animal.Speak(); // Works fine
    }
}

// Virtual AND override
namespace Example7
{
    class Shape
    {
        protected int width, height;
        public Shape(int w = 0, int h = 0)
        {
            width = w;
            height = h;
        }
        public virtual int area()
        {
            Console.WriteLine("Parent Class Area");
            return 0;
        }
    }
    class Rectangle : Shape
    {
        public Rectangle(int w = 0, int h = 0) : base(w, h)
        {
        }
        public override int area()
        {
            Console.WriteLine("Rectangle Class Area: ");
            return width * height;
        }
    }
    class Oop
    {
        static void Main(string[] args)
        {
            Rectangle r1 = new Rectangle(2, 4);
            Console.WriteLine(r1.area());
        }
    }
}



