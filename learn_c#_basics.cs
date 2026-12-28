//? OOPS concepts
//? Start of C# program
//? NameSpace
//? Classes - static, non-static, abstract, sealed, partial, nested, generic
//? Methods - static, non-static, abstract, virtual, override, Injection of methods from different namespaces
//? Access Modifiers
//? Interfaces and Abstract classes
//? Dependency Injection (DI) and Inversion of Control (IoC)-Constructor Injection, Method Injection, Property Injection
//? Extension Methods
//? Attributes: Create custom attributes, use predefined attributes, reflection to read attributes
//? How memory is allocated for static and non-static classes and methods
//? How multi-threading works in C# and how to make static methods thread-safe
//? Async await and Task Parallel Library (TPL) for asynchronous programming
//? Design patterns - Singleton, Factory, Observer, Strategy, Decorator, Adapter, Facade, Proxy, Command, Template Method, Builder, Composite, State, Mediator, Flyweight




//? OOPS concepts, their definition and how they are implemented in c#:
//MARK: OOPS concepts
// // 
// Core Definitions

// • Encapsulation: Bundling data (fields/properties) and methods into a single unit (a class) while restricting direct access to sensitive internal state using access modifiers (private, protected, public).
// • Abstraction: Hiding complex internal implementation details and exposing only the essential features or contracts (typically using abstract classes or interfaces).
// • Inheritance: Allowing a child (derived) class to acquire the properties and methods of a parent (base) class (:) to promote code reuse.
// • Polymorphism: Allowing objects of different classes to be treated as objects of a common base type, while executing their own specific behavior (achieved via method overriding with virtual/override or method overloading).

// // 
// using System;
// using System.Collections.Generic;

// namespace OopAllInOne
// {
//     //# 1. ABSTRACTION: Defines a high-level contract without implementation details.
//     public abstract class PaymentMethod
//     {
//         // 2. ENCAPSULATION: Private backing field protects sensitive data from direct external tampering.
//         private decimal _balance;

//         // Public property provides controlled read/write access with validation.
//         public decimal Balance
//         {
//             get { return _balance; }
//             protected set 
//             {
//                 if (value >= 0)
//                     _balance = value;
//             }
//         }

//         public string AccountHolder { get; }

//         protected PaymentMethod(string accountHolder, decimal initialBalance)
//         {
//             AccountHolder = accountHolder;
//             Balance = initialBalance;
//         }

//         // Abstract method forces derived classes to provide their own implementation.
//         public abstract void ProcessPayment(decimal amount);

//         // Virtual method provides a default behavior that child classes can optionally override.
//         public virtual void PrintReceipt(decimal amount)
//         {
//             Console.WriteLine($"[Receipt] {AccountHolder} paid {amount:C}. Remaining balance: {Balance:C}");
//         }
//     }

//     //# 3. INHERITANCE: CreditCard inherits properties and methods from PaymentMethod.
//     public class CreditCard : PaymentMethod
//     {
//         public decimal CreditLimit { get; }

//         public CreditCard(string accountHolder, decimal initialBalance, decimal creditLimit) 
//             : base(accountHolder, initialBalance)
//         {
//             CreditLimit = creditLimit;
//         }

//         //# 4. POLYMORPHISM (Overriding): Specific implementation for CreditCard.
//         public override void ProcessPayment(decimal amount)
//         {
//             if (amount <= Balance + CreditLimit)
//             {
//                 // Accessing protected setter from base class
//                 Balance = Math.Max(0, Balance - amount);
//                 Console.WriteLine($"Credit Card charge of {amount:C} approved for {AccountHolder}.");
//                 PrintReceipt(amount);
//             }
//             else
//             {
//                 Console.WriteLine($"Credit Card declined for {AccountHolder}: Exceeds limit.");
//             }
//         }
//     }

//     //#3. INHERITANCE: UpiWallet also inherits from PaymentMethod.
//     public class UpiWallet : PaymentMethod
//     {
//         public UpiWallet(string accountHolder, decimal initialBalance) 
//             : base(accountHolder, initialBalance) { }

//         // 4. POLYMORPHISM (Overriding): Different implementation for UpiWallet.
//         public override void ProcessPayment(decimal amount)
//         {
//             if (amount <= Balance)
//             {
//                 Balance -= amount;
//                 Console.WriteLine($"UPI transfer of {amount:C} successful for {AccountHolder}.");
//                 PrintReceipt(amount);
//             }
//             else
//             {
//                 Console.WriteLine($"UPI transfer failed for {AccountHolder}: Insufficient funds.");
//             }
//         }

//         //# 4. POLYMORPHISM (Overloading): Same method name, different parameters.
//         public void ProcessPayment(decimal amount, string note)
//         {
//             Console.WriteLine($"Note: {note}");
//             ProcessPayment(amount);
//         }
//     }

//     class Program
//     {
//         static void Main()
//         {
//             // 4. POLYMORPHISM (Runtime): Storing different derived objects in a base-type list.
//             List<PaymentMethod> payments = new List<PaymentMethod>
//             {
//                 new CreditCard("Aarav", initialBalance: 500m, creditLimit: 1000m),
//                 new UpiWallet("Priya", initialBalance: 800m)
//             };

//             // The loop calls ProcessPayment without needing to know the exact subclass type.
//             foreach (PaymentMethod method in payments)
//             {
//                 method.ProcessPayment(600m);
//                 Console.WriteLine();
//             }

//             // Demonstrating method overloading on UpiWallet
//             UpiWallet wallet = new UpiWallet("Rohan", 1000m);
//             wallet.ProcessPayment(250m, "Dinner split");
//         }
//     }
// }



//? Start of C#
//MARK: Start of C#
// c# code to must have a public void Main method for it to compile. C# has a Main method (usually inside a Program class) that acts as the single entry point to start your application.
// Unlike Java, where the class name must match the filename and hold a main method, C# looks for a static Main method (with a capital M) inside a class—traditionally named Program—located in Program.cs.

// Use code with caution.
// • Class Name: Doesn't strictly have to be Program (you can configure any class in project settings), though Program is the universal standard.
// • Method Name: Must be Main (if written explicitly) and must be static so the runtime can call it without creating an instance of Program first.


//$ 1. The Traditional Entry Point

// In standard C# setup, execution begins at the Main method, which is where your whole dependency injection setup is typically wired together and started.
// csharp
// class Program
// {
//     static void Main(string[] args)
//     {
//         // 1. Setup dependencies (Wiring everything together)
//         IEmailSender emailSender = new SmtpEmailSender();
//         OrderProcessor processor = new OrderProcessor(emailSender);

//         // 2. Start execution
//         processor.ProcessOrder();
//     }
// }
// Use code with caution.

//$ 2. Modern C# (Top-Level Statements)

// In modern C# (C# 9 and later), Microsoft introduced top-level statements to reduce boilerplate code. You don't actually have to type class Program or static void Main anymore—you can just write your startup code directly at the top of Program.cs.
// csharp
// // Program.cs (No explicit class or Main method written)
// IEmailSender emailSender = new SmtpEmailSender();
// OrderProcessor processor = new OrderProcessor(emailSender);

// processor.ProcessOrder();
// Use code with caution.
// Under the hood, the C# compiler automatically wraps this code into a hidden Program class and a Main method for you when it builds the app.

//$ 3. How it Connects to Dependency Injection (Composition Root)

// In real-world C# apps (like ASP.NET Core web apps), Program.cs acts as the Composition Root—the single place at the very start of the app where all interfaces are mapped to concrete classes before the app begins running.
// csharp
// // Modern ASP.NET Core Program.cs example
// var builder = WebApplication.CreateBuilder(args);

// // Register interfaces and their implementations
// builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();
// builder.Services.AddScoped<OrderProcessor>();

// var app = builder.Build();
// app.Run(); // Starts the application




//$ Can the start file be named anything else other than program.cs ?
//  Yes, the file and class can be named anything you want, and you don't even have to configure anything if there is only one Main method in your project.
// However, if you have multiple Main methods or want to specify one explicitly, you can point the compiler to your chosen class. If there is no Main method at all in an executable app, the code won't compile.


//$ 1. Can the file and class be named something else?
// Yes. Unlike Java, C# does not care what the .cs file or class is named. The compiler simply scans all .cs files in your project looking for a static void Main method (or a file using top-level statements).
// For example, you can delete Program.cs, create a file called AppStarter.cs, and put your entry point inside a Bootstrap class:
// csharp
// // AppStarter.cs
// namespace MyStoreApp
// {
//     class Bootstrap
//     {
//         static void Main(string[] args)
//         {
//             Console.WriteLine("Started from Bootstrap!");
//         }
//     }
// }
// Use code with caution.
// As long as this is the only Main method in your project, C# will find it and run it automatically without any extra setup.

//$ 2. How to choose a specific entry point (if you have multiple Main methods)
// If you have two classes with Main methods (for example, Bootstrap.Main and TestRunner.Main), the compiler will throw an error (CS0017: Program has more than one entry point defined).
// To tell C# which class to use, set the <StartupObject> property in your project's .csproj file:
// xml
// <Project Sdk="Microsoft.NET.Sdk">

//   <PropertyGroup>
//     <OutputType>Exe</OutputType>
//     <TargetFramework>net8.0</TargetFramework>
//     <!-- Specify Namespace.ClassName here -->
//     <StartupObject>MyStoreApp.Bootstrap</StartupObject>
//   </PropertyGroup>

// </Project>

//$ 3. What happens if there is no Main method?
// What happens depends on the type of project you are building:
// • Executable Apps (Console, Web, Desktop): If there is no Main method (and no top-level statements), the build fails immediately with compiler error CS5001: Program does not contain a static 'Main' method suitable for an entry point. Without an entry point, the operating system doesn't know where to begin executing instructions.
// • Class Libraries (.dll files): If you are building reusable code meant to be imported by other projects (where <OutputType>Library</OutputType> is set in the .csproj), no Main method is needed. Libraries aren't meant to run on their own; they just provide classes and interfaces (like IEmailSender or OrderProcessor) to an executable project that does have a Main method.


//$ How Main method connects the whole app
// In C#, the Main method acts as the central orchestrator (or composition root) that connects to the rest of your program by referencing namespaces, creating objects, and calling methods across different files and classes.

// Even if your application has hundreds of files, the compiler combines them into a single program (assembly), allowing Main to reach into any accessible part of the system.

// 1. Bringing Other Files into Scope (using and Namespaces)

// When your code is split across multiple files (e.g., OrderProcessor.cs, EmailSender.cs), C# uses namespaces to organize them. Main connects to those files in one of two ways:
// • Adding a using directive at the top of Program.cs so you can use class names directly.
// • Using the fully qualified name (NamespaceName.ClassName) inline.

// 2. Instantiating Objects & Wiring Dependencies

// Because Main is static, it cannot directly call non-static methods on other classes. Instead, Main acts like a factory floor—it builds the objects your system needs and plugs them into one another (often using constructors, like in Dependency Injection):

// csharp
// using MyApp.Notifications; // 1. Pull in the namespace from another file
// using MyApp.Orders;

// namespace MyApp
// {
//     class Program
//     {
//         static void Main(string[] args)
//         {
//             // 2. Create the building blocks (objects) from other classes
//             IEmailSender emailSender = new SmtpEmailSender();

//             // 3. Connect them together by passing one object into another
//             OrderProcessor processor = new OrderProcessor(emailSender);

//             // 4. Kick off the program's actual work
//             processor.ProcessOrder(orderId: 101);
//         }
//     }
// }
// Use code with caution.

// 3. Calling Static Helper Methods

// If another class has static methods (like Math.Max() or a custom Logger.Log()), Main doesn't need to create an object with new. It connects directly using ClassName.MethodName().

// 4. Pulling in External Libraries (NuGet & Class Libraries)

// If parts of your system live in completely separate projects (like a DataAccess project or a third-party NuGet package):
// 1. You add a Project Reference or Package Reference in your .csproj file.
// 2. Once referenced, Main connects to them the exact same way—with a using statement and object creation.

// How the Execution Flow Works

// Think of Main as the first domino:
// 1. The .NET runtime starts at Main.
// 2. Main creates Object A and Object B, passing B into A.
// 3. Main calls A.Start().
// 4. Inside A.Start(), Object A calls methods on Object B, which might create Object C, and so on—creating a chain reaction across your entire codebase until the work finishes and control returns to Main to exit.



//? Namespace
//MARK: Namespace


// Yes, you can absolutely use a method from a different namespace. 
// To do this, you either type out the fully qualified name of the method's class (e.g., NamespaceName.ClassName.MethodName()) or use an import directive at the top of your file (like "using" NamespaceName; in C# or "import" in Java) so you can call the method directly.

//# Why Do We Have Different Namespaces?
// Namespaces serve as virtual folders or logical containers for your code. Without them, managing code in medium to large applications would be a nightmare for two primary reasons:

// 1.Preventing Naming Conflicts(Name Collisions)In programming, you cannot have two items with the exact same name in the same scope. Namespaces solve this by creating distinct boundaries.
// The Problem: If you are building an online store, you might write a class called User.If you also import a third-party payment library, that library might also have a class called User.Without namespaces, your program will crash because it cannot tell them apart.
// The Solution: Namespaces isolate the names. You can seamlessly use MyStore.Users.Profile and PayPal.API.Users.Profile in the exact same file without any errors.

// 2. Organizing Code Cleanly
// As codebases grow to hundreds or thousands of files, namespaces act like a clean filing cabinet. They group related classes, interfaces, and methods together.For example, a large system will group all database code under Company.App.Data, user interface code under Company.App.UI, and security logic under Company.App.Security.

//#How to Use a Method From Another Namespace
// Imagine you have a utility method located in a separate namespace called Utilities. Here are the two ways you can access it in your main code:Approach 1: Import the Namespace (Recommended)By importing the namespace at the top of your file, you tell the program where to look. This keeps your actual code clean and easy to read.csharp

// 1. Import the external namespace at the very top
// using Utilities; 

// namespace MainApplication 
// {
//     class Program 
//     {
//         static void Main() 
//         {
//             // 2. Call the method normally
//             Calculator.Add(5, 10); 
// Only static classes and methods can be called without instantiation. If the method is not static, you must create an object of the class first before calling it.
//         }
//     }
// }

// Use code with caution.
// Approach 2: Use the Fully Qualified Name, If you only need to use a method once, or if you have two namespaces with identical class names and need to be explicit, you can type out the full path.
// csharp
// namespace MainApplication 
// {
//     class Program 
//     {
//         static void Main() 
//         {
//             // Call the method by writing out its entire path
//             Utilities.Calculator.Add(5, 10); 
//             Only static classes and methods can be called without instantiation. If the method is not static, you must create an object of the class first before calling it.
//         }
//     }
// }

//# Pre-defined methods from a predefined class and predefined namespace
// System.Math.Abs: Finds the positive value of a negative number using Math in System.
// System.Math.Pow: Raises a number to a power using Math in System.
// System.String.Concat: Joins two text strings together using String in System.
// System.DateTime.Now: Gets the current date and time using DateTime in System.

//Note: System is a namespace.  
// It is the most fundamental namespace in C# and contains the core classes you use every day.Here is how namespaces, classes, and methods fit together, along with how to use the using directive to clean up your code.

//# Understanding the Hierarchy
// Think of a namespace as a digital filing cabinet.
// Namespace(System): The cabinet.It groups related code together to prevent naming conflicts.
// Class (Math): A drawer inside the cabinet.It groups related fields and methods.
// Method (Sqrt): A specific tool inside the drawer that performs an action.

//# Example 1: Without a Using Directive
// Without a using directive, you must type the fully qualified name(the entire path) to access a method.
// csharp
// class Program
// {
//     static void Main()
//     {
//         // You must specify the full path: Namespace.Class.Method()
//         double result = System.Math.Sqrt(25);
//         System.Console.WriteLine(result); 
//     }
// }
// Use code with caution.

//#Example 2: With a Using Directive
// The using directive tells the compiler where to look for classes. It lets you skip typing the namespace name every time.
// csharp// This imports the System namespace

// using System; 

// class Program
// {
//     static void Main()
//     {
//         // Now you can directly use the classes inside System
//         double result = Math.Sqrt(25);
//         Console.WriteLine(result); 
//     }
// }
// Use code with caution.

//# Example 3: Working with System.IO
// The System.IO namespace contains classes for reading and writing files. It is a sub-namespace inside System.csharp

// using System;
// using System.IO; 

// class Program
// {
//     static void Main()
//     {
//         string path = "example.txt";
//         string content = "Hello, C#!";

//         // Predefined WriteAllText method from predefined File class
//         File.WriteAllText(path, content);

//         // Predefined ReadAllText method
//         string readText = File.ReadAllText(path);
//         Console.WriteLine(readText);
//     }
// }

//Note: # system and system.IO are two different name spaces ?? If no, then why did we have to import System.IO again ?? wasn't just the system enough ??
// No. Importing System is not enough to use System.IO. 
// While they are closely related, C# treats them as two distinct namespaces.

//# The Nested Folder Concept
// Think of namespaces like folders on your computer:
// System is the main folder. It contains basic tools like Console and Math.
// System.IO is a subfolder inside the main folder. It contains file-handling tools like File and Directory.
// In C#, importing a main folder does not automatically import its subfolders. Each sub-namespace must be explicitly imported.

//# Code Comparison
// Here is how the compiler sees your shortcuts based on your using directives:
// If you only write using System;✅
//   You can type Console instead of System.Console.❌  
//   You cannot type File. You must type the full path: System.IO.File.
// If you write both using System; and using System.IO;✅ 
// You can type Console.✅ 
// You can type File.

//# Why does C# work this way?
// Performance: It keeps the compiler efficient by only searching the specific locations you ask it to search.
// Naming Conflicts: It prevents name clashes. If System automatically imported every sub-namespace, a class named File in one subfolder might conflict with a class named File in another subfolder.

// the best practice is to always have the path of the namespace till the class you want to use. this gives you picture of where the class is located in the project structure. if you import a parent namespace, it doesn't bring along it's sub-namespace. you have to import them separately.


//# Both System.Collections and System.Collections.Generic are namespaces.You are completely right about the nested structure. Here is how it breaks down:
// The Nested Structure
// System: This is the top-level (root) namespace provided by Microsoft.
// Collections: This is a sub-namespace inside System.
// Generic: This is a sub-namespace inside Collections.

// In C#, dots (.) are used to show this hierarchy.Visual HierarchyYou can picture it like folders on your computer:text📁 System (Root Namespace)
//    │
//    └── 📁 Collections (Sub-namespace)
//         │   📄 ArrayList, Hashtable, IEnumerable (Classes/Interfaces)
//         │
//         └── 📁 Generic (Sub-namespace)
//                 📄 List<T>, Dictionary<TKey, TValue>, IEnumerable<T>
// Use code with caution.Why are they built this way?Developers nest namespaces to group related code logically.Everything related to storing data goes inside Collections.The specific tools that use modern "Generics" (type safety) are grouped one step deeper inside Generic so they do not get mixed up with the older tools.

//# Namespaces
// A namespace is a container used to organize code files and prevent name conflicts.
// System.Collections: Contains older, non-generic collection types(like ArrayList or Hashtable). It provides the classic, non-generic IEnumerable interface.
// System.Collections.Generic: Contains modern, type-safe collection types(like List<T> or Dictionary<TKey, TValue>). It provides the generic IEnumerable<T> interface used in the previous example.


//# Classes and Interfaces
// In the specific snippet you provided, System.Collections and System.Collections.Generic are namespaces, so they contain types rather than being classes themselves.Here are the prominent classes and interfaces that live inside them:

// Inside System.Collections.Generic
// List<T>: A dynamic array class that automatically resizes.
// Dictionary<TKey, TValue>: A class representing a collection of key-value pairs.
// Queue<T>: A class that stores items in a first-in, first-out (FIFO) order.
// Stack<T>: A class that stores items in a last-in, first-out (LIFO) order.
// IEnumerable<T>: Note: This is an interface, not a class. It defines the structure for forward-only iteration over a generic collection.

// Inside System.Collections
// ArrayList: An older, non-generic class that stores dynamically resizing arrays of objects.
// Hashtable: An older, non-generic class that stores key-value pairs of objects.
// IEnumerable: Note: This is an interface, not a class. It defines the structure for forward-only iteration over a non - generic collection.

//$ This means tht we can't List<T> from System.Collections namespace because List<T> is not present in System.Collections namespace. It is present in System.Collections.Generic namespace. So we have to import System.Collections.Generic namespace to use List<T> class.

//# Essential Namespaces Under System:

// System.Collections.Generic: Defines type-safe generic collection classes like List<T>, Dictionary<TKey, TValue>, and Queue<T>.
// System.IO: Contains types that handle reading and writing to files, streams, and directories.System.Linq: Provides classes and interfaces that support Language Integrated Query queries for filtering and transforming data.
// System.Text: Holds classes like StringBuilder and support for abstract character encodings(ASCII, UTF-8).
// System.Text.Json: Offers high-performance, low-allocating tools for serializing and deserializing JSON text.
// System.Threading.Tasks: Simplifies concurrent and asynchronous programming using tasks via async and await.
// System.Net.Http: Contains the HttpClient class and components for modern programming over HTTP networks.
// System.Data: Represents the foundational components of the ADO.NET architecture used for accessing relational databases
// System.Diagnostics: Provides classes to interact with system processes, event logs, performance counters, and debugging tools


//# Works perfectly without 'using System'; 

// because "System" is the root namespace of the .NET Framework and is automatically included in every C# project. The compiler knows to look there for fundamental types like string, int, and Console. However, if you want to use classes from sub-namespaces like System.IO or System.Collections.Generic, you must explicitly import those namespaces with a using directive at the top of your file.

// string text = "Hello World"; 
// string upper = text.ToUpper(); 

// // Throws a compilation error unless 'using System;' is declared at the top
// String text = "Hello World"; 

// // Works without 'using System;'
// string.Concat("A", "B"); 

// // Requires 'using System;'
// String.Concat("A", "B"); 

// string (Lowercase)| C# Reserved
// String (Uppercase)| .NET Framework Class


//# The Difference: Properties vs. Fields
// Field: A variable declared directly inside a class to hold raw data. | private int age; | 
// Encapsulation Poor, exposing fields directly breaks encapsulation because data cannot be validated before being saved

// Property:A wrapper around a field that acts like a method but looks like a variable.| public int Age { get; set; }. Excellent encapsulation. You can intercept data access using get and set blocks to run validation logic.


//? Classes?
//MARK: Classes
// Classes are reference types that can contain fields, properties, methods, events, and other members. 
// They are used to create objects that can have state and behavior. 
// Classes can be instantiated using the new keyword, and they support inheritance and polymorphism.

//$ Class members:
// Fields:	Variables declared directly inside a class to store data. Usually kept private.	
// private int _count;

// Properties:	Smart fields with get and set accessors to safely read or validate data.	
// public string Name { get; set; }

// Methods:	Functions that define actions or operations the class can perform.	
// public void AddVisit() { ... }

// Constructors:	Special methods matching the class name that run automatically to initialize a new object. We can have different constructors with different parameters(overloading). If we don't have a constructor, c# adds a default constructor for us but with no parameters. Constructor can't be made private. If we want to make a class non-instantiable, we can make it static or abstract.
// public Car(string model) { ... }

// Constants:	Immutable values known at compile time that cannot be changed.	
// public const int MaxUsers = 100;

// Events:	Notifications a class sends out when something happens.	
// public event EventHandler Clicked;

// Indexers:	Allow an object to be indexed just like an array using [ ].	
// public string this[int i] => _items[i];

// Nested Types:	Another class, struct, or enum declared inside the outer class.	
// public enum Status { Active, Idle }


//$ How Members Are Categorized

// Instance vs. Static:
// 	• Instance members belong to a specific object created with new. Each object gets its own copy of instance fields. You access them via the object variable (e.g., myCar.StartEngine()).
// 	• Static members (marked with static) belong to the class itself and are shared across all objects. You access them via the class name (e.g., Math.Abs(-5)).

// Access Modifiers: By default, all members inside a C# class are private (accessible only inside that same class). You use keywords like public, protected, or internal to expose them elsewhere.

//$ Example of a Class in C#
// public class BankAccount
// {
// // 1. Constant
// public const string Currency = "USD";

// // 2. Private Field (internal data)
// private decimal _balance;

// // 3. Public Property (controlled access to data)
// public string Owner { get; set; }

// // 4. Constructor (runs when 'new BankAccount()' is called)
// public BankAccount(string owner, decimal initialDeposit)
// {
//   Owner = owner;
//   _balance = initialDeposit;
// }

// // 5. Method (behavior/action)
// public void Deposit(decimal amount)
// {
//   if (amount > 0)
//   {
//     _balance += amount;
//   }
// }
// }

// public class Program {
//  public static void Main {
//  BankAccount account = new BankAccount("Alice", 1000);
// }

//}


//# Example of a Class and why do we need to instantiate it?
// A class is a blueprint for creating objects. It defines the properties and behaviors that the objects created from the class will have.
// For example, consider a class called "Car". The Car class might have properties like "Make", "Model", and "Year", and methods like "StartEngine()" and "StopEngine()".
// To use the Car class, you need to create an instance of it, which is called an object. You can create an instance of the Car class like this:
// Car myCar = new Car();
// By instantiating the Car class, you can create a specific car object (myCar) that has its own state (values for Make, Model, Year) 
// and can perform actions (StartEngine, StopEngine). 



//$ Car class with a constructor:
// public class Car
// {
//    public string Color;

//    public Car(string color)
//    {
//       this.Color = color;
//    }
// } 

// public class Car
// {
//    public string Color;
// }

// Equivalent Node JS:

// class Car {
//   constructor(color){
//      this.color = color
//   }
// }

// # Difference between class with constructor and class without constructor
// In C#, every class has a constructor, even if you do not write one explicitly. The primary difference lies in whether you use the compiler-generated default constructor or define a custom constructor to control object initialization


//$ Class Without Explicit Constructor
// When you omit a constructor, C# provides an empty, parameterless one behind the scenes. It allocates memory and sets fields to their default language types.

// public class User
// {
//     public string Name; // Defaults to null
//     public int Age;     // Defaults to 0
// }

// // Instantiation:
// User user = new User(); 
// user.Name = "Alice"; // Set manually after creation
// user.Age = 30;


//$ Class With Custom Constructor
// Writing your own constructor stops the compiler from generating the automatic default one. This forces developers to supply specific arguments right at the moment of creation 

// public class User
// {
//     public string Name { get; } // Read-only property
//     public int Age { get; }    // Read-only property

//     // Custom parameterized constructor
//     public User(string name, int age)
//     {
//         Name = name;
//         Age = age;
//     }
// }

// // Instantiation:
// // User user = new User(); // <-- This line would now throw a compiler error!
// User user = new User("Alice", 30); // Values are locked in immediately

//$ Can we instantiate a class which constructor is expecting parameters without passing any parameters?
// No, you cannot instantiate a class that has a constructor expecting parameters without providing those parameters. If you try to do so, the C# compiler will throw an error because it cannot find a matching constructor that takes no arguments.

//$ Without an explicit Constructor but with parameters:
// public class Product(string name, decimal price = 9.99m)
// {
//     public string Name { get; set; } = name;
//     public decimal Price { get; set; } = price;
// }

// // Usage:
// var item1 = new Product("Book");         // Price defaults to 9.99m
// var item2 = new Product("Laptop", 999m); // Price set to 999m


//$ Multiple constructors but with different parameters: (Constructor overloading):
// Each constructor must have the same name as the class, but a unique parameter list (different number of parameters, different data types, or a different order of types):
// csharp
// public class Employee
// {
//     public string Name { get; set; }
//     public int Age { get; set; }
//     public string Department { get; set; }

//     // 1. Parameterless constructor (sets default values)
//     public Employee()
//     {
//         Name = "Unknown";
//         Age = 18;
//         Department = "General";
//     }

//     // 2. Constructor with 1 parameter
//     public Employee(string name)
//     {
//         Name = name;
//         Age = 18;
//         Department = "General";
//     }

//     // 3. Constructor with 3 parameters
//     public Employee(string name, int age, string department)
//     {
//         Name = name;
//         Age = age;
//         Department = department;
//     }

// But, each constructor must handle all three properties. 
// }

//# how does class work? when someone calls a method which changes teh value of a property, does it stay changed forever? or it is for just that cycle.
// Yes, the value stays changed for the entire lifetime of that specific object, until you overwrite it again or the program ends (and the object is cleared from memory). It does not reset after the method finishes running.


//$ Here is how a class and its objects work under the hood in C#:

// 1. Blueprint vs. Real Object in Memory

// • The Class (Employee) is just a blueprint. It defines what properties (Name, Age) and methods (UpdateDetails) exist, but it doesn't hold data itself.
// • The Object (new Employee()) is a real instance built from that blueprint. When you use new, C# reserves a dedicated block of RAM (called the Heap) to store that specific object's data.

// 2. What Happens When You Call a Method?

// When you create an object and call a method on it, that method directly modifies the data stored inside that object's memory block:
// csharp
// // 1. Allocates memory for emp1. Name is "Unknown".
// Employee emp1 = new Employee(); 

// // 2. Method runs, overwrites Name in emp1's memory to "Karthik", and finishes.
// emp1.UpdateDetails("Karthik", 32, "Finance"); 

// // 3. Later in your code, the change is still there:
// Console.WriteLine(emp1.Name); // Outputs: Karthik
// Use code with caution.

// 3. Each Object Has Its Own Separate Memory

// Changing a property on one object does not affect any other object created from the same class, nor does it change the class blueprint for future objects:
// csharp
// Employee emp1 = new Employee();
// Employee emp2 = new Employee();

// emp1.UpdateDetails("Karthik", 32, "Finance");

// Console.WriteLine(emp1.Name); // Outputs: Karthik
// Console.WriteLine(emp2.Name); // Outputs: Unknown (untouched)
// Use code with caution.

//$ When Does the Value Reset or Disappear?

// The changed value only goes away when:
// 1. You change it again (e.g., emp1.Name = "Rohan";).
// 2. You create a brand-new object (e.g., emp1 = new Employee(); creates a fresh object in memory and drops the old one).
// 3. The object goes out of scope / program closes: Once no variable is pointing to emp1 anymore (for example, when a web request finishes or the app closes), C#'s Garbage Collector wipes that memory clean.

//$ So, when an object is created using a class whcih had fields, properties, methods and such memebers, the object is to have those memebers too and basically object to store values in those memebers.
//Yes, you have nailed it. An object is essentially a container created from the class blueprint that holds its own personal set of values for those fields and properties, and lets you run those methods on its own data.

// To make the mental model 100% accurate under the hood, here is how C# splits those members up when an object is created:

// Fields & Properties	Store the object's data / state (e.g., "Karthik", 32)	Yes — every object gets its own separate memory space for values.
// Methods	Define actions / behavior (e.g., UpdateDetails())	No — stored once for the class, and operates on whichever object called it.




//# Modifiers:
// private --> Only within the same class or struct.
// private protected --> Same class, or derived classes only inside the same assembly.
// protected --> Same class, or any derived class (even in other assemblies).
// internal --> Anywhere within the same compiled assembly (project).
// protected internal --> Same assembly, plus any derived class regardless of assembly location.
// public --> Completely unrestricted across all classes and assemblies.
// readonly --> Can only be assigned in the declaration or in the constructor of the class. It cannot be modified elsewhere.
// static --> Belongs to the type itself rather than to a specific object. It can be accessed without creating an instance of the class.
// const --> A compile-time constant that cannot be changed after it is declared. 
// It must be initialized at the time of declaration and cannot be modified later. It is implicitly static, 
// meaning it belongs to the type rather than an instance of the type.

//# Example of Modifiers in C#:
// public class ExampleClass
// {
//     public string PublicProperty { get; set; } // Can be accessed from anywhere
//     private string PrivateProperty { get; set; } // Can only be accessed within this class
//     protected string ProtectedProperty { get; set; } // Can be accessed within this class and derived classes
//     internal string InternalProperty { get; set; } // Can be accessed within the same assembly
//     protected internal string ProtectedInternalProperty { get; set; } // Can be accessed within the same assembly and derived classes
//     readonly string ReadonlyProperty = "This is a readonly property"; // Can only be assigned in the declaration or constructor
//     static string StaticProperty = "This is a static property"; // Belongs to the type itself, not an instance
//     const string ConstProperty = "This is a constant property"; // A compile-time constant that cannot be changed

//     public void PublicMethod() { /* ... */ } // Can be called from anywhere
//     private void PrivateMethod() { /* ... */ } // Can only be called within this class
//     protected void ProtectedMethod() { /* ... */ } // Can be called within this class and derived classes
//     internal void InternalMethod() { /* ... */ } // Can be called within the same assembly  - assembly means compiled project, the class which is compiled into a dll or exe file
//     protected internal void ProtectedInternalMethod() { /* ... */ } // Can be called within the same assembly and derived classes
// }


//# How public methods can be accessed from other classes?
// Example:
// public class ExampleClass
// {
//     public void PublicMethod() { /* ... */ } // Can be called from anywhere
// }

// public class AnotherClass
// {
//     public void CallPublicMethod()
//     {
//         ExampleClass example = new ExampleClass();
//         example.PublicMethod(); // Can be called from anywhere
//     }
// }  

//# If the method does not have the static keyword, it belongs to an object, not the class itself. You must create an instance (object) of that class before calling the method

//#Note: In C#, a static class cannot be inherited and cannot be instantiated

//# If we don't want to instantiate a class to call its method, we can make the method static.
// Example:
// public class ExampleClass
// {
//     public static void StaticMethod() { /* ... */ } // Can be called without instantiating the class
// }

// public class AnotherClass
// {
//     public void CallStaticMethod()
//     {
//         ExampleClass.StaticMethod(); // Can be called without instantiating the class
//     }
// }

//# A non-static class can still contain static methods. If the method is marked as static, it belongs to the class itself. You do not need to create an object; you can call it like this:
// ClassName.MethodName();

//# A static class's methods automatically belong to the class itself. You cannot create an instance of a static class, so you must call its methods directly using the class name.

//# Quick Rules to Remember
// Instance Methods: Require new ClassName().methodName().
// Static Methods: Require ClassName.methodName().
// Access Modifiers: Ensure the method is marked as public or has the appropriate visibility so the other class can see it

// To access a method of another static class, you must call the method using the class name directly, rather than creating an object instance. Because static classes cannot be instantiated, their methods belong directly to the class blueprint itself.The standard syntax across most object-oriented programming languages is:textClassName.MethodName(arguments);

// To access a method belonging to a static class (or a static method within a regular class), you must call it directly using the class name. You do not—and cannot—create an instance of that class using the new keyword

// The other static class
// public static class Calculator 
// {
//     public static int Add(int a, int b) => a + b;
// }

// // Accessing it from a separate class
// public class Program 
// {
//     public static void Main() 
//     {
//         // Direct call using the class name
//         int result = Calculator.Add(5, 10); 
//     }
// }

//Note: When a class is made static, it means that the class cannot be instantiated and can only contain static members (methods, properties, fields, etc.).

//# String must be a static method to be called without instantiation then how are we able to create string using string str = new String()?
// You cannot call a regular instance method on a class without making an object first. However, string in C# is special. new string(...) works because it calls a constructor, which is a special creation method, not a normal method.Why new string(...) works
// A constructor is a special method used to build a new object.




//# How are we able to call IsNullOrEmpty() method without instantiation of string class?
// You can call string.IsNullOrEmpty() without instantiating a string object because it is a static method.

//$ How It Works
// Static Keyword: In C#, the IsNullOrEmpty method is defined with the static keyword inside the String class.Class-Level Belonging: Static methods belong to the class itself, not to any specific instance of the class.No Instance Needed: You call static methods by using the class name directly (e.g., string.IsNullOrEmpty(...)) instead of a variable name.
//Code Example
// csharp
// You do not need to create an object like this:
// string str = new string(); 

// Instead, you call it directly on the class:
// bool isEmpty = string.IsNullOrEmpty(""); 

//$ Why is "string" not written as "String" when calling "IsNullOrEmpty"?
// In c#, string is an alias for the System,String.Class, so both string.IsNullOrEmpty() and String.IsNullOrEmpty() are valid. The lowercase "string" is a C# keyword that maps to the .NET String class, while "String" refers to the actual class name in the System namespace. Both work the same way, but using "string" is more idiomatic in C# code.

//$ Does this logic apply to other date types like int, bool or etc ?
// Yes, the same logic applies to other primitive types in C#. For example, int is an alias for System.Int32, bool is an alias for System.Boolean, and so on. You can use either the lowercase keyword (int, bool) or the corresponding .NET class name (Int32, Boolean) interchangeably. However, using the lowercase keywords is more common and idiomatic in C# code.


//# We make a class static primarily to create a blueprint that cannot be instantiated or inherited, acting strictly as a stateless container for shared data and utility behaviors.
// By declaring a class as static, you signal to the compiler and other developers that the class contains only global, reusable functionality that operates independently of any object state.

//# What does stateless container mean? what does stateless mean in this context?
// Stateless means that the class does not maintain any internal state or instance-specific data. In other words, it does not have instance variables that can change over time or differ between objects because there are no objects of a static class. All its members (methods, properties, fields) are static and shared across the entire application.

//$ Key Reasons to Use a Static Class:

// Enforce Design Constraints: It acts as a safety guard. The compiler actively prevents developers from accidentally instantiating the class using the new keyword or adding instance-level variables.

// Grouping Utility Methods: It cleanly bundles global "pure functions" (helper methods) that only operate on their input parameters, like the Microsoft Learn documented .NET Math class (Math.Max(), Math.Round()).

// Enable Extension Methods: In languages like C#, extension methods (which add new capabilities to existing types) must be defined inside a top-level static class.

// Prevent Architectural Overhead: Because there are no objects to track, the application domain loads the class once into memory for its entire lifecycle, removing the overhead of creating and destroying temporary objects.

// Namespace Organization: It provides a clean, localized namespace for constants or configuration flags that belong to a single domain (e.g., AppConfig.Version), preventing global scope pollution.


//# Core Technical Characteristics
// Feature
// Static Class Behavior
// Instantiation- Strictly forbidden; cannot use the new operator.
// Inheritance- Implicitly sealed; it cannot be inherited or act as a base class.
// Allowed Members - Can only contain static methods, static fields, static properties, and a single static constructor.Memory Allocation - Stored in a specialized global memory space for the lifetime of the application runtime.



//# In C#, a static class cannot be instantiated or inherited because it is designed strictly as a stateless container for utility methods and constants. The C# compiler enforces these constraints at compile time to ensure global availability and memory efficiency

//$ Why It Cannot Be Instantiated:
// No instance members: A static class can only contain static fields, methods, properties, and events. Because there is no instance state to track or manage, creating an object of the class serves no purpose.

// No instance constructors: You cannot use the new keyword because the compiler prevents the class from having an instance constructor. It can only have a single static constructor to initialize global data.

// Syntax Error: Attempting var obj = new MyStaticClass(); will throw a compiler error.


//$ Why It Cannot Be Inherited:
// Implicitly sealed: The compiler automatically marks every static class as sealed behind the scenes. In C#, a sealed class completely blocks object-oriented inheritance.

// Cannot act as a base or derived class: A static class cannot inherit from any other class except System.Object, nor can any other class use it as a base class.

//$ Example:

// Declaring a static class
// public static class Calculator
// {
//     // All members must be marked 'static'
//     public static double Pi = 3.14159;

//     public static int Add(int a, int b)
//     {
//         return a + b;
//     }
// }

// public class Program
// {
//     public static void Main()
//     {
//         // Correct Usage: Access directly via the class name
//         int sum = Calculator.Add(5, 10); 

//         // COMPILER ERROR: Cannot create an instance of the static class
//         // Calculator calc = new Calculator(); 
//     }
// }

// COMPILER ERROR: Cannot derive from static class 'Calculator'
// public class AdvancedCalculator : Calculator { } 




//? Interfaces?
//MARK: Interfaces
// Interfaces are contracts that define a set of methods and properties that a class must implement.
// Use case: Interfaces are used to achieve abstraction and multiple inheritance in C#. They allow you to define a contract that classes can implement, 
// ensuring that they provide specific functionality.

// Classes themselves are a blueprint for creating objects, while interfaces are a way to define a set of behaviors that classes can promise to implement.

// For example, you might have an interface called "IVehicle" that defines methods like "Start()" and "Stop()". 
// Any class that implements the IVehicle interface must provide an implementation for these methods, allowing you to work with 
// different types of vehicles (e.g., Car, Bike) through a common interface.  

//Note:  In C#, classes do not technically "inherit" from an interface; instead, they implement it. An interface acts as a strict contract containing method and property declarations without bodies. Any class signing this contract must provide the concrete code for those members

//$ Interfaces can be seen as a set of guidelines or rules that a class agrees to follow. When a class implements an interface, it is promising to provide specific functionality defined by that interface. This allows for polymorphism, where different classes can be treated uniformly based on the shared interface they implement.

// Interfaces are particularly useful in scenarios where you want to define a common set of behaviors for unrelated classes. For example, you might have an interface called "IDrawable" that defines a method "Draw()". Both a "Circle" class and a "Rectangle" class can implement this interface, allowing you to treat them uniformly when drawing shapes, even though they are unrelated in terms of their class hierarchy.

//$ Why do classes need to implement interfaces, when Classes on their own can work without interfaces?
// Classes can indeed function without interfaces, but interfaces provide a way to enforce a contract that multiple classes can adhere to. This is particularly useful for achieving polymorphism, where different classes can be treated uniformly based on the shared interface they implement. Interfaces allow for more flexible and maintainable code, as they enable you to define common behaviors without dictating how those behaviors should be implemented. This promotes loose coupling and makes it easier to swap out implementations or extend functionality in the future.

//$ How is this used in .Net framework?
//
// Core Ways Interfaces Are Used in .NET
// • Loose Coupling & Dependency Injection (DI). Instead of tying a class directly to a specific implementation, you pass an interface into its constructor. This lets you swap out implementations (e.g., switching from a SQL database to a NoSQL database or a mock object for unit testing) without rewriting the class that uses it.
// • Achieving Multiple Inheritance of Behavior. C# classes can only inherit from one base class, but they can implement multiple interfaces separated by commas (e.g., class Document : IPrintable, ISaveable).
// • Polymorphism Across Unrelated Types. Different classes that don't share a parent class can still be grouped and treated identically if they implement the same interface. For example, a List<IDisposable> can hold both a file stream and a database connection, allowing you to call .Dispose() on all of them in a single loop.
// • Built-in .NET Framework Capabilities. .NET relies heavily on standard interfaces to power core language features:
// 	• IEnumerable<T>: Allows an object to be iterated over in a foreach loop and queried with LINQ.
// 	• IDisposable: Enables deterministic cleanup of unmanaged resources using the using statement.
// 	• IComparable<T>: Defines how objects are sorted in collections.
// 	• IConfiguration / ILogger: Standardizes application settings and logging across .NET libraries.


// 1. Define the contract (conventionally starts with 'I')
// public interface INotifier
// {
//     void Send(string message);
// }

// // 2. Implement the contract in different classes
// public class EmailNotifier : INotifier
// {
//     public void Send(string message) => Console.WriteLine($"Email: {message}");
// }

// public class SmsNotifier : INotifier
// {
//     public void Send(string message) => Console.WriteLine($"SMS: {message}");
// }

// // 3. Depend on the interface, not the concrete class
// public class AlertService
// {
//     private readonly INotifier _notifier;

//     public AlertService(INotifier notifier)

// You can assign a class object to an interface variable because an "is-a" relationship is created the moment the class implements the interface.
// When you write public class EmailNotifier : INotifier, you are telling the C# compiler: "Every EmailNotifier is a valid INotifier." Because of that guarantee, C# treats the assignment as completely safe and does it automatically.

//     {
//         _notifier = notifier;
//     }

//     public void TriggerAlert() => _notifier.Send("System threshold reached!");
// }

//$ Line-by-Line Breakdown

// 1. private readonly INotifier _notifier;
// 	• What it does: Declares a private field to store the notification tool inside the class.
// 	• Why INotifier? Because its type is the interface (INotifier) rather than a specific class (EmailNotifier), this variable can hold any object that implements INotifier.
// 	• Why readonly? It ensures the _notifier reference can only be set once (when the AlertService is created) and cannot be accidentally overwritten later.
// 2. public AlertService(INotifier notifier)
// 	• What it does: This is the constructor. When you create a new AlertService, you are forced to hand it an INotifier object.
// 	• _notifier = notifier; saves that passed-in object into the private field so the rest of the class can use it later.
// 3. public void TriggerAlert() => _notifier.Send("System threshold reached!");
// 	• What it does: This is a shorthand (expression-bodied) method. When TriggerAlert() is called, it calls .Send(...) on whatever object is currently stored in _notifier.
// 	• Polymorphism in action: AlertService doesn't know if _notifier is sending an email, an SMS, or a Slack message. It just trusts the INotifier contract that a .Send() method exists.



//# Interface examples:
// 1. Simple Single Interface Implementation : This foundational example shows how unrelated classes (a Car and a Phone) can both fulfill a contract requiring battery status checks.
// using System;

// // 1. Define the interface contract
// public interface IBatteryCharged
// {
//     // Interface members are public by default and cannot contain fields
//     int GetBatteryPercentage();
//     void Charge();
// }

// // 2. Class implementing the interface
// public class Smartphone : IBatteryCharged
// {
//     private int _batteryLevel = 50;

//     public int GetBatteryPercentage()
//     {
//         return _batteryLevel;
//     }

//     public void Charge()
//     {
//         _batteryLevel = 100;
//         Console.WriteLine("Smartphone fully charged.");
//     }
// }

// // 3. Unrelated class implementing the same interface
// public class ElectricCar : IBatteryCharged
// {
//     private int _chargeLevel = 20;

//     public int GetBatteryPercentage()
//     {
//         return _chargeLevel;
//     }

//     public void Charge()
//     {
//         _chargeLevel = 100;
//         Console.WriteLine("Tesla Supercharger connected. Car fully charged.");
//     }
// }


// 2. Multiple Interface Implementation: Because C# does not support multiple inheritance with normal classes, interfaces are used to assign multiple independent behaviors to a single class.csharp using System;

// public interface IPrintable
// {
//     void Print();
// }

// public interface IScannable
// {
//     void Scan();
// }

// // The class implements both contracts, separated by a comma

// public class AllInOnePrinter : IPrintable, IScannable
// {
//     public void Print()
//     {
//         Console.WriteLine("Printing document copy...");
//     }

//     public void Scan()
//     {
//         Console.WriteLine("Scanning document to PDF format...");
//     }
// }


// 3. Explicit Interface Implementation (Resolving Conflicts)When a class implements two interfaces that share a method with the exact same name and signature, you use explicit implementation to prevent compiler ambiguity.csharpusing System;

// public interface ILeftTurn
// {
//     void Signal();
// }

// public interface IRightTurn
// {
//     void Signal();
// }

// public class AutonomousVehicle : ILeftTurn, IRightTurn
// {
//     // Explicit implementation: Prefix the method name with the Interface name
//     // Note: Access modifiers like 'public' are omitted here
//     void ILeftTurn.Signal()
//     {
//         Console.WriteLine("Blinking left amber light.");
//     }

//     void IRightTurn.Signal()
//     {
//         Console.WriteLine("Blinking right amber light.");
//     }
// }

//# // How to call explicit interfaces in your code:
// class Program
// {
//     static void Main()
//     {
//         AutonomousVehicle car = new AutonomousVehicle();

//         // Direct call fails because the methods are bound explicitly to the interfaces.
//         // You must cast the object to the specific interface type first:
//         ILeftTurn leftSide = (ILeftTurn)car;

//       Why was the cast necessary? Because the Signal() methods are explicitly implemented, they are not accessible through the AutonomousVehicle type directly. By casting to ILeftTurn, you tell the compiler which version of Signal() you want to invoke.

// This wouldn't have been the case if these interfaces had different method names or if the class had provided a public implementation of Signal() that internally called the interface methods. In that case, you could call car.Signal() directly without casting.


//         leftSide.Signal(); // Outputs: Blinking left amber light.

//         IRightTurn rightSide = (IRightTurn)car;
//         rightSide.Signal(); // Outputs: Blinking right amber light.
//     }
// }

//$ Why the Direct Call Fails

// Suppose both ILeftTurn and IRightTurn define a void Signal() method, and AutonomousVehicle implements them explicitly:
// csharp
// public class AutonomousVehicle : ILeftTurn, IRightTurn
// {
//     // Notice there is NO 'public' keyword here
//     void ILeftTurn.Signal() => Console.WriteLine("Blinking left amber light.");
//     void IRightTurn.Signal() => Console.WriteLine("Blinking right amber light.");
// }
// Use code with caution.
// Because there is no single public void Signal() on AutonomousVehicle, calling car.Signal() causes a compiler error—C# doesn't know which Signal() you mean, and explicit methods are hidden from the class's public API.

// 2. How Casting Solves It

// To access those hidden methods, you have to view the car object through the "lens" of a specific interface:
// • ILeftTurn leftSide = (ILeftTurn)car; — You aren't creating a new object; you are creating a reference variable (leftSide) of type ILeftTurn that points to the exact same car object in memory.
// • leftSide.Signal(); — Now that the compiler knows you are treating the object strictly as an ILeftTurn, it routes the call to ILeftTurn.Signal().
// • The same happens when you cast to IRightTurn—it routes the call to IRightTurn.Signal().

// 3. Cleaner Ways to Write It

// You don't always need to declare separate variables if you're only calling the method once. You can cast inline:
// csharp
// ((ILeftTurn)car).Signal();
// ((IRightTurn)car).Signal();


//# Examples of class inheriting any predefined interface in c#

// Yes, a class in C# can inherit a predefined interface by using a colon after the class name, followed by the interface name. The class must then provide code for every method and property listed inside that interface.

// Common Predefined Interfaces:
// IComparable - Compares two objects to sort them properly.
// IDisposable - Cleans up system resources or files when done.
// IEnumerable - Allows a collection of items to be looped through with a foreach statement.
// IEquatable - Checks if two objects are equal by value

//#// A class inheriting the predefined IDisposable interface
// using System;

// // A class inheriting the predefined IDisposable interface
// public class FileHandler : IDisposable
// {
//     public void Dispose()
//     {
//         // Put cleanup code here
//         Console.WriteLine("Resources cleaned up.");
//     }
// }

//# To use IEnumerable in C#, you implement its GetEnumerator() method, which allows your custom class to be looped through using a foreach loop.Here is a complete, runnable example using the generic version (IEnumerable<T>), which is the standard choice in modern C#.csharpusing System;
// using System.Collections;
// using System.Collections.Generic;

// // A custom collection class that implements IEnumerable
// public class ProductList : IEnumerable<string>
// {
//     private string[] _products = { "Laptop", "Smartphone", "Tablet" };

//     // Required by IEnumerable<T>
//     public IEnumerator<string> GetEnumerator()
//     {
//         foreach (string product in _products)
//         {
//             yield return product; // Hands over items one by one
//         }
//     }

//     // Required by older, non-generic IEnumerable (boiler-plate code)
//     IEnumerator IEnumerable.GetEnumerator()
//     {
//         return GetEnumerator();
//     }
// }

// class Program
// {
//     static void Main()
//     {
//         ProductList storeItems = new ProductList();

//         // Because ProductList is IEnumerable, we can use foreach
//         foreach (string item in storeItems)
//         {
//             Console.WriteLine(item);
//         }
//     }
// }

//# Can classes implement multiple interfaces?
// Yes, in C#, a class can implement multiple interfaces. This allows a class to inherit behavior from multiple sources, which is a way to achieve multiple inheritance in C#.
// For example, you could have an interface called "IDrivable" with a method "  Drive()", and another interface called "IFlyable" with a method "Fly()".
// A class called "FlyingCar" could implement both interfaces, providing implementations for both the Drive() and 
// Fly() methods, allowing it to be used as both a drivable and flyable vehicle.  

// While a class can implement multiple interfaces, it can only inherit from one base class. Class can inherit from an 
// interface and a base class at the same time, but it cannot inherit from multiple classes. This is because C# does not support multiple inheritance of 
// classes to avoid ambiguity and complexity that can arise from it. However, by implementing multiple interfaces, 
// a class can still achieve a form of multiple inheritance by providing implementations for the methods defined in those interfaces. 


// What is ITaskService?
// It is an interface.

// Example:
// public interface ITaskService
// {
//     Task<List<Task>> GetTasks();
// }

// public class TaskService : ITaskService
// {
//     public Task<List<Task>> GetTasks() // must be "GetTasks" and not "GetTask" because the interface defines it as "GetTasks"
//     {
//         // must return Task<List<Task>>
//         return Task.FromResult(new List<Task>());
//     }
// }

// Interface → ITaskService
// Implementation → TaskService

//# What does implementation mean?
// Implementation refers to the actual code that defines how a method or property behaves when it is called. In the context of interfaces, implementation means providing the specific details of how each method defined in the interface should be executed.

//# Will the derived class have to implement all methods of the interface?
// Yes — implementing an interface means implementing every member it declares. A class can't compile if it's missing even one.

// public interface ITaskService
// {
//     Task<List<Task>> GetTasks();
//     Task<Task> GetTaskById(int id);
//     Task AddTask(Task task);
// }

// public class TaskService : ITaskService
// {
//     public Task<List<Task>> GetTasks() { ... }
//     public Task<Task> GetTaskById(int id) { ... }
//     // missing AddTask → compiler error:
//     // "'TaskService' does not implement interface member 'ITaskService.AddTask(Task)'"
// }

//Note: A few exceptions/nuances worth knowing:

//# Abstract classes are exempt. An abstract class can implement some members and leave the rest abstract, deferring full implementation to whatever concrete class derives from it.

//# An abstract class in C# is a restricted base class declared with the abstract keyword that cannot be instantiated directly. Instead, it serves as a shared blueprint for derived classes, allowing you to combine fully implemented common code with incomplete methods or properties that child classes are forced to define.

// Key Characteristics

// • No direct instantiation. You cannot create an object from an abstract class using the new keyword; attempting to do so causes a compile-time error.
// • Mixed members. It can contain both abstract members (methods, properties, indexers, or events with no body) and concrete members (regular methods, fields, properties, and constructors with full implementations).
// • Mandatory overriding. Any non-abstract class that inherits from an abstract class must implement all of its abstract members using the override keyword.
// • Single inheritance. A C# class can inherit from only one abstract class at a time.
// • Cannot be sealed. An abstract class cannot be marked as sealed, because sealed prevents inheritance while abstract requires it.

// Code Example

// In this example, Animal defines shared behavior (Sleep) alongside a required behavior (MakeSound) that each specific animal must implement differently:
// csharp
// using System;

// // Abstract base class
// public abstract class Animal
// {
//     // Abstract method: no body, must be overridden by derived classes
//     public abstract void MakeSound();

//     // Regular method: shared implementation inherited by all derived classes
//     public void Sleep()
//     {
//         Console.WriteLine("Zzz...");
//     }
// }

// // Derived class
// public class Dog : Animal
// {
//     public override void MakeSound()
//     {
//         Console.WriteLine("Bark!");
//     }
// }

// class Program
// {
//     static void Main()
//     {
//         // Animal myAnimal = new Animal(); // Compile-time error!

//         Animal myDog = new Dog(); // Valid
//            or
//         Dog myDog = new Dog(); // Also valid
//         myDog.MakeSound(); // Outputs: Bark!
//         myDog.Sleep();     // Outputs: Zzz...
//     }
// }
// Use code with caution.

//# Abstract Class vs. Interface

// While both achieve abstraction in C#, they serve slightly different design needs. For further reading on official syntax rules, see the Microsoft Learn C# documentation.

// Feature	                         Abstract Class	                                     Interface
// Method Implementations	: Can have both abstract and concrete methods	    || Primarily declares signatures (though C# 8+ allows default implementations)

// Fields & Constructors :	Can contain fields, state, and constructors	   || Cannot contain instance fields or constructors
// Inheritance:	A class can inherit from only one base class	 || A class can implement multiple interfaces
// Best Used For	Closely related classes sharing common code ("is-a" relationship)	|| Unrelated classes sharing a capability ("can-do" contract)


//# Part 1: Abstract Classes vs. Interfaces (and Default Methods)

// • Your Insight: Abstract classes let derived classes inherit shared implementations of some methods while forcing them to implement the remaining abstract methods themselves—avoiding code duplication.
// • Your Question: Since C# 8+ interfaces can also have method bodies, why not implement the whole method there? Will the class still have to implement it?
// • Clarification:
// 	• No, the implementing class does not have to override a default interface method—it inherits it automatically (though calling that default method requires referencing the object through the interface type).
// 	• Why Abstract Classes are still essential: Interfaces cannot hold instance fields (state), constructors, or protected members. Abstract classes are still required whenever shared methods need to store, modify, or initialize data across related classes.

// Code Example: Default Interface Method

// csharp
// public interface ILogger
// {
//     // Has a body: implementing classes do NOT have to write this
//     void Log(string message) => Console.WriteLine($"Default: {message}");

//     // No body: implementing classes MUST write this
//     void Save();
// }

// public class FileLogger : ILogger
// {
//     public void Save() => Console.WriteLine("Saved to file.");
// }

// // Usage:
// ILogger logger = new FileLogger();
// logger.Log("Hello"); // Uses the interface's default implementation
// Use code with caution.

// Part 2: Constructor Initialization vs. Constructor Injection

// • Your Question: When we create an object, pass arguments to its constructor, and assign them internally—is that always called Constructor Injection?
// • Clarification: Mechanically, the C# syntax is identical, but developers distinguish them by what is passed:
// 	• Constructor Initialization: Passing raw data/state that defines what the object is (e.g., string name).
// 	• Constructor Injection: Passing services/dependencies (tools that perform actions, like IEmailSender) from the outside instead of hardcoding new GmailSender() inside the class.

// Code Example: Constructor Injection

// csharp
// public class OrderProcessor
// {
//     private readonly IEmailSender _emailSender;

//     // Constructor Injection: passing a service from the outside
//     public OrderProcessor(IEmailSender emailSender)
//     {
//         _emailSender = emailSender;
//     }
// }
// Use code with caution.

// Part 3: Typing Fields to an Interface vs. a Concrete Class

// • Your Questions:
// 	1. Is _emailSender typed as IEmailSender while holding an EmailSender object at runtime? -> Yes (Polymorphism). The interface acts like a uniform/plug shape, while the concrete class is the actual worker/device underneath.
// 	2. If we typed _emailSender to EmailSender instead, would we get access to all methods of that class? -> Yes, you gain access to extra class-specific methods, but you lose flexibility.
// 	3. Can multiple classes implement one interface and be swapped into that interface-typed field? -> Yes, just like different USB devices plugging into the same USB port.

// Code Example: Why Interface Typing Gives Flexibility

// csharp
// // 1. Typing to the CONCRETE CLASS (Rigid - Locked in)
// public class RigidOrderProcessor
// {
//     private readonly EmailSender _emailSender;
//     public RigidOrderProcessor(EmailSender emailSender) => _emailSender = emailSender;
// }
// // new RigidOrderProcessor(new EmailSender());     -> Works
// // new RigidOrderProcessor(new FakeEmailSender()); -> COMPILER ERROR!

// // 2. Typing to the INTERFACE (Flexible - Swappable)
// public class FlexibleOrderProcessor
// {
//     private readonly IEmailSender _emailSender;
//     public FlexibleOrderProcessor(IEmailSender emailSender) => _emailSender = emailSender;
// }
// // new FlexibleOrderProcessor(new EmailSender());     -> Works!
// // new FlexibleOrderProcessor(new SendGridSender());  -> Works!
// // new FlexibleOrderProcessor(new FakeEmailSender()); -> Works (great for testing)!


//# what does partial keyword mean in c#?
// In C#, the partial keyword allows you to split the definition of a class, struct, interface, or method across multiple physical files. When your application is compiled, the C# compiler gathers all these scattered pieces and merges them into a single, cohesive type.💡 

//# Why Use the partial Keyword?
// The partial modifier exists primarily to solve two real-world development challenges: 
// Separation of Auto-Generated Code: Code-generation tools (like the Windows Forms Designer or Entity Framework) can output UI layouts or database models into one file. You can then write your custom business logic in a completely separate file. When the tool regenerates its file, your manual code is never overwritten.

// Large Codebases & Collaboration: It allows multiple developers to work on different aspects of the same massive class simultaneously without triggering file conflicts in source control.📂 

//# How Partial Classes Work?
//  (Example)Instead of cramming everything into one file, you mark the class with partial in both files:

// File 1: Employee_Authentication.cs

// csharp

// namespace Company.Project

// {
//     public partial class Employee
//     {
//         public string Username { get; set; }

//         public void Login() 
//         {
//             // Login logic here
//         }
//     }
// }

// File 2: Employee_Payroll.cs
// csharp

// namespace Company.Project
// {
//     public partial class Employee
//     {
//         public decimal Salary { get; set; }

//         public void ProcessPayment() 
//         {
//             // Payroll logic here
//         }
//     }
// }

// The Compiled Result:The compiler treats this as a single Employee class containing Username, Salary, Login(), and ProcessPayment().

//$ What if there are duplicated fields or methods? 
// The compiler will throw an error as it can not determine which one to use.


//# ⚠️ Strict Rules for Partial Types
// For the compiler to successfully merge your partial items, they must follow these strict requirements:Same Namespace & Assembly: Every partial part must share the exact same namespace and reside within the same compiled module or project assembly.Matching Modifiers: Access levels (such as public, private, or internal) must match exactly across all parts.Inheritance Merging: If one part inherits an interface, the entire combined class implements it. If one part declares a base class, all parts inherit that base class.Abstract/Sealed Cascade: If you mark a single part as abstract or sealed, the final merged class becomes abstract or sealed automatically.

//# ⚙️ What is a Partial Method?
// The partial keyword can also be applied to methods. This is heavily utilized by code generators to create optional lifecycle hooks:The Signature: A tool declares a method signature in the auto-generated file.The Option: You can optionally implement that method in your custom file to run code when that event happens.The Compilation Magic: If you choose not to implement the partial method, the compiler completely erases the signature and all calls to it. This means zero performance penalty at runtime.csharp

// Inside the auto-generated file:

// partial void OnNameChanged(); 

// // Inside your custom file (Optional):
// partial void OnNameChanged()
// {
//     Console.WriteLine("Name changed!");
// }


// public abstract class TaskServiceBase : ITaskService
// {
//     public abstract Task<List<Task>> GetTasks();
//     public Task<Task> GetTaskById(int id) => ...; // implemented here
//     public abstract Task AddTask(Task task);
// }
// Default interface members (C# 8+). An interface can provide a body itself; implementers then only need to override it if they want different behavior.


// public interface ITaskService
// {
//     Task<List<Task>> GetTasks();
//     Task LogAccess() => Task.CompletedTask; // has a default body
// }
// Here TaskService only has to implement GetTasks().

// Explicit interface implementation still counts. Writing Task<List<Task>> ITaskService.GetTasks() satisfies the requirement — it's just only callable through an ITaskService reference, not directly off the class.

// So for a plain, non-abstract class with a plain interface (no default bodies), the rule is strict: implement all of it, or it won't compile.

// But, an abstract class can implement some of the interface and leave the rest for derived classes to implement. And default interface methods allow you to provide a body in the interface itself, so implementers don't have to write it unless they want to change it.

//$  This is how it goes:
// A normal class must implement all the methods of the interface.
// An abstract class can implement some of the methods of the interfce and leave the rest of derived classes to implement.
// A normal class deriving from an abstract class must implement all the methods of the interface that were not implemented in the abstract class as ultimately the object created off the normal class has access to class's methods and the abstract class's methods too. As whole the class has implemented all the methods of the interface.

// So, the main reason we need abstract classes are that abstract methods can create some methods of the interface which derived classes can share and they can implement rest of the methods themselves. If not abstract classes, the class would have had to implement all the methods of the interfaces.

//# Another example:

// public IEnumerable<string> Get()
// {
//     return new[] { "Hot", "Cold", "Rainy" };
//     return new List<string> { "Hot", "Cold", "Rainy" };
//     return new HashSet<string> { "Hot", "Cold", "Rainy" };
//     return new Collection<string> { "Hot", "Cold", "Rainy" };
//     return new string[] { "Hot", "Cold", "Rainy" };

//     return a dictionary
//     return new Dictionary<string, string>
//     {
//         { "Weather1", "Hot" },
//         { "Weather2", "Cold" },
//         { "Weather3", "Rainy" }
//     };
// }


// returning INumerable<string> means that the method can return any collection of strings that implements the IEnumerable<string> interface.
// This allows for flexibility in the type of collection that can be returned, as it could be a List<string>, an array of strings, a HashSet<string>, 
// or any other collection type that implements IEnumerable<string>. 

// Break this into parts.

// public
// Method is accessible outside the class.

// IEnumerable<string>
// This is the return type.
// Meaning:
// a collection of strings

// Examples:

// List<string>
// Array<string>
// Collection<string>

// IEnumerable is an interface for collections.

// Equivalent Node return:

// ["Hot","Cold","Rainy"]


//# Class implementing multiple interfaces and inheriting from a base class
// public class FlyingCar : Vehicle, IDrivable, IFlyable
// {
//     public void Drive()
//     {
//         // Implementation of Drive method
//     }

//     public void Fly()
//     {
//         // Implementation of Fly method
//     }
// }

// In this example, the FlyingCar class inherits from a base class called Vehicle and implements two interfaces, IDrivable and IFlyable. 
// This allows the FlyingCar class to provide implementations for the methods defined in both interfaces, while
// also inheriting any properties or methods defined in the Vehicle base class. This demonstrates how a class can implement multiple interfaces 
// and inherit from a base class simultaneously in C#.


//$ C# class example with properties, fields, methods, static methods, constructor and Main method which also inherits from a class and an interface 

// using System;

// namespace CSharpExample
// {
//     // 1. Base Class
//     public class Vehicle
//     {

// PROTECTED FIELD: Accessible within this class and derived classes (like Car)
// protected string registrationId;

// PUBLIC FIELD: Accessible from anywhere (Generally discouraged for raw fields)
// public string vehicleType;

//         // Field in base class
//         protected string brand;

//         // Base class constructor
//         public Vehicle(string brand)
//         {
//             this.brand = brand;
//         }

//         // Method in base class
//         public void StartEngine()
//         {
//             Console.WriteLine($"The {brand}'s engine is starting...");
//         }
//     }

//     // 2. Interface defining a contract
//     public interface IDriveable
//     {
//         // Interface Property
//         int TopSpeed { get; }

//         // Interface Method
//         void Drive();
//     }

//     // 3. Derived Class inheriting from Vehicle and implementing IDriveable
//     public class Car : Vehicle, IDriveable
//     {
//         // A. Fields (Private data variables)
//         private string model;
//         private int currentSpeed;

//         // B. Static Field (Belongs to the class itself, shared across instances)
//         private static int totalCarsCreated = 0;

//         // C. Properties (Encapsulated accessors for fields)
//         public string Model
//         {
//             get { return model; }
//             set { model = value; }
//         }

// //      PRIVATE FIELD: Only accessible inside this specific class
//         private int currentFuel;

//         // PUBLIC PROPERTY: Fully open to the public for reading and writing
//         public string Model { get; set; }

//         // PROTECTED PROPERTY: Only accessible within Car and any class that inherits from Car
//         protected bool IsEngineRunning { get; set; }

//         // Interface Property implementation
//         public int TopSpeed { get; private set; }

//         // D. Constructor (Initializes fields and calls base class constructor)
//         public Car(string brand, string model, int topSpeed) : base(brand)
//         {
//             this.model = model;
//             this.TopSpeed = topSpeed;
//             this.currentSpeed = 0;

//             // Increment the static counter every time a new instance is created
//             totalCarsCreated++;
//         }

//         // E. Instance Method (Implements interface method)
//         public void Drive()
//         {
//             currentSpeed = 50;
//             Console.WriteLine($"Driving the {brand} {model} at {currentSpeed} mph.");
//         }

//         // F. Overloaded Instance Method (Specific to this class)
//         public void Accelerate(int speedIncrease)
//         {
//             currentSpeed += speedIncrease;
//             if (currentSpeed > TopSpeed) currentSpeed = TopSpeed;
//             Console.WriteLine($"Accelerating! Current speed: {currentSpeed} mph.");
//         }

//         // G. Static Method (Can be called without creating an object instance)
//         public static void DisplayTotalCars()
//         {
//             Console.WriteLine($"Total cars manufactured so far: {totalCarsCreated}");
//         }

//         // H. Main Method (The application entry point)
//         public static void Main(string[] args)
//         {
//             // Call static method before creating instances
//             Car.DisplayTotalCars();

//             // Instantiate a new Car object (triggers the constructor)
//             Car myCar = new Car("Tesla", "Model S", 155);

//             // Access inherited method from Vehicle base class
//             myCar.StartEngine();

//             // Access implemented method from IDriveable interface
//             myCar.Drive();

//             // Access specific instance method and public property
//             myCar.Accelerate(40);
//             Console.WriteLine($"This car's structural limit is: {myCar.TopSpeed} mph.");

//             // Call static method again to see the updated count
//             Car.DisplayTotalCars();
//         }
//     }
// }

//$ ***************************************************************************************************************/

// Corrected Syntax
// private readonly ITaskRepository _repo;


// Understanding the Keywords
// private: Restricts access to this field. Only code inside the TaskService class can see or use _repo. External classes cannot access it.

// readonly: Ensures immutability. This keyword specifies that the field can only be assigned a value in two places
// 1:Inline where it is declared (e.g., private readonly int x = 5;).Inside the Constructor of the class (as seen in your example).Once the constructor finishes executing, the reference cannot be changed to point to a different repository.

// 2. ITaskRepository / IMediator: These are Interfaces. Instead of depending on a concrete, hardcoded class (like SqlTaskRepository), the service depends on a flexible contract.


// Why is this pattern used? (Dependency Injection)
// This pattern is called Constructor Dependency Injection. Instead of a class creating its own dependencies using the new keyword, the dependencies are "injected" from the outside through the constructor.


// using System;
// using System.Threading.Tasks;

// namespace ArchitectureExample
// {
//     // 1. Base Class for application services
//     public abstract class BaseService
//     {
//         protected readonly string ServiceLayerName = "Core Application Layer";
//     }

//     // 2. Mock Interfaces for the dependencies
//     public interface ITaskRepository 
//     { 
//         void SaveTask(string taskName); 
//     }

//     public interface IMediator 
//     { 
//         void PublishEvent(string eventName); 
//     }

//     // 3. Interface defining our service contract
//     public interface ITaskService
//     {
//         void CreateTask(string name);
//     }

//     // 4. Concrete implementation using Constructor Injection
//     public class TaskService : BaseService, ITaskService
//     {
//         // YOUR SNIPPETS (Corrected access modifiers)
//         private readonly ITaskRepository _repo;
//         private readonly IMediator _mediator;

//         // Constructor: The runtime DI container automatically passes these objects in
//         public TaskService(ITaskRepository repo, IMediator mediator)
//         {
//             // The readonly fields are safely assigned here
//             _repo = repo;
//             _mediator = mediator;
//         }

//         // Instance Method implementing interface logic
//         public void CreateTask(string name)
//         {
//             Console.WriteLine($"Running layer: {ServiceLayerName}");

//             // Using the injected dependencies safely
//             _repo.SaveTask(name);
//             _mediator.PublishEvent($"TaskCreated: {name}");
//         }

//         // Main Method simulating how a modern application hooks this together
//         public static void Main(string[] args)
//         {
//             // Simulate the system creating the concrete dependencies
//             ITaskRepository mockRepo = new SqlTaskRepository();
//             IMediator mockMediator = new SimpleMediator();

//             // Inject the dependencies into the service constructor
//             TaskService service = new TaskService(mockRepo, mockMediator);

//             // Execute application logic
//             service.CreateTask("Finish C# Tutorial");
//         }
//     }

//     // Concrete mock classes to make the application runnable
//     public class SqlTaskRepository : ITaskRepository
//     {
//         public void SaveTask(string taskName) => Console.WriteLine($"[SQL Database] Saved task: '{taskName}'");
//     }

//     public class SimpleMediator : IMediator
//     {
//         public void PublishEvent(string eventName) => Console.WriteLine($"[Mediator Hub] Broadcasted event -> {eventName}");
//     }
// }


// Major Benefits of This Approach
// Testability (Mocking): Because TaskService depends on the interface ITaskRepository rather than a real database connection, you can easily pass a "Fake/Mock" repository during testing. Your unit tests can verify logic without modifying a live database.

// Loose Coupling: If you choose to swap your storage layer from an SQL Database to a MongoDB Database, you only need to create a MongoTaskRepository that implements ITaskRepository. The TaskService code never has to change.

// Thread Safety: Marking fields as readonly guarantees that different parts of your program cannot accidentally swap out the operational dependencies under the hood while your code is actively running.


//? Dependency Injection (DI) and Inversion of Control (IoC)
//MARK: Dependency Injection (DI) and Inversion of Control (IoC)
// Dependency Injection (DI) is a design pattern that allows a class to receive its dependencies from an external source rather than creating them internally. This promotes loose coupling and makes the code more testable and maintainable. Inversion of Control (IoC) is a broader principle where the control of object creation and dependency management is inverted from the class itself to an external entity, often a DI container.

//$ Explain this in simple words:
// In simple terms, Dependency Injection is like giving a class the tools it needs instead of making it go out and find them itself. Imagine you have a car that needs an engine to run. Instead of the car building its own engine, you give it an engine when you create the car. This way, if you want to change the engine later (maybe to a more powerful one), you can do so easily without changing the car's code. Inversion of Control is the idea that instead of the car deciding how to get its engine, something else (like a factory or a DI container) decides and provides it. This makes your code cleaner, easier to test, and more flexible.

//$ Inversion of Control (IoC) is the overarching design principle where a class gives up control over creating and managing its own dependencies, and Dependency Injection (DI) is the specific technique used to pass those dependencies in from the outside.
// Think of IoC as the idea ("Don't make your own tools; let someone else hand them to you") and DI as the way you actually do it in code (passing IEmailSender into the constructor).

// How Control Gets "Inverted"


// 1. Normal Control (Without IoC)

// Normally, your OrderProcessor class is in full control. It decides which email sender to use and creates it directly using new:
// csharp
// public class OrderProcessor
// {
//     private readonly GmailSender _emailSender;

//     public OrderProcessor()
//     {
//         // OrderProcessor is IN CONTROL of creating its dependency
//         _emailSender = new GmailSender(); 
//     }
// }
// Use code with caution.
// Here, OrderProcessor controls the lifecycle and choice of GmailSender.

// 2. Inverted Control (With IoC via Dependency Injection)

// With IoC, you flip that responsibility upside down. OrderProcessor no longer creates anything—it just asks for an IEmailSender and lets an outside caller (or an IoC Container like ASP.NET Core's DI system) decide which class to create and hand over:
// csharp
// public class OrderProcessor
// {
//     private readonly IEmailSender _emailSender;

//     // Control is INVERTED: the outside world decides what gets passed in
//     public OrderProcessor(IEmailSender emailSender)
//     {
//         _emailSender = emailSender;
//     }
// }

//# Why do you pass an interface in the constructor rather the class itself, is it becuase sending an interface enables all classes which implement the interface to be able to be passed?

// Yes, exactly. Passing an interface into the constructor allows you to pass any class that implements that interface, decoupling your class from a single hardcoded implementation.
// When a constructor accepts a concrete class (e.g., EmailSender), your class is locked into that exact dependency. When it accepts an interface (e.g., IEmailSender), your class only cares about what the dependency can do, not how it does it.

// Why This Matters in Practice

// • Swapping Implementations Easily: You can switch from SmtpEmailSender to SendGridEmailSender (or a ConsoleEmailSender during local development) without changing a single line of code inside the receiving class.
// • Effortless Unit Testing: During tests, you can pass a fake or mock implementation (FakeEmailSender) so your tests run fast and don't actually send real emails or hit a real database.
// • Parallel Development: One developer can build OrderProcessor against the IEmailSender contract while another developer builds the actual email service independently.

// Quick Example

// csharp
// public interface INotificationService
// {
//     void Send(string message);
// }

// public class EmailService : INotificationService
// {
//     public void Send(string message) => Console.WriteLine($"Email: {message}");
// }

// public class SmsService : INotificationService
// {
//     public void Send(string message) => Console.WriteLine($"SMS: {message}");
// }

// public class AlertManager
// {
//     private readonly INotificationService _notifier;

//     // Accepts ANY class implementing INotificationService
//     public AlertManager(INotificationService notifier)
//     {
//         _notifier = notifier;
//     }

//     public void TriggerAlert() => _notifier.Send("Server CPU is high!");
// }

// // Usage:
// var emailAlert = new AlertManager(new EmailService()); // Works!
// var smsAlert = new AlertManager(new SmsService());     // Also works!


//# Types of Dependency Injection:
// Constructor Injection: Dependencies are provided through a class constructor.
// Property Injection: Dependencies are set through public properties after object creation.
// Method Injection: Dependencies are passed as parameters to methods when needed.
// In modern C#, constructor injection is the most common and recommended approach, especially when using IoC containers like Microsoft.Extensions.DependencyInjection.

//# Constructor injection:
// Dependencies are passed directly into the class constructor when the object is created. This is the industry-standard default approach and the primary method supported out of the box by the .NET built-in service container

// in C# developers distinguish between passing data (regular constructor initialization) and passing dependencies/services (Constructor Injection).
// Both use the exact same C# syntax—passing arguments into a constructor and assigning them to private fields—but the intent and type of what you pass determine what developers call it:

//$ 1. Regular Constructor Initialization (Passing Data/State)

// When you pass primitive values or raw data that describe what the object is (like a name, age, or price), it is just standard object initialization.
// csharp
// public class User
// {
//     private readonly string _name;

//     // Passing DATA: Not usually called Dependency Injection
//     public User(string name) 
//     {
//         _name = name;
//     }
// }
// Use code with caution.

//$ 2. Constructor Injection (Passing Services/Dependencies)

// When you pass other objects or interfaces that perform actions or provide services (like a logger, database connection, or email sender) so the class doesn't have to create them itself using new, that is Constructor Injection (the most common form of Dependency Injection).
// csharp
// public class OrderProcessor
// {
//     private readonly IEmailSender _emailSender;

//     // Passing a SERVICE (especially via an interface): This is Constructor Injection
//     public OrderProcessor(IEmailSender emailSender) 
//     {
//         _emailSender = emailSender;
//     }
// }
// Use code with caution.

// Quick Rule of Thumb

// • Passing values/data (int, string, DateTime, a Customer record) → Constructor initialization (giving the object its state).
// • Passing behavior/tools (ILogger, HttpClient, IPaymentGateway) → Constructor injection (giving the object the tools it needs to do its job without hardcoding them).


//$ Injecting interfaces for a logger, database connection, or email sender lets you swap real-world infrastructure for different environments (like local development, testing, or cloud production) without changing a single line of your core business code.

// Here is how passing an interface helps in each of those three specific cases:

// 1. Logger (ILogger)

// Your business logic shouldn't care where logs go—it just wants to record what happened (_logger.LogInfo("Order placed")).
// • Local Development: You can pass a ConsoleLogger so you can watch logs print live in your terminal while coding.
// • Production (Live App): You can swap in a FileLogger or CloudLogger (like Azure Monitor or Datadog) so logs are saved permanently and searchable across servers.
// • Unit Testing: You can pass a NullLogger (which does nothing) so your test console isn't flooded with noisy log messages, or a SpyLogger to verify that an error was properly logged when something failed.

// 2. Database Connection / Repository (IDbConnection or IOrderRepository)

// Database calls are slow, expensive, and require a running server. Injecting an interface keeps your business logic completely independent of the database engine.
// • Swapping Databases: If you start with SQLite for a small prototype and later migrate to PostgreSQL or SQL Server, your OrderProcessor doesn't need to be rewritten—you just pass in the new database implementation.
// • Fast Unit Testing (In-Memory Data): Running tests against a real database is slow and messy (tests can overwrite each other's data). By passing an InMemoryOrderRepository (which just stores items in a C# List<Order>), your tests run in milliseconds without needing a database installed on the machine.

// 3. Email Sender (IEmailSender)

// Sending emails relies on external third-party APIs and networks that you don't control.
// • Avoiding Accidental Spam: While testing or debugging, you don't want to accidentally send 500 test receipts to real customers. Injecting a FakeEmailSender (or LocalFileEmailSender that saves .eml files to your desktop) lets you verify the email content safely.
// • Switching Providers: If SendGrid raises its prices or goes down, you can write a MailgunEmailSender or AwsSesEmailSender implementing IEmailSender and swap it in from one central place.
// • Simulating Failures: During testing, you can inject a BrokenEmailSender that throws a network timeout exception to verify your app handles email outages gracefully instead of crashing.


//# Constructor Injection
//  is a software design pattern where a class's required dependencies are passed directly into its constructor as parameters. Instead of the class creating its own dependent objects internally using the new keyword, an external framework or caller supplies those dependencies at the exact moment the class is instantiated.

// This technique is the industry standard for achieving loose coupling, making applications significantly easier to test, maintain, and extend.

// Standard Implementation Example
// In a standard C# implementation, dependencies are represented by interfaces. The injected reference is typically saved into a private readonly field so it cannot be modified after initialization

// csharp// 1. Define the abstraction
// public interface IEmailService
// {
//     void SendEmail(string to, string message);
// }

// // 2. Client class using Constructor Injection
// public class NotificationManager
// {
//     private readonly IEmailService _emailService;

//     // The dependency is injected here via the constructor parameters
//     public NotificationManager(IEmailService emailService)
//     {
//         _emailService = emailService ?? throw new ArgumentNullException(nameof(emailService));
//         nameof(emailService) is a built-in C# operator that returns the string name of the variable, which is useful for debugging and error messages.
//     }

//     public void NotifyUser(string email, string text)
//     {
//         // Use the injected service safely
//         _emailService.SendEmail(email, text);
//     }
// }


//$ Modern Syntax: Primary Constructors (C# 12+)
// If you are using modern .NET, you can drastically reduce boilerplate code by utilizing C# 12 Primary Constructors. This syntax inline-declares the parameters directly on the class declaration definition:

// The dependency is declared alongside the class name
// public class ModernNotificationManager(IEmailService emailService)
// "emailService" is a readonly field automatically generated by the compiler, which is of type IEmailService(which is an interface) and is initialized with the constructor parameter.


//$ Could emailService be a class instead of an interface? Yes, but using an interface is preferred for flexibility and testability. It allows you to swap out different implementations without changing the dependent class.

// That means we can send either an interface or a class as a dependency and use it in the same way. The only difference is that if you use a class, you are tightly coupling your code to that specific implementation, which can make testing and future changes more difficult.

// Class or an Interface, we can use their methods in the same way. The only difference is that if you use a class, you are tightly coupling your code to that specific implementation, which can make testing and future changes more difficult.


// {
//     public void NotifyUser(string email, string text)
//     {
//        
// The parameter is automatically in scope throughout the class
//         emailService.SendEmail(email, text);
//     }
// }

//$ When to use:
// When the dependency is strictly required for the class to function, or when it needs to be used across multiple methods within the class.

// public interface ICarEngine { void Start(); }

// public class Car
// {
//     private readonly ICarEngine _engine;

//     // Dependency is injected here
//     public Car(ICarEngine engine)
//     {
//         _engine = engine ?? throw new ArgumentNullException(nameof(engine));
//     }

//     public void Drive() => _engine.Start();
// }

//# Method Injection
// Dependencies are passed directly as parameters to a specific method where they are needed, rather than to the entire class. 
//$ When to use: 
// When the dependency is only required by a single action or method, or if the dependency changes with each call. This is heavily utilized in ASP.NET Core Minimal APIs where services are injected right into the endpoint handler.

// public class ReportGenerator
// {
//     // Dependency is passed only to this method
//     public void Generate(ILogger logger)
//     {
//         logger.Log("Generating report...");
//         // Generation logic
//     }
// }

// • In simple words: Instead of storing the dependency inside the class forever, you pass it directly into the one method that actually needs it, right when you call that method.
// • When to use it: When only one method in the class needs the service, or when the dependency changes every time you call the method (e.g., passing a different payment method or tax calculator per order).

// Code Example:

// csharp
// public class OrderProcessor
// {
//     // No field or property needed to store IEmailSender!

//     // Method Injection: passed directly into the method that needs it
//     public void CompleteOrder(string orderId, IEmailSender emailSender)
//     {
//         Console.WriteLine($"Order {orderId} completed.");

//         // Used right here and then forgotten
//         emailSender.Send($"Receipt for order {orderId}");
//     }
// }

// // Usage:
// var processor = new OrderProcessor();

// // Pass the dependency only when calling CompleteOrder:
// processor.CompleteOrder("ORD-123", new GmailSender());
// processor.CompleteOrder("ORD-124", new SendGridSender()); // Easy to use a different one on the very next call!

//#  Property (Setter) Injection
//Dependencies are assigned to public, writable properties after the object has already been instantiated

//$ When to use: 
// When the dependency is optional, or when you need the flexibility to swap out or initialize the dependency at a later stage.

//Note: The built-in .NET DI container does not support Property Injection natively. If you need this pattern, you generally have to manage it manually or rely on third-party IoC containers like Autofac or Ninject 

// public class NotificationService
// {
//     // Optional dependency with a setter
//     public IEmailValidator Validator { get; set; }

//     public void SendEmail(string message)
//     {
//         // Must check for null since it's optional and injected later
//         Validator?.Validate(message); 
//         // Send email logic
//     }
// }

// Property Injection (Optional Tools)

// • In simple words: You create the object first, and then optionally hand it a tool by setting a property from the outside. If you don't set the property, the class still works (usually falling back to a default or doing nothing).
// • When to use it: When a dependency is optional (like a logger that isn't strictly required for the class to do its main job).

// Code Example:

// csharp
// public class OrderProcessor
// {
//     // Public property so the outside caller can set it AFTER creating the object
//     public ILogger? Logger { get; set; }

//     public void ProcessOrder()
//     {
//         // Use the logger only if someone provided one (the '?.' avoids a crash if it's null)
//         Logger?.Log("Processing order...");

//         Console.WriteLine("Order processed!");
//     }
// }

// // Usage:
// var processor = new OrderProcessor(); // Created without any arguments

// // Optionally inject the logger via the property:
// processor.Logger = new ConsoleLogger(); 

// processor.ProcessOrder();



//# Key Benefits
// Guaranteed Initialization: A class cannot be instantiated without providing its dependencies. This entirely prevents runtime NullReferenceException errors caused by missing setups.

// Immutability: Saving the injected service into a readonly field ensures that the dependency cannot be accidentally changed or overwritten later during execution.

// Frictionless Unit Testing: You can easily swap out production classes with mock objects (e.g., using frameworks like Moq or NSubstitute) to test the class logic in complete isolation.

// Self-Documenting Code: The constructor parameter signature acts as an explicit contract, telling other developers exactly what the class needs to function

//# How it fits into .NET?
// While you can pass dependencies manually, modern C# applications rely on a built-in IoC/DI Container provided by Microsoft. When you register your services in the application startup (e.g., Program.cs), the container automatically looks at your constructors, resolves the requested parameters, and instantiates the classes dynamically


//# 1. Alternative Dependency Injection Types

// While constructor injection is the industry standard, two other DI patterns are used for specific use cases:
// Method Injection: Passing a dependency directly into a single method as a parameter. This is heavily utilized in ASP.NET Core Minimal APIs via the [FromServices] attribute when only one specific endpoint needs the service.

// Property (Setter) Injection: Setting a dependency through a public property after object creation. This is less common but useful for optional dependencies or frameworks requiring parameterless constructors.

//# 2. Service Lifetime Management
// In modern C#, you rarely inject dependencies manually. Instead, you use the built-in .NET Dependency Injection Container, which requires understanding the three core service lifetimes:

// Transient: A new instance of the dependency is created every single time it is requested.
// Scoped: A single instance is created per client request (highly critical for managing database contexts in web applications).
// Singleton: One single instance is created once and shared across the entire application lifetime

//# Closely Related Architectural Patterns
// If you like the structural decoupling provided by constructor injection, you will frequently see these companion patterns in production codebases:

//$ The Options Pattern: Used to inject strongly-typed configuration settings into a class via the IOptions<T> interface, following the exact same workflow as constructor injection.

//$ Factory Pattern: Used alongside DI when you cannot determine a dependency at compile time and need to generate objects dynamically at runtime based on user input or state.

//$ Mediator Pattern (CQRS): Often implemented using libraries like MediatR, this pattern reduces direct constructor-to-constructor dependencies by routing all internal application communication through a single injected mediator service.



//? Structs (value types)?
//MARK: Structs
// Structs are value types that are typically used to represent small, lightweight objects. 
// They are stored on the stack and have value semantics, meaning that when you assign a struct to a new variable, it creates a copy of the struct rather than referencing the same object in memory.
// Use case: Structs are often used for simple data structures that do not require inheritance or complex behavior. 
// They are ideal for representing small, immutable data types such as points, rectangles, or complex numbers.
// For example, you might define a struct called "Point" that has two properties, "X" and "Y", to represent a point in a 2D space. 
// Since structs are value types, when you create a new Point and assign it to another variable, it creates a copy of the Point, 
// allowing you to work with independent instances of the Point struct without affecting each other.  

// Example of Struct:
// public struct Point
// {
//     public int X { get; set; }
//     public int Y { get; set; }
// }



//? Records (immutable types, very common in DTOs)
//MARK: Records
// Records are reference types that are designed to be immutable and provide built-in functionality for value-based equality.
// They are often used for data transfer objects (DTOs) or any scenario where you want to represent data that should not change after it is created.
// Use case: Records are ideal for representing data that is meant to be immutable, such as configuration settings, data transfer objects, 
// or any scenario where you want to ensure that the data cannot be modified after it is created.
// For example, you might define a record called "Person" that has properties like "FirstName", "LastName", and "Age". 
// Once you create an instance of the Person record, its properties cannot be changed, ensuring that the data remains consistent and immutable throughout its lifecycle.

//$ Example of a Record:
// public record Person(string FirstName, string LastName, int Age);

// Records provide built-in support for value-based equality, meaning that two record instances with the same property values are considered equal,
// even if they are different instances in memory. This makes records particularly useful for scenarios where you want to compare data based on 
//its content rather than its reference, such as when working with DTOs or any scenario where you want to ensure that the data is immutable and consistent. 

//$ Records vs Classes:
// The main difference between records and classes is that records are designed to be immutable and provide value-based equality, 
// while classes are mutable and provide reference-based equality.
// Records are ideal for representing data that should not change after it is created, while classes are better suited for scenarios 
// where you need to represent objects with mutable state and complex behavior. 



//? Enums
//MARK: Enums
// Enums (short for "enumerations") are a distinct value type that consists of a set of named constants called the enumerator list.
// Enums are used to represent a fixed set of related values in a more readable and maintainable way. 
// They can be used to define a variable that can only take one of a limited set of values, improving code clarity and reducing the likelihood of errors.  

//$ Example:
// public enum OrderStatus
// {
//     Pending,    // 0
//     Processing, // 1
//     Shipped,    // 2
//     Delivered   // 3
// }

// public class Order
// {
//     public OrderStatus Status { get; set; } = OrderStatus.Pending;

//     public void PrintMessage()
//     {
//         switch (Status)
//         {
//             case OrderStatus.Pending:
//                 Console.WriteLine("Waiting for payment.");
//                 break;
//             case OrderStatus.Shipped:
//                 Console.WriteLine("Your order is on the way!");
//                 break;
//         }
//     }
// }

//$ Example of an Enum:
// public enum DayOfWeek
// {
//     Sunday = 1,
//     Monday = 2,
//     Tuesday = 3,
//     Wednesday = 4,
//     Thursday = 5,  
//     Friday = 6,
//     Saturday = 7
// }

// Use case:
// Enums are ideal for representing a fixed set of related values, such as days of the week, months of the year, or status codes.
// For example, you might use an enum to represent the different states of an order in an e-commerce application, such as "Pending", "Processing", "Shipped", and "Delivered".
// By using an enum, you can improve code readability and maintainability, as it provides a clear and concise way to represent a set of related values,
// and it also helps to prevent invalid values from being assigned to variables that use the enum type.

//$ Enums with explicit values
// By default the first member is 0 and each following member is the previous value + 1. You can override
// any member with an explicit value, and members after it that don't specify their own value just keep
// auto-incrementing from wherever the last explicit value left off (not from 0, and not from their
// declaration position).

// public enum DayOfWeek
// {
//     Sunday = 1,
//     Monday = 2,
//     Tuesday,     // 3 (Monday + 1)
//     Wednesday,   // 4
//     Thursday,    // 5
//     Friday,      // 6
//     Saturday     // 7
// }

//$ Why bother assigning values at all?
// - Matching an external contract: e.g. mirroring a day-of-week convention where 1 = Sunday (some
//   systems/APIs, and even .NET's own built-in System.Enum.DayOfWeek, use 0 = Sunday - so an explicit
//   value lets your enum agree with whatever source you're integrating with, instead of relying on
//   declaration order matching by coincidence).
// - Wire/storage stability: since enums serialize to their underlying int by default (see the numeric
//   vs string enum note elsewhere in this codebase), explicit values let you insert a new member in the
//   middle later without silently reassigning the numbers of everything below it and breaking anything
//   that persisted the old numbers (a DB column, a saved API payload, etc).
// - Bit flags: with [Flags], members are deliberately given power-of-two values (1, 2, 4, 8, ...) so they
//   can be OR'd together into a single combined value - auto-incrementing (0,1,2,3) would not work for that.

// Gotcha: two members CAN share the same explicit value (they become interchangeable aliases of the same
// underlying number), which is easy to do by accident if you hardcode values instead of using the
// auto-increment default:
// public enum Status
// {
//     Active = 1,
//     Enabled = 1   // compiles fine - Active and Enabled are now indistinguishable at runtime
// }

//? Delegates
//MARK: Delegates
// Delegates are a type that represents references to methods with a specific parameter list and return type.
// They are used to pass methods as arguments to other methods, allowing for flexible and reusable code
// Use case: Delegates are often used for event handling, callbacks, and implementing the observer pattern.
// For example, you might define a delegate called "EventHandler" that takes an object sender and EventArgs as parameters.
// You can then use this delegate to handle events in your application, such as a button click event in a user interface. 
// By using delegates, you can decouple the event handling logic from the event source, allowing for more modular and maintainable code.   
// Example of a Delegate:
// public delegate void EventHandler(object sender, EventArgs e);


//? Nullable reference types
//MARK: Nullable reference types
// Nullable reference types are a feature in C# that allows you to indicate whether a reference type can be null or not.
// By enabling nullable reference types, you can improve code safety and reduce the likelihood of null reference exceptions by explicitly marking reference types as nullable or non-nullable.

// Example:
// public class Person
// {
//     public string Name { get; set; } // Non-nullable reference type
//    public string? Nickname { get; set; } // Nullable reference type
// 

// Use case: Nullable reference types are useful for improving code safety and reducing the likelihood of null reference exceptions. 
// They allow you to explicitly indicate whether a reference type can be null or not, which can help catch potential null reference issues at compile time.
// For example, if you have a method that takes a string parameter, you can mark it as nullable (string?) to indicate that it can accept null values, 
// or you can mark it as non-nullable (string) to indicate that it should not accept null values.
// By using nullable reference types, you can catch potential null reference issues at compile time, improving code safety and 
// reducing the likelihood of runtime exceptions caused by null references. 





//? Optional chaining and Null coalescing operators
//MARK: Operators 
// // If customer, Address, or City is null, result will be null
// string? city = customer?.Address?.City;

// // It works seamlessly with method calls too
// customer?.SendEmail();


// // Safely accesses the first order if the orders list is not null
// Order? firstOrder = customer?.Orders?[0];

// // If any part of the chain is null, it falls back to "Unknown"
// string city = customer?.Address?.City ?? "Unknown";

// // customer.Age is an 'int', but age becomes 'int?' because customer might be null
// int? age = customer?.Age; 


//? Ternary operator
// int time = 20;
// string greeting = (time < 18) ? "Good day." : "Good evening.";

//? Null Coalescing operator
// string name = person.Name ?? "Unknown"; // This will return "Unknown" if person.Name is null, instead of returning null.

//? Nullable operator

//? String methods:
// string.IsNullOrEmpty()
// string.IsNullOrWhiteSpace()
// string.Substring()
// string.Replace()
// string.Split()
// string.Join()
// string.Trim()
// string.contains()


//? Operators in C#
// 1. Arithmetic Operators: +, -, *, /, %
// 2. Assignment Operators: =, +=, -=, *=, /=, %=
// 3. Comparison Operators: ==, !=, >, <, >=, <=
// 4. Logical Operators: &&, ||, !
// 5. Bitwise Operators: &, |, ^, ~, <<, >>
// 6. Ternary Operator: ?:
// 7. Null-coalescing Operator: ??


//# Optional chaining operator (?.) is used to access members of an object that may be null without throwing a NullReferenceException.
// Example:
// string name = person?.Name; // This will return null if person is null, instead of throwing an exception.

//# Null-coalescing operator (??) is used to provide a default value when an expression evaluates to null.
// Example:
// string name = person.Name ?? "Unknown"; // This will return "Unknown" if person.Name is null, instead of returning null.

//# Null-coalescing assignment operator (??=) is used to assign a value to a variable only if it is currently null.
// Example:
// string name;
// name ??= "Unknown"; // This will assign "Unknown" to name only if name is currently null, otherwise it will keep its existing value.

//# The null-forgiving operator (!) is used to suppress the compiler's warning about potential null reference exceptions when you are certain that a value will not be null.
// Example:
// string name = person!.Name; // This tells the compiler that person will not be null, even if it cannot be statically determined, 
// and allows you to access the Name property without a warning about potential null reference exceptions. 

//# The null-conditional operator (?.) is used to access members of an object that may be null without throwing a NullReferenceException.
// Example: 
// string name = person?.Name; // This will return null if person is null, instead of throwing an exception.

// What is this? operator in this: public string? Nickname { get; set; }
// The "?" operator in the property declaration "public string? Nickname { get; set; }" indicates that the "Nickname" property is a nullable reference type.
// This means that the "Nickname" property can either hold a string value or be null.

//# how to mention not-null in method parameters?
// You can use the nullable reference types feature in C# to indicate that a method parameter should
// not be null. By enabling nullable reference types, you can use the non-nullable reference type syntax to indicate that a parameter should not accept null values.
// Example:
// public void PrintName(string name)

// Make something nullable:
// public void PrintName(string? age)

// In this example, the parameter "name" is of type string, which is a non-nullable reference type.
// This means that when you call the PrintName method, you must provide a non-null string value for the "name" parameter. 
// If you try to pass null to this method, the compiler will generate a warning, indicating that you are trying to assign a null 
// value to a non-nullable reference type.
// By using non-nullable reference types in your method parameters, you can improve code safety and reduce the likelihood of 
// null reference exceptions by explicitly indicating that certain parameters should not accept null values.   

//# How to mention not nullable /nullable in model properties?
// You can use the nullable reference types feature in C# to indicate that a model property should not be null. 
// By enabling nullable reference types, you can use the non-nullable reference type syntax to indicate that a property should not accept null values.
// Example:
// public class Person
// {
// Not nullable reference type
//     public string Name { get; set; } 

// Nullable reference type
//     public string? Nickname { get; set; }
// }

// In this example, the property "Name" is of type string, which is a non-nullable reference type. This means that when you create an instance 
// of the Person class, you must provide a non-null string value for the "Name" property.
// If you try to assign null to the "Name" property, the compiler will generate a warning, indicating that you are trying to assign 
// a null value to a non-nullable reference type.
// By using non-nullable reference types in your model properties, you can improve code safety and reduce the likelihood of null reference 
// exceptions by explicitly indicating that certain properties should not accept null values. 


//? What's difference between var name = "John"; and string name = "John";?
// The difference between "var name = "John";" and "string name = "John";" is that the first one uses implicit typing with the "var" 
// keyword, while the second one uses explicit typing with the "string" keyword.
// In the first case, the compiler infers the type of the variable "name" based on the assigned value "John", which is a string. 
// So, "var name = "John";" is equivalent to "string name = "John";" in this context.
// The main advantage of using "var" is that it can make the code more concise and  readable, especially when the type is obvious 
// from the context. However, it can also make the code less clear if the type is not immediately apparent, so it's important to use 
// "var" judiciously to maintain code readability. 

//# const string name = "John"; // This is a compile-time constant that cannot be changed after it is declared. 
// It must be initialized at the time of declaration and cannot be modified later. It is implicitly static, meaning it 
// belongs to the type rather than an instance of the type.
// readonly string name = "John"; // This is a readonly field that can only be assigned in the declaration or in the constructor of the class. 
// It cannot be modified elsewhere. It is not implicitly static, meaning it belongs to an instance of the class rather than the type itself.

//? Arrow Functions in C# (Lambda Expressions)
// Lambda expressions are a concise way to represent anonymous methods using a special syntax.  
// Example of a Lambda Expression:
// // 1. Expression lambda (single-line, implicit return)
// Func<int, int> square = x => x * x;
// Console.WriteLine(square(5)); // Output: 25

// // 2. Multiple parameters (parentheses required)
// Func<int, int, int> add = (a, b) => a + b;
// Console.WriteLine(add(3, 4)); // Output: 7

// // 3. No parameters (empty parentheses required)
// Action greet = () => Console.WriteLine("Hello, C#!");
// greet(); // Output: Hello, C#!

// // 4. Statement lambda (curly braces for multi-line logic)
// Func<int, int, int> multiply = (a, b) =>
// {
//     int result = a * b;
//     return result;
// };
// Console.WriteLine(multiply(4, 6)); // Output: 24

// Lambda expressions are often used in LINQ queries and for defining delegates or expression trees.

//? Casting in C#
// Casting is the process of converting a value from one type to another.
// Example of Casting:
// int number = 10;
// double doubleNumber = (double)number; // Explicit casting from int to double
// In this example, we explicitly cast the integer variable "number" to a double type using the (double) syntax.
// C# also supports implicit casting, where the conversion is done automatically when there is no risk of data loss, such as when converting from a smaller numeric type to a larger numeric type (e.g., int to double).  


//? <> (Generic Types in C#)
//MARK: Generics
// Generic types in C# let you write reusable classes, interfaces, methods, and delegates with a placeholder for the data type (commonly <T>), delaying the specification of the actual type until the code is instantiated or called. This gives you type safety at compile time without sacrificing performance through boxing/unboxing or duplicating code for every data type.

//$ Generic Class Example
// Instead of writing separate storage classes for int, string, and custom objects, you can define a single class using a type parameter <T>:
// csharp
// using System;

// // <T> is a placeholder for whatever type the caller chooses
// public class DataStore<T>
// {
//     public T Data { get; set; }

//     public void Display()
//     {
//         Console.WriteLine($"Stored Value: {Data} (Type: {typeof(T).Name})");
//     }
// }

// class Program
// {
//     static void Main()
//     {
//         // 1. Instantiate with string
//         DataStore<string> textStore = new DataStore<string>();
//         textStore.Data = "Hello Generics";
//         textStore.Display(); // Output: Stored Value: Hello Generics (Type: String)

//         // 2. Instantiate with int (Compile-time type safe!)
//         DataStore<int> numberStore = new DataStore<int>();
//         numberStore.Data = 42;
//         // numberStore.Data = "Wrong type"; // <-- Compiler error! Prevents runtime bugs.
//         numberStore.Display(); // Output: Stored Value: 42 (Type: Int32)
//     }
// }


//$ Generic Method Example

// You can also apply generics to a single method inside a normal (non-generic) class:
// csharp
// public class Utility
// {
//     // Swaps two variables of any matching type
//     public static void Swap<T>(ref T a, ref T b)
//     {
//         T temp = a;
//         a = b;
//         b = temp;
//     }
// }

// // Usage:
// int x = 10, y = 20;
// Utility.Swap(ref x, ref y); // Type <int> is automatically inferred by the compiler
// Use code with caution.

//$ Generic Constraints (where)

// By default, C# treats T as a basic object, meaning you cannot call specific methods or instantiate new T() inside the generic class. You can restrict T using the where keyword:
// csharp
// // T must be a class (reference type) and have a parameterless constructor
// public class Repository<T> where T : class, new()
// {
//     public T CreateNew()
//     {
//         return new T(); // Only allowed because of the 'new()' constraint
//     }
// }
// Use code with caution.

// Constraint	Meaning
// where T : struct	T must be a non-nullable value type (e.g., int, bool, custom struct).
// where T : class	T must be a reference type (class, interface, delegate, array).
// where T : new()	T must have a public parameterless constructor.
// where T : IMyInterface	T must implement the specified interface.
// where T : BaseClass	T must be or inherit from BaseClass.

// 3. Generic Constraints (where)Export to Sheets

// Why Use Generics?

// • Reusability: Write the logic once and use it with int, string, or custom classes (like List<T> and Dictionary<TKey, TValue> in System.Collections.Generic).
// • Type Safety: Errors are caught by the compiler rather than crashing at runtime with an InvalidCastException.
// • Performance: Value types like int or double are stored directly without converting them to object (avoiding boxing/unboxing overhead).


//? Collections in C#
//MARK: Collections
// Collections are data structures that can hold multiple values. They are part of the System.Collections namespace and include various 
// types such as List<T>, Dictionary<TKey, TValue>, HashSet<T>, and IEnumerable<T>. 
// Collections provide methods for adding, removing, and manipulating data, making it easier to work with groups of related objects.

//# Example of List<T> Collection: this returns an array of strings
// List<string> names = new List<string>();
// names.Add("Alice");
// names.Add("Bob");
// In this example, we create a List of strings and add two names to the list.

//# Example of Dictionary<TKey, TValue> Collection: This returns an object with key value pairs
// Dictionary<string, int> ages = new Dictionary<string, int>();
// ages.Add("Alice", 30);
// ages.Add("Bob", 25);
// In this example, we create a Dictionary that maps strings (names) to integers (ages) and add two entries to the dictionary.

//# Example of HashSet<T> Collection: This returns an array of unique strings
// HashSet<string> uniqueNames = new HashSet<string>();
// uniqueNames.Add("Alice");
// uniqueNames.Add("Bob");
// uniqueNames.Add("Alice"); // This will not be added again because HashSet does not allow duplicates.
// In this example, we create a HashSet of strings and add three names to the set. 
// The second "Alice" will not be added because HashSet does not allow duplicate values.

//# Example of IEnumerable<T> Collection: This returns an enumerable sequence of strings
// IEnumerable<string> enumerableNames = new List<string> { "Alice", "Bob", "Charlie" };
// In this example, we create an IEnumerable of strings using a List.
// what does IEnumerable<string> mean?
// IEnumerable<string> is an interface that represents a sequence of strings that can be enumerated.

// How?
// IEnumerable<T> provides a way to iterate over a collection of items of type T (in this case, string) without exposing the underlying collection type.
// It allows you to use a foreach loop or LINQ queries to work with the collection of strings in a flexible and efficient way, 
// regardless of the specific collection type being used (e.g., List<string>, HashSet<string>, etc.). 

// How is this different from List<string>?
// List<string> is a specific implementation of a collection that provides additional functionality such as adding, removing, and 
// accessing elements by index, while IEnumerable<string> is a more general interface that only provides the ability to enumerate over a sequence 
// of strings without any additional functionality.

// If so, why would we use IEnumerable<string> instead of List<string>?
// We would use IEnumerable<string> when we want to work with a sequence of strings without needing the additional functionality provided by List<string>.
// Using IEnumerable<string> allows us to write more flexible and reusable code, as it can work with any collection type that implements the 
// IEnumerable<string> interface, while List<string> is a specific collection type that may not be necessary in all cases.  

// Does using List<string> instead of IEnumerable<string> make our code less flexible?
// Yes, using List<string> instead of IEnumerable<string> can make our code less flexible because it ties our code to a specific collection type
//  (List<string>) rather than allowing us to work with any collection type that implements the IEnumerable<string> interface.

// Using IEnumerable<string> allows us to write code that can work with a wider range of collection types, such as arrays, HashSet<string>, 
// or any other collection that implements IEnumerable<string>,

// is it safe to say that IEnumerable<string> is more like a blanket term for any collection of strings, while List<string> 
//is a specific type of collection that provides additional functionality?
// Yes, it is safe to say that IEnumerable<string> is a more general term for any collection of strings that can be enumerated, 
// while List<string> is a specific type of collection that provides additional functionality such as adding, removing, and accessing elements by index.


// IEnumerable<string> is more flexible and can be used with any collection type that implements the IEnumerable<string> interface, while List<string> 
// is a specific collection type that provides additional features but is less flexible in terms of the types of collections it can work with.    


//# Example of using LINQ with Collections:

// 1. Where
// 2. Select
// 3. Aggregate
// 4. OrderBy
// 5. GroupBy
// 6. Join
// 7. Distinct
// 8. Any
// 9. All
// 10. Count

// Example of using these Linq methods with collections:
//  List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

// List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

//        // 1. Where
//        List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
//        var evenNumbers = numbers.Where(n => n % 2 == 0).ToList();
//        In this example, we use LINQ to filter the list of numbers and create a new list that contains only the even numbers. 
// The lambda expression n => n % 2 == 0 is used to specify the condition for filtering the numbers.  
//         // 2. Select: Transforms each element into a new form
//         // Example: Multiply each number by 10
//         var multiplied = numbers.Select(n => n * 10);
//         // Result: 10, 20, 30, 40, 50

//         // 3. Aggregate: Combines all elements into a single result using a custom formula
//         // Example: Multiply all numbers together (1 * 2 * 3 * 4 * 5)
//         int product = numbers.Aggregate((total, next) => total * next);
//         // Result: 120

//         // 4. OrderBy: Sorts elements in ascending order (use OrderByDescending for reverse)
//         // Example: Sort numbers from smallest to largest
//         var sorted = numbers.OrderBy(n => n);
//         // Result: 1, 2, 3, 4, 5

//         // 5. GroupBy: Groups elements that share a common attribute/key
//         // Example: Group numbers into "Even" and "Odd"
//         var grouped = numbers.GroupBy(n => n % 2 == 0 ? "Even" : "Odd");
//         /* Result: 
//            Group "Odd": 1, 3, 5
//            Group "Even": 2, 4 
//         */

//         // 6. Join: Matches elements from two collections based on a common key
//         // Example: Match numbers with a second list of labels
//         var labels = new List<(int Id, string Name)> { (1, "One"), (3, "Three") };
//         var joined = numbers.Join(
//             labels,                  // Inner collection to join with
//             num => num,              // Key from 'numbers'
//             label => label.Id,       // Key from 'labels'
//             (num, label) => $"{num} is {label.Name}" // Result format
//         );
//         // Result: "1 is One", "3 is Three"

//         // 7. Distinct: Removes duplicate values
//         // Example: Filter out repeating numbers
//         var numbersWithDupes = new List<int> { 1, 2, 2, 3, 3, 3 };
//         var unique = numbersWithDupes.Distinct();
//         // Result: 1, 2, 3

//         // 8. Any: Checks if AT LEAST ONE element meets a condition (returns bool)
//         // Example: Is there any number greater than 4?
//         bool hasGreaterThanFour = numbers.Any(n => n > 4);
//         // Result: true

//         // 9. All: Checks if EVERY element meets a condition (returns bool)
//         // Example: Are all numbers positive (greater than 0)?
//         bool allPositive = numbers.All(n => n > 0);
//         // Result: true

//         // 10. Count: Counts elements (can optionally take a condition)
//         // Example: How many numbers are even?
//         int evenCount = numbers.Count(n => n % 2 == 0);
//         // Result: 2
// //


//? Extension method
//MARK: Extension Methods
// Extension methods allow you to add new methods to existing types without modifying the original type or creating a new derived type.
// They are defined as static methods in a static class, and the first parameter of the method specifies the type that the method operates on, preceded by the "this" keyword.

// Example of an Extension Method:

// namespace MyApp.Extensions {
// public static class StringExtensions
// {
//     public static bool IsNullOrEmpty(this string str)
// "this" keyword indicates that this method is an extension method for the string type
//     {
//         return string.IsNullOrEmpty(str);
//     }
// }
// }

// Import and Call the Method
// using System;
// using MyApp.Extensions; // 1. Bring the extension namespace into scope

// class Program
// {
//     static void Main()
//     {
//         string sentence = "Extension methods keep C# code clean.";

//         // 2. Call as if it were built into the string class
//         bool IsNullOrEmpty = sentence.IsNullOrEmpty();           // Returns false


//         Console.WriteLine($"Sentence: {IsNullOrEmpty ? 'is empty' : 'isn't empty'}");
//     }
// }


//# What makes this an extension method?
// The method IsNullOrEmpty is defined as a static method in a static class (StringExtensions), and the first parameter of the method is 
// preceded by the "this" keyword, which indicates that it is an extension method for the string type. This allows us to call IsNullOrEmpty 
// on any string instance as if it were a method defined in the string class itself. 

// In this example, we define an extension method called IsNullOrEmpty for the string type. This allows us to call IsNullOrEmpty on any string instance, like this:
// string myString = "Hello";
// bool isEmpty = myString.IsNullOrEmpty(); // This will return false because myString is not null or empty.

//? Attributes in C#
//MARK: Attributes
// Attributes are a way to add metadata to your code, which can be used to provide additional information about classes, methods, properties, and other code elements.
// Example:
// [Obsolete("This method is obsolete. Use NewMethod instead.")]
// [Authorize(Roles = "Admin")]
// 

// In C#, attributes are declarative tags used to add metadata or extra behavioral context to program elements like classes, methods, properties, or entire assemblies. This metadata can be consumed by the compiler, external tools, or read at runtime using Reflection

// Attributes are enclosed in square brackets [ ] and placed immediately above the target element. By convention, attribute class names end with the suffix Attribute, but you can omit it when applying them

// [Serializable] // Tells the compiler/runtime this class can be serialized
// public class User
// {
//   [Obsolete("Use NewMethod instead.")] // Triggers a compiler warning if used
//   public void OldMethod() { }
// }

// The.NET ecosystem provides thousands of pre-defined attributes across different namespaces.
// [Obsolete] – Generates a compiler warning or error when the marked code is used.
// [Serializable] – Indicates that a class can be converted into a byte stream.


//$ Example

// using System;
// using System.ComponentModel.DataAnnotations;
// using System.Text.Json.Serialization;

// public class User
// {
//     [Required(ErrorMessage = "Username is required")] // Validation metadata
//     public string Username { get; set; }

//     [JsonIgnore] // Tells System.Text.Json to skip this property when serializing
//     public string PasswordHash { get; set; }

//     // Triggers a compiler warning if another developer calls this method
//     [Obsolete("Use LoginAsync() instead.", error: false)]
//     public void Login()
//     {
//         Console.WriteLine("Legacy login...");
//     }
// }

// //# Creating a Custom Attribute
// // You can create custom attributes by inheriting from the System.Attribute base class. You can optionally use the [AttributeUsage] attribute to limit where your custom tag can be applied.

// csharpusing System;

// // Limit this attribute to only Classes and Properties
// [AttributeUsage(AttributeTargets.Class | AttributeTargets.Property)]
// public class DeveloperInfoAttribute : Attribute
// {
//   public string Name { get; }
//   public string Project { get; set; } // Optional/named parameter

//   // Positional parameter (required via constructor)
//   public DeveloperInfoAttribute(string name)
//   {
//     Name = name;
//   }
// }

// // Applying the custom attribute
// [DeveloperInfo("Alice", Project = "Billing System")]
// public class AccountService
// {
//   // ... code ...
// }




//? How memory is allocated for static and non-static classes and methods
//MARK: Memory Allocation
// Every type (static or not) has its code (JIT-compiled IL) and metadata loaded once into the
// "high-frequency heap" / Method Table when the type is first touched. That part never duplicates,
// whether the class is static or not - there's only ever one copy of a method's compiled instructions.
// What differs is the DATA:

// Static classes/members:
// - Static fields live in a single block of memory tied to the TYPE itself, allocated when the type is
//   first used (triggering the type initializer / static constructor), not when an object is created.
// - This block persists for the lifetime of the AppDomain/process - it is not eligible for GC until the
//   app itself unloads, so a static field holding a large object is effectively a permanent reference
//   (a common source of "memory leaks" in long-running apps).
// - Because there is exactly one copy, all callers/threads share the exact same static field storage.

// Non-static (instance) classes:
// - Each "new ClassName()" allocates a fresh block on the managed heap sized for that object's instance
//   fields (plus a header: a pointer to the Method Table + sync block index). Every instance gets its
//   own independent copy of instance fields.
// - Instance methods are still stored ONCE per type (like static methods) - what makes them "instance"
//   methods is that the compiler secretly passes a hidden first parameter, the "this" pointer, so the
//   one shared method body knows which object's fields to read/write.
// - Instance objects become eligible for garbage collection as soon as nothing references them anymore.

// Value types (structs) add another dimension: a struct instance (unless boxed) is stored inline -
// on the stack for a local variable, or inline inside the containing object if it's a field - rather
// than as a separate heap allocation. But a struct's static fields still live in the same per-type
// static storage described above, exactly like a class's static fields.

//# Quick summary
// - Code (method bodies): one copy per type, shared by everyone, static or instance.
// - Static data: one copy per type, lives for the app's lifetime.
// - Instance data: one copy per object, lives on the heap, collected once unreachable.




//? How multi-threading works in C# and how to make static methods thread-safe
//MARK: Multithreading
// A process can run multiple threads, and (unlike separate processes) all threads of one process share
// the same memory space - including that single per-type block of static data described above. That
// sharing is exactly what makes static state dangerous under multi-threading: two threads calling the
// same static method at the same time are reading/writing the SAME static fields concurrently.

//# Ways to create/run concurrent work in C#
// - System.Threading.Thread: a raw OS thread, low-level, rarely used directly today.
// - ThreadPool: a managed pool of reusable worker threads (QueueUserWorkItem), avoids the cost of
//   spinning up a new OS thread per unit of work.
// - Task / Task<T> (TPL): the modern, preferred abstraction - built on top of the ThreadPool, composable
//   with async/await, cancellation, and continuations (see next section).
// - Parallel.For / Parallel.ForEach / PLINQ: data-parallelism helpers that fan a loop or LINQ query out
//   across multiple threads automatically.

//# Why static methods are the risky spot
// An instance method is naturally safer by default because each thread typically works with its own
// object instance (its own copy of instance fields). A static method has no "own copy" - if it reads or
// mutates a static field, every thread is contending for the same memory, which can produce race
// conditions (lost updates, torn reads) or corrupted state if two threads interleave mid-operation.

//# How to make a static method thread-safe
// 1. Prefer statelessness: if a static method only reads its parameters and returns a result without
//    touching any static/shared field (e.g. Math.Max, Calculator.Add), it's already thread-safe - there's
//    nothing shared to race on. This is the best option whenever possible.
// 2. lock (Monitor): wrap access to shared static mutable state in a lock on a dedicated private static
//    readonly object, so only one thread can execute that critical section at a time.
//    private static readonly object _lock = new object();
//    private static int _counter;
//    public static void Increment()
//    {
//        lock (_lock)
//        {
//            _counter++;
//        }
//    }
// 3. Interlocked: for simple numeric operations (increment, add, compare-and-swap), Interlocked.Increment
//    / Interlocked.CompareExchange are lock-free and cheaper than a full lock.
// 4. Concurrent collections: use System.Collections.Concurrent (ConcurrentDictionary<TKey,TValue>,
//    ConcurrentQueue<T>, etc.) instead of a plain Dictionary/List behind a static field - they handle
//    their own internal synchronization.
// 5. Immutability: if the shared static data never changes after creation (e.g. a static readonly
//    configuration object built once at startup), there's nothing to race on - concurrent reads of
//    immutable data are always safe.
// 6. [ThreadStatic] / ThreadLocal<T>: when you want "static-like" convenience but each thread should get
//    its OWN independent copy of the data (no sharing at all), rather than truly shared state.
// 7. Lazy<T>: for thread-safe one-time lazy initialization of a static singleton, Lazy<T> (with its
//    default thread-safety mode) handles the locking for you instead of hand-rolling double-checked
//    locking.
// Note: a type's static CONSTRUCTOR is already guaranteed thread-safe by the CLR - it runs exactly once,
// and any thread that touches the type while it's running blocks until it finishes. That guarantee does
// NOT extend to ordinary static methods you write - the responsibility for those is on you.


//# Detail explanation:
// While JavaScript relies on a single-threaded event loop and callback queue to simulate concurrency, C# uses true OS-level multi-threading managed by the .NET ThreadPool to run code simultaneously across multiple CPU cores.

// 1. JavaScript (Quick Recap)

// JavaScript executes your code on one main thread. When you run an async task (like fetch or setTimeout), the browser/Node runtime offloads the waiting to background C++ APIs. Once finished, the callback sits in a Callback/Microtask Queue, and the Event Loop pushes it onto the single call stack only when that stack is completely empty. Two pieces of your JS code never run at the exact same nanosecond (unless you explicitly spin up separate Web Workers).

// 2. How C# Multi-Threading Works

// In C#, your program is not restricted to one execution lane. The .NET runtime has direct access to your operating system's threads and CPU cores.

// The .NET ThreadPool (The Engine)

// Creating a brand-new OS thread from scratch is slow and eats about 1 MB of memory per thread. Instead of creating and destroying threads constantly, C# maintains a ThreadPool—a pre-warmed collection of worker threads ready to pick up work.

// How Work Runs in Parallel (Task.Run)

// When you schedule work onto the ThreadPool (for example, using Task.Run(() => DoHeavyMath())), the runtime drops that work item into a ThreadPool queue. If your CPU has 8 cores, up to 8 different ThreadPool threads can pull items from that queue and execute your C# code simultaneously on separate physical cores.

// How async / await Fits In (Non-Blocking I/O)

// C# uses async and await to handle waiting (like database calls or HTTP requests) without wasting those ThreadPool threads:
// 1. Before await: Your code starts running on Thread A.
// 2. At await: When it hits a network or disk call, C# tells the OS hardware to handle the wait via I/O Completion Ports (IOCP). Thread A is immediately released back to the ThreadPool to go serve other users or tasks—no thread sits idle waiting.
// 3. After await: Once the network data arrives, the OS notifies .NET. The ThreadPool grabs any available thread (it might be Thread A again, or Thread B) to resume running the rest of your method. (Note: In UI apps like WPF/WinForms, a SynchronizationContext routes it back to the single UI thread, similar to JS).

// 3. Side-by-Side Comparison


// Feature	JavaScript (Event Loop)	C# (.NET Multi-Threading)
// Execution Threads	1 main thread for all your code.	Multiple threads running simultaneously.
// True Parallelism	No (CPU-heavy loops freeze the entire app).	Yes (heavy math splits across CPU cores).
// Async Waiting	Offloaded to runtime; callbacks wait in the Callback Queue.	Uses OS IOCP; threads return to the ThreadPool while waiting.
// Shared Memory	Safe by default (only one thread touches variables at a time).	Risky (two threads writing to the same variable at once causes race conditions).

// 3. Side-by-Side ComparisonExport to Sheets

// What This Means for You as a C# Developer

// • CPU-bound work won't freeze your app: If you need to process a massive image or crunch numbers, you can offload it to a background thread (Task.Run) while the rest of your app stays responsive.
// • You have to guard shared data: Because two C# threads can literally execute the same line of code at the exact same microsecond, modifying a shared variable or List<T> from multiple threads simultaneously can corrupt data. You use tools like lock, ConcurrentDictionary, or Interlocked to keep threads from colliding.
// If you'd like to dive deeper, let me know:
// Code examples showing CPU-bound (Task.Run) vs. I/O-bound (async/await) execution in C#Thread safety (how lock or ConcurrentDictionary prevent two threads from clashing)
// Try without personalization

// But Js alao has async await it using await it can also hadover the async task to the callback queue whcih gets cleared once the stack is empty.

// .NodeJs owever support multi-thread smilar to c#.

// You’re spot on about how async/await behaves conceptually in both languages—it's just syntactic sugar over promises/tasks so you don't have to write nested callbacks.
// However, there are two big architectural differences in where the code resumes after await and how Node.js's multi-threading differs from C#.

// 1. Where Code Resumes After await

// Even though both JS and C# pause the method at await and release the thread:
// • In JavaScript: When the awaited task finishes, the continuation must return to that single main thread via the Microtask Queue. If 100 awaits finish at the exact same millisecond, the single JS thread has to process their remaining code one by one.
// • In C#: When 100 awaits finish at the exact same millisecond, the .NET ThreadPool can grab 10 different threads across 10 CPU cores and run the post-await code of 10 methods simultaneously.

// 2. Node.js Multi-Threading vs. C# Multi-Threading

// Node.js does have multi-threading under the hood (libuv C++ thread pool) and worker_threads, so it looks similar at first glance, but the execution model is fundamentally different:
// • Node.js (libuv + worker_threads):
// 	• Hidden C++ Pool: libuv uses a small pool of threads (default 4) strictly for low-level C++ tasks (like file system I/O or crypto), not to run your JavaScript code. Your JS callbacks still funnel back onto the single main thread.
// 	• Worker Threads (worker_threads): To run your own JS in parallel, you spawn a separate Worker Thread. However, each worker creates an entirely separate V8 engine instance with its own isolated memory and its own event loop. Workers cannot directly share normal JS objects; they communicate by passing messages (cloning data) or using raw SharedArrayBuffer byte arrays.
// • C# (.NET ThreadPool):
// 	• Unified Shared Memory: All threads in C# live inside the same runtime process and share the exact same heap memory. Thread A can create a User object, and Thread B can immediately read or modify that exact same object directly without cloning or message-passing.
// 	• Zero Spin-up Isolation: C# doesn't need to spin up isolated runtime environments to run code in parallel—any thread in the pool can execute any method on any object at any time.

// Summary of the Key Difference

// In Node.js, multi-threading is isolated (separate V8 instances communicating via messages, with a single-threaded event loop inside each). In C#, multi-threading is shared-memory parallel execution (multiple OS threads simultaneously reading and writing to the exact same objects in one process).


//? Async await and Task Parallel Library (TPL) for asynchronous programming
//MARK: Async/Await and Task Parallel Library (TPL)


//# Task: 
// In C#, a Task (from System.Threading.Tasks) represents an asynchronous operation. Depending on what you are doing, you either return a Task from an async method for I/O work or use Task.Run() to offload CPU-bound work to a background thread.

//$ 1. Basic Async/Await Example (I/O-Bound)

// Use async and await with Task or Task<TResult> when waiting on external operations like web requests, database calls, or delays.
// csharp
// using System;
// using System.Threading.Tasks;

// class Program
// {
//     static async Task Main()
//     {
//         Console.WriteLine("Fetching data...");

//         // Await pauses execution here without blocking the thread
//         string data = await FetchDataAsync();

//         Console.WriteLine($"Result: {data}");
//     }

//     // Task<string> represents an async operation that returns a string
//     static async Task<string> FetchDataAsync()
//     {
//         await Task.Delay(2000); // Simulates a 2-second network call
//         return "Hello from the server!";
//     }
// }
// Use code with caution.

//$ 2. Running Background Work with Task.Run (CPU-Bound)

// Use Task.Run() when you have heavy calculations and want to push them onto a thread pool thread.
// csharp
// using System;
// using System.Threading.Tasks;

// class Program
// {
//     static async Task Main()
//     {
//         // Schedules the calculation on a background thread
//         Task<int> calculationTask = Task.Run(() => Multiply(3, 5, 7));

//         Console.WriteLine("Doing other work while calculating...");

//         // Retrieve the result once finished
//         int result = await calculationTask;
//         Console.WriteLine($"Calculation Result: {result}"); // Output: 105
//     }

//     static int Multiply(int a, int b, int c)
//     {
//         return a * b * c;
//     }
// }
// Use code with caution.

//$ 3. Running Multiple Tasks in Parallel (Task.WhenAll)

// Use Task.WhenAll to start several independent tasks at the same time and wait for all of them to finish.
// csharp
// using System;
// using System.Threading.Tasks;

// class Program
// {
//     static async Task Main()
//     {
//         Task task1 = DoWorkAsync("Task 1", 1000);
//         Task task2 = DoWorkAsync("Task 2", 2000);

//         // Runs both concurrently; total time is ~2 seconds instead of 3
//         await Task.WhenAll(task1, task2);
//         Console.WriteLine("All tasks completed.");
//     }

//     static async Task DoWorkAsync(string name, int delayMs)
//     {
//         await Task.Delay(delayMs);
//         Console.WriteLine($"{name} finished.");
//     }
// }


// The Task Parallel Library (System.Threading.Tasks) represents a unit of asynchronous work as a
// Task (no result) or Task<T> (produces a result of type T). async/await is compiler syntax sugar built
// on top of Task - it lets you write asynchronous code that reads top-to-bottom like synchronous code,
// instead of manually chaining .ContinueWith callbacks.

//# If you call a synchronous (sync) method—even inside an async method—it does not go to any queue; it runs immediately on the exact same thread that called it, blocking that thread until the method finishes.

// Unlike JavaScript, which has a single thread and an event loop with a callback queue, .NET is multi-threaded and executes synchronous code directly on the current thread's call stack.

//$ How Sync Execution Works

// 1. Direct Call Stack Execution: When a thread hits MySyncMethod(), the CPU pushes a new frame onto that thread's call stack and runs the instructions top-to-bottom.
// 2. Thread Blocking: While that sync method is running (e.g., Thread.Sleep(3000) or a synchronous file read), the thread is stuck waiting. It cannot do anything else, and it does not yield control back to a queue or thread pool.
// 3. Returns Control: Only after the sync method hits return (or throws an exception) does the frame pop off the stack and the caller continue to the next line.

//$ Sync vs. Async Execution Comparison


// Aspect	Synchronous (sync) Method	Asynchronous (async + await) Method
// Where it runs	Immediately on the current thread's call stack.	Starts on the current thread; pauses at I/O, then resumes via a TaskScheduler / Thread Pool queue.
// Callback Queue?	No. Executes straight through without queuing.	Yes (on resume). The continuation is queued to the Thread Pool or UI SynchronizationContext.
// Thread Behavior	Blocks the thread until finished.	Frees the thread while waiting for I/O or background tasks.

// Sync vs. Async Execution ComparisonExport to Sheets

// What if you want a Sync method to run in a queue?

// If you have a heavy synchronous method and don't want it to block your current thread (like a UI thread), you must explicitly push it onto the .NET Thread Pool queue using Task.Run:
// csharp
// // Runs on the current thread (blocks it)
// HeavySyncWork();

// // Queues the sync work onto the .NET Thread Pool so the current thread stays free
// await Task.Run(() => HeavySyncWork());

//# What the compiler actually does with async/await
// Marking a method "async" and using "await" inside it makes the compiler rewrite that method into a
// state machine. At each "await", the method's execution is suspended and control returns to the CALLER
// immediately (the calling thread is freed up to do other work) rather than blocking. When the awaited
// Task completes, the state machine resumes the method from where it left off - possibly on a different
// thread pool thread - via a continuation the compiler wired up automatically.

// public async Task<string> GetDataAsync()
// {
//     Console.WriteLine("Starting...");
//     string result = await FetchFromServerAsync(); 
// control returns to caller here, doesn't block but the method is suspended. Await unwraps the Task<string> result from FetchFromServerAsync() and resumes when it completes.

//     Console.WriteLine("Got: " + result);          // resumes here once the Task completes
//     return result;
// }

//# CPU-bound vs I/O-bound work - use the right tool
// - I/O-bound (network calls, file/database access): use the async APIs the framework already provides
//   (HttpClient.GetAsync, DbContext.SaveChangesAsync, etc.). While awaiting I/O, NO thread is occupied at
//   all - the OS notifies .NET when the I/O completes, so this scales very well under load.

// - CPU-bound (heavy computation): wrap it in Task.Run(() => DoWork()) to push it onto a ThreadPool
//   worker thread so it doesn't block the calling thread (e.g. a UI thread). Unlike I/O-bound work, this
//   DOES occupy a thread for the duration of the computation.

//# Composing multiple tasks (TPL helpers)
// - Task.WhenAll(task1, task2, ...): await all of them concurrently, completes when every task is done
//   (much faster than awaiting each one in sequence for independent operations).
// - Task.WhenAny(task1, task2, ...): completes as soon as the first one finishes (useful for timeouts /
//   "whichever responds first" scenarios).
// - Parallel.For / Parallel.ForEach: data-parallelism for CPU-bound loops, spreading iterations across
//   multiple threads.

//# Practical rules of thumb
// - Prefer "async Task" over "async void" everywhere except top-level event handlers - exceptions thrown
//   inside an "async void" method cannot be caught by the caller with a normal try/catch and will crash
//   the process; exceptions inside an "async Task" are captured on the Task and rethrown when you await it.
// - ConfigureAwait(false): in library code (not UI/ASP.NET request-scoped code), awaiting with
//   ConfigureAwait(false) tells the continuation it doesn't need to resume on the original
//   synchronization context/thread, avoiding unnecessary context-switch overhead (and some deadlock risks).
// - "async" all the way: once a method is async, its callers generally need to be async too (and await
//   it) - avoid calling .Result or .Wait() on a Task, which blocks the calling thread and can deadlock in
//   UI/ASP.NET contexts that have a synchronization context.
