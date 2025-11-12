using System;
using System.Collections.Generic;

public class Program
{
    public static void Main()
    {
        /*List<string> list = new List<string>();

        list.Add("Ali;25");
        list.Add("X;abc");
        list.Add("Nigar;30");

        Person parser = new Person();
        var people = parser.ParsePeople(list);

        
        foreach (var p in people)
        {
            Console.WriteLine($"{p.Name} - {p.Age}");
        }*/





        /*List<string> list = new List<string>();

        list.Add("Salam salam,dunya");
        

        Person parser = new Person();
        var people = parser.ParsePeople(list);


        foreach (var p in people)
        {
            Console.WriteLine($"{p}");
        }*/

        /*int[,] a = {
            {1 , 2 , 3},
            {3 , 4 , 6},
            {7 , 8 , 9},
        };
        int[] diaqonal = new int[a.GetLength(0)];
        for (int i = 0; i < diaqonal.Length; i++)
        {
            diaqonal[i] = 0;
        }
        List<int> list = new List<int>();


        for (int i = 0; i < a.GetLength(0); i++)
        {
            
            for (int j = 0; j < a.GetLength(1); j++)
            {
                
                list.Add(a[i, j]);
            }
            
        }
        int count = 0;  
        for (int i = 0; i < diaqonal.Length; i++)
        {
            diaqonal[i] = list[count];
            count += diaqonal.Length+1;
        }
        int result = 1;
        foreach (var item in diaqonal)
        {
            result *= item;
        }

        Console.WriteLine($"Diaqonal : {result}");
    }*/

        /*List<Student> students = new List<Student>
        {
            new Student() { Name = "QWe1", Grades = new List<double> { 70, 80, 90 }},
            new Student() { Name = "QWe2", Grades = new List<double> { 30, 60, 60 }},
            new Student() { Name = "QWe3", Grades = new List<double> { 90, 100, 90 }}
        };

        
        double threshold = 70.0;

        
        List<Student> filteredStudents = Student.FilterByAverage(students, threshold);

        
        foreach (var student in filteredStudents)
        {
            Console.WriteLine($"{student.Name} - Average: {student.GetAverage():F2}");
        }*/



        /*string input = "aaabbc";
        string compressed = Compress(input);
        Console.WriteLine(compressed);


        static string Compress(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";

            string result = "";
            int count = 1;

            for (int i = 1; i <= text.Length; i++)
            {
                if (i < text.Length && text[i] == text[i - 1])
                {
                    count++;
                }
                else
                {
                    result += text[i - 1] + count.ToString();
                    count = 1;
                }
            }

            return result;
        }*/


        /*Product product = new Product(30, 5);
        product.addStock(3);
        Console.WriteLine($"Toplam : {product.TotalValue()}");
        Console.WriteLine($"Satilan : {product.Sell(3)} , stokta : {product.Stock}");*/


    }
}

/*public class Product 
{
    public int Id;
    public string Name;
    public double Price;
    public int Stock;

    public Product(double price , int stock)
    {
        Price = price;
        Stock = stock;
    }
    public double TotalValue() 
    { 
       return Price * Stock;
    }

    public void addStock(int qty)
    {
        Stock += qty;
    }

    public int Sell(int qty)
    {
        if (Stock >= qty)
        {
            Stock -= qty;
            return qty;
        }

        return 0;
        
    }

}*/


/*public class Person
{
    public string Name;
    public int Age;

    public List<Person> ParsePeople(List<string> lines)
    {
        List<Person> people = new List<Person>();

        foreach (var item in lines)
        {
            var parts = item.Split(';');

            if (parts.Length == 2)
            {
                string name = parts[0];
                int age;


                if (int.TryParse(parts[1], out age))
                {
                    people.Add(new Person { Name = name, Age = age });
                }
                else
                {
                    Console.WriteLine("Eror");
                }
            }
        }

        return people;
    }
}*/

/*public class Person
{
    public string Name;
    public int Age;

    public List<string> ParsePeople(List<string> lines)
    {
        List<string> words = new List<string>();

        foreach (var item in lines)
        {
            var parts = item.Split(' ' , ',');
            

            if (parts.Length == 3)
            {
                for (int i = 0; i < parts.Length; i++)
                {
                    words.Add(parts[i]);
                    
                }
                
            }
        }

        return words ;
    }
}
*/

/*public class Student
{
    public string Name;
    public List<double> Grades;

    
    public double GetAverage()
    {
        return Grades.Average();
    }

    
    public static List<Student> FilterByAverage(List<Student> students, double threshold)
    {
        return students.Where(s => s.GetAverage() >= threshold).ToList();
    }
}*/