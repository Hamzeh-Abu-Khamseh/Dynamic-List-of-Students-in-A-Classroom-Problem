using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Security.Cryptography;
using System.Collections.Generic;


class Program
{
    

    

   public static void DynamicStudentCollection()
    {
        ObservableCollection<string>students=new ObservableCollection<string>();
        students.CollectionChanged += Students_CollectionChanged;

        students.Add("Pop");
        students.Add("Alice");
        students.Add("Sobhe");
        students.Add("Sabeh");

        students.Remove("Sobhe");
        students.RemoveAt(2);

        students.Add("Arwa");
        students[2] = "Rami";

        students.Move(0, 2);

        Console.WriteLine("\nFinal Collection");
        foreach(var student in students)
        {
            Console.WriteLine(student);
        }
    }
    static void Students_CollectionChanged(Object sender, NotifyCollectionChangedEventArgs e)
    {
        switch (e.Action)
        {
            case NotifyCollectionChangedAction.Add:
                {
                    Console.WriteLine("\nAddition Was Made");
                    Console.WriteLine(e.NewItems[0]);
                    break;
                }
            case NotifyCollectionChangedAction.Remove:
                {
                    Console.WriteLine("\nRemoveal Was made");
                    Console.WriteLine(e.OldItems[0]);
                    break;
                }
            case NotifyCollectionChangedAction.Replace:
                {
                    Console.WriteLine("\nAn Item was replaced");
                    Console.WriteLine(e.NewItems[0]);
                    Console.WriteLine(e.OldItems[0]);
                    break;
                }
            case NotifyCollectionChangedAction.Move:
                {
                    Console.Write("\nAn Item was moved");
                    Console.WriteLine(e.NewItems[0]);
                    Console.WriteLine(e.OldItems[0]);
                    break;
                }
        }
    }
    static void Main(string[] args)
    {
        //Example();
        DynamicStudentCollection();

        Console.ReadKey(); 
    }
        
}