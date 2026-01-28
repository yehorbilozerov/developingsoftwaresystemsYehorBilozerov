// // using System;
// //
// // class Program
// // {
// //     private static void Main()
// //     {
// //         Console.Write("start:");
// //         if(!int.TryParse(Console.ReadLine(), out int start)) return;
// //         
// //         Console.Write("end:");
// //         if(!int.TryParse(Console.ReadLine(), out int end)) return;
// //         
// //         if (start > end)
// //         {
// //             int temp = start;
// //             start = end;
// //             end = temp;
// //         }
// //
// //         for (int i = start; i <= end; i++)
// //         {
// //             if (i % 3 == 0 && i % 5 == 0)
// //             {
// //                 Console.WriteLine("FizzBuzz");
// //             }
// //             else if (i % 3 == 0)
// //             {
// //                 Console.WriteLine("Fizz");
// //             }
// //             else if (i % 5 == 0)
// //             {
// //                 Console.WriteLine("Buzz");
// //             }
// //             else
// //             {
// //                 Console.WriteLine(i);
// //             }
// //         }
// //     }
// // }
//
//
// // int age = 5;
// // string name = "Tommy";
// // string gender = "Male";
// //
// // string ageAny = 18;
// // string nameAny = "Any";
// // string genderAny = "Female";
// //
//
//
// Person mark = new Person();
// mark.Age = 18;
// mark.Name = "Mark";
// mark.Gender = "Male";
//
// mark.AgeUp();
// Person.SayHello();
//
// Console.WriteLine(mark.Age);
//
// class Person
// {
//     public int Age { get; set; }
//     public string Name { get; set; }
//     public string Gender { get; set; }
//
//     public void AgeUp()
//     {
//         this.Age++;
//     }
//     
//     public static void SayHello()
//     {
//         Console.WriteLine("Hello World!");
//     }
//     
// }

// Dog d = new Dog();
// d.Speak();
//
//
// class Dog
// {
//     public void Speak()
//     {
//         Console.WriteLine("Dog speak");
//     }
// }
// Cat c = new Cat();
// c.Speak();
//
// class Cat
// {
//     public void Speak()
//     {
//         Console.WriteLine("Cat speak");
//     }
// }

Animal d = new Dog();

class Animal
{
    public virtual void Speak()
    {
        Console.WriteLine("Unknown animal sound");
    }
}

class Dog : Animal
{
    public override void Speak()
    {
        Console.WriteLine("Dog speak");
    }
}

