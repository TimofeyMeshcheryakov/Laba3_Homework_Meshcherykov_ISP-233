//Задание 1

//enum TrafficLight 
//{
//    Red, Yellow, Green
//}
//class Program
//{
//    static void Main() 
//    {
//        TrafficLight next = TrafficLight.Red;
//        Console.WriteLine(next);

//    }
//}


// Задание 2

//enum OrderStatus
//{
//    New, Processing, Shipped, Delivered  
//}

//class Program
//{
//    static void Main()
//    {
//        OrderStatus status = OrderStatus.New;
//        if(status == OrderStatus.New || status == OrderStatus.Processing)
//            Console.WriteLine("Можно");
//        else
//            Console.WriteLine("Нельзя");
//    }
//}


//Задание 3

//for (int i = 10; i >= 1; i--)
//{
//    Console.WriteLine(i);
//}

//Задание 4

//using System;
//class Program
//{
//    static void Main()
//    {
//        for (int i = 1; i <= 10; i++)
//        {
//            Console.WriteLine($"5 x {i} = {5 * i}");
//        }
//    }
//}

//Задание 5

//Console.WriteLine("Запомни: всего одна ошибка и ты ошибся.");

//Задание 6

//using System;
//class Program
//{
//    static void Main()
//    {
//        int n = int.Parse(Console.ReadLine());

//        for (int i = 0; i <= n; i++)
//        {
//            Console.WriteLine($"Квадрат числа {i} равен {i * i}");
//        }
//    }
//}

//Задание 7

//using System;

//class Program
//{
//    static void Main()
//    {
//        string sentence = Console.ReadLine();     
//        int n = int.Parse(Console.ReadLine());   
//        for (int i = 0; i < n; i++)
//        {
//            Console.WriteLine(sentence);
//        }
//    }
//}

//Задание 8

//string resultat = "Yes";

//for (int i = 0; i < 10; i++)
//{
//    int number = int.Parse(Console.ReadLine());
//    if (number % 2 != 0)
//    {
//        resultat = "NO";
//    }
//}

//Console.WriteLine(resultat);


//Задание 9

//int boepripacov = 0;
//string input;

//while (true)
//{
//    input = Console.ReadLine();

//    if (input == "Стоп")
//    {
//        break; 
//    }
    
//    if (input == "") 
//        Console.WriteLine("Выстрел");
//        boepripacov++;
//        Console.WriteLine($"Закончились патроны: {boepripacov}");
//    }
