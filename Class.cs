using System;
using System.Formats.Asn1;

namespace lisson_8;

// public class Calculator
// {
//     public double FirstNumber;
//     public double SecondNumber;
//     public Calculator(double firstNum,double secondNum)
//     {
//         FirstNumber=firstNum;
//         SecondNumber=secondNum;
//     }
//     public double Sum()
//     {
//         return FirstNumber+SecondNumber;
//     }
//     public double Subtract()
//     {
//         return FirstNumber-SecondNumber;
//     }
//     public double Multiplication()
//     {
//         return FirstNumber*SecondNumber;
//     }
//     public double Division()
//     {
//         return FirstNumber/SecondNumber;
//     }
// }

//task2-------------------------------------------------------------------
// public class User
// {
//     public string FirstName;
//     public string LastName;
//     public string UserName;
//     private string Password;
//     public User(string firstName,string lastName,string userName,string password)
//     {
//         FirstName=firstName;
//         LastName=lastName;
//         UserName=userName;
//         Password=password;
//     }
//     public void GetInfo()
//     {
//         System.Console.WriteLine($"fullname-{FirstName} {LastName}");
//     }
//     public void Login(string userName2,string password2)
//     {
//         if (Password==password2)
//         {
//             System.Console.WriteLine($"Login successful! Welcome, Mr./Ms. {FirstName} {LastName}");
//         }
//         else
//         {
//             System.Console.WriteLine($"Login failed!");
//         }
//     }
// }
// task3---------------------------------------------------------------------------
// public class Student
// {
//     public int Id;
//     public string Name;
//     public int Age;
//     public double Avarage;

//     public Student(int id,string name,int age,double avarage)
//     {
//         Id=id; 
//         Name=name;
//         Age=age;
//         Avarage=avarage;
//     }
//     public void GetInfo()
//     {
//         System.Console.WriteLine($"Id={Id}; Name:{Name}, Age:{Age}, Average Grade:{Avarage}");
//     }
//     public bool IsExcellentStudent()
//     {
//         if (Avarage > 4.0)
//         {
//             return true;
//         }
//         else
//         {
//             return false;
//         }
//     }
// }

//task4-------------------------------------------------------------------
// public class Order
// {
//     public int OrderNumber;
//     public string ProductName;
//     public int Quantity;

//     public decimal TotalAmount;


//     Order(  )
//     {
//         return
//     }
// }

//home work-------------------------------------------------------------------

// public class Book
// {
//     public string Title;
//     public string Author;
//     public int Year;

//     public Book(string title,string author,int year)
//     {
//         Title=title;
//         Author=author;
//         Year=year;
//     }
//     public void GetInfo()
//     {
//         System.Console.WriteLine( $"Title : {Title}, Муаллиф: {Author}, Соли нашр: {Year}");
//     }
//     public bool IsPublishedRecently()
//     {
//         if (Year > 2010)
//         {
//             return true;
//         }
//         else
//         {
//             return false;
//         }
//     }

// }

//task2---------------------------------------------------------------
// public class Circle
// {
//     private double Radius;
//     private double PI= 3.14;
//     public Circle(double radius)
//     {
//         Radius=radius;
//     }
//       public Circle()
//     {
    
//     }
//     public void SetRadius(double radius)
//     {
//         Radius=radius;
//     }
//     public double GetRadius()
//     {
//      return Radius;
//     }
//     public double GetArea()
//     {
//         return PI*Radius*Radius;
//     }
//     public double GetDiameter()
//     {
//         return Radius*2;
//     }
//     public double GetCircumference()
//     {
//         return 2*PI*Radius;
//     }
// }

// public class Date
// {
//     private int _day;
//     private int _month;
//     private int _year;
//     public int Day;
//     public int Month;
//     public int Year;


//     public Date()
//     {
        
//     }
//     public Date(int day)
//     {
//         _day=day;
//     }
//     public Date(int day,int month)
//     {
//         _day=day;
//         _month=month;
//     }
//     public Date(int day,int month,int year)
//     {
//         _day=day;
//         _month=month;
//         _year=year;
//     }
//     public void SetDate()
//     {
        
//     } 
//      public int GetDay()
//     {
//         return _day;
//     }
//     public int GetMonth()
//     {
//         return _month;
//     }
//      public int GetYear()
//     {
//         return _year;
//     }
//      public string ToString()
//     {
//         return $"{_day}/{_month}/{_year}";
//     }
// }





