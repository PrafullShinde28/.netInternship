using System.Collections.Generic;
using System.Collections.Immutable;
using System.ComponentModel;
using System.Diagnostics;
using static System.Formats.Asn1.AsnWriter;
using static System.Reflection.Metadata.BlobBuilder;

namespace Assignment02Solution
{   //Part A:
    //C# Collections1.
    //Create a class `Book` with properties:
    //Id, Title, Author, Price. Add 10 books to a`List<Book>` and perform:
    //    a. Display all books ordered by Price (ascending).
    //    b. Display all books where Author name contains letter 'a'.
    //    c. Remove a book whose Id is given by user
    internal class Program
    {
        static void Main(string[] args)
        {
           List<Book> books = new List<Book>();
            books.Add(new Book { Id = 1 , Title = "India that is bharat ",Author = "J Sai Deepak" , Price = 3000 });
            books.Add(new Book { Id = 2, Title = "Untouchables", Author = "B R A", Price = 4000 });
            books.Add(new Book { Id = 3, Title = "Suryaputra", Author = "c", Price = 2000 });
            books.Add(new Book { Id = 4, Title = "a ", Author = "d", Price = 300 });
            books.Add(new Book { Id = 5, Title = "b ", Author = "e", Price = 500 });

            //    a. Display all books ordered by Price (ascending)
            books.Sort((a, b) => a.Price.CompareTo(b.Price));
            foreach (var item in books)
            {
                Console.WriteLine($"id : {item.Id} title : {item.Title} author : {item.Author} price : {item.Price} ");
            }

            //    b. Display all books where Author name contains letter 'a'.
            foreach (var item in books)
            {
                if (item.Author.Contains("a", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"id : {item.Id} title : {item.Title} author : {item.Author} price : {item.Price} ");

                }
            }

            Console.WriteLine();
            Console.WriteLine("books after the 2nd question ");
            foreach (var item in books)
            {
                Console.WriteLine($"id : {item.Id} title : {item.Title} author : {item.Author} price : {item.Price} ");

            }

            //c.Remove a book whose Id is given by user
            int n;
            Console.WriteLine("enter the id to remove the book ");
             n = Convert.ToInt32(Console.ReadLine());
            bool flag = false;
            foreach (var item in books)
            {
                if (item.Id == n && flag==false)
                {
                    books.Remove(item);
                    flag = true;
                    Console.WriteLine("deletion done ");
                    break;
                }
            }

            foreach (var item in books)
            {
                Console.WriteLine($"id : {item.Id} title : {item.Title} author : {item.Author} price : {item.Price} ");

            }

            //2.Using Dictionary<int, string>, store student roll numbers and names.
            //Perform:
            //a.Search and display student name if roll number is provided.
            //b. Print all entries in alphabetical order of names
            Dictionary<int, string> dict1 = new Dictionary<int, string> {
                {1,"Prafull" },
                {2,"Adolph" },
                {3,"Hitler" },
                {4,"Nepolian" },
                {5,"trump" },
                {6,"yogi" },
                {7,"putin" },
                {8,"Stalin" },
                
            };
            //a.Search and display student name if roll number is provided.
            int m;
            Console.WriteLine("Enter the roll no to search and display");
            m = Convert.ToInt32(Console.ReadLine());

            foreach (var item in dict1)
            {
                if (dict1[m] != "")
                {
                    Console.WriteLine($"{item.Key} {item.Value}");
                }
            }
            

            //b. Print all entries in alphabetical order of names

            List<string> students = new List<string>();
            foreach (var item in dict1)
            {
          

                    students.Add(item.Value);
               
            }

            Console.WriteLine("Names   ");
            
            foreach (var item in students)
            {
                Console.WriteLine(item);
            }
            students.Sort();
            Console.WriteLine("After sort Names   ");
            foreach (var item in students)
            {
                Console.WriteLine(item);
            }




        }
    }
    class Book

    { 
     
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int Price { get; set; }

        
    }
   
    class student
    {
        public int Rollno { get; set; }
        public string Names { get; set; }

    }
}


