using System;
using System.Collections;

//1
public enum ItemCategory
{
    Electronics,
    Furniture,
    Food
}

public struct Item
{
    public string Name;      
    public int Quantity;     
    public double Price;     
    public ItemCategory Category; //категория
}

//класс управляющий складом
public class Warehouse
{
    ArrayList items = new ArrayList(); //список предметов
    public void AddItem(Item item)     //добавление предмета
    {
        items.Add(item);
        Console.WriteLine("added");
    }

    public void RemoveItem(string name)    //удаление предмета по имени
    {
        for (int i = 0; i < items.Count; i++)
        {
            Item it = (Item)items[i];
            if (it.Name == name)
            {
                items.RemoveAt(i);
                Console.WriteLine("deleted");
                return;
            }
        }
        Console.WriteLine("error");
    }

    //обновление количества и цены
    public void UpdateItem(string name, int qty, double pr)
    {
        for (int i = 0; i < items.Count; i++)
        {
            Item it = (Item)items[i];
            if (it.Name == name)
            {
                it.Quantity = qty;
                it.Price = pr;
                items[i] = it;
                Console.WriteLine("updated");
                return;
            }
        }
        Console.WriteLine("error");
    }
}



//2
public struct Employee
{
    public string Name;   
    public int? Age;      //возраст(может быть null)
    public double? Salary; //зарплата (может быть null)

    public void PrintInfo()  //вывод информации о сотруднике
    {
        Console.WriteLine("employee info: ");
        Console.WriteLine("name: " + Name);
        
        if (Age.HasValue)  //проверка на null для возраста и зарплаты
            Console.WriteLine("age: " + Age.Value);
        else
            Console.WriteLine("age: no data");

        if (Salary.HasValue)
            Console.WriteLine("salary: " + Salary.Value);
        else
            Console.WriteLine("salary: no data\n");
    }
}






namespace ClassesAndStructures
{
    class Program
    {
        static void Main()
        {
            //1
            Warehouse w = new Warehouse();

            Item item1;
            item1.Name = "table";
            item1.Quantity = 3;
            item1.Price = 150;
            item1.Category = ItemCategory.Furniture;

            
            w.AddItem(item1);
            w.UpdateItem("table", 5, 140);
            w.RemoveItem("table");


            //2
            Employee emp1;
            emp1.Name = "Ann";
            emp1.Age = 30;
            emp1.Salary = 5000;
            emp1.PrintInfo();

            //без возраста
            Employee emp2;
            emp2.Name = "Bob";
            emp2.Age = null;
            emp2.Salary = 4200;
            emp2.PrintInfo();

            //без зарплаты
            Employee emp3;
            emp3.Name = "Charlie";
            emp3.Age = 25;
            emp3.Salary = null;
            emp3.PrintInfo();

            //только с именем
            Employee emp4;
            emp4.Name = "Diana";
            emp4.Age = null;
            emp4.Salary = null;
            emp4.PrintInfo();
        }
    }
}
