// See https://aka.ms/new-console-template for more information
using System;
using System.Diagnostics;
using System.Collections.Generic;

class Item
{
    public string Name;
    public double Price; 
   public Item(string name,double price)
    {
        Name=name;
        Price=price;
    }
}

class ActionRecord
{
    public string ActionType; // add / remove
    public Item Item;
    public int Index;

    public ActionRecord(string type,Item item,int index)
    {
        ActionType=type;
        Item=item;
        Index=index;
    }
}

class Program
{
    static void Main()
    {
         List<Item> cart=new List<Item>();
        Stack<ActionRecord> history=new Stack<ActionRecord>();
       while(true)
  {
    Console.WriteLine("1. Add");
    Console.WriteLine("2. View");
    Console.WriteLine("3. Remove");
    Console.WriteLine("4. Checkout");
    Console.WriteLine("5. Undo");
    Console.WriteLine("6. Exit");
    int choice=int.Parse(Console.ReadLine());

   switch(choice)
            {
                 case 1:
                    Console.Write("Enter item name: ");
                    string name=Console.ReadLine();

                    Console.Write("Enter price: ");
                    double price=double.Parse(Console.ReadLine());

                    Item newItem=new Item(name, price);
                    cart.Add(newItem);

                    history.Push(new ActionRecord("add", newItem, cart.Count - 1));

                    Console.WriteLine("Item added!");
                    break;

                case 2:
                    if(cart.Count==0)
                    {
                        Console.WriteLine("Cart is empty.");
                    }
                    else
                    {
                        for(int i=0;i<cart.Count;i++)
                        {
                            Console.WriteLine($"{i + 1}. {cart[i].Name} - {cart[i].Price}");
                        }
                    }
                    break;

                case 3:
                    if(cart.Count== 0)
                    {
                        Console.WriteLine("Cart is empty.");
                        break;
                    }

                    Console.Write("Enter item number to remove: ");
                    int index=int.Parse(Console.ReadLine()) - 1;

                    if(index>=0 && index<cart.Count)
                    {
                        Item removedItem=cart[index];
                        cart.RemoveAt(index);

                        history.Push(new ActionRecord("remove", removedItem, index));
                        Console.WriteLine("Item removed!");
                    }
                    else
                    {
                        Console.WriteLine("Invalid index.");
                    }
                    break;

                case 4:
                    double total = 0;
                    foreach(var item in cart)
                    {
                        total+=item.Price;
                    }
                    Console.WriteLine($"Total = {total}");
                    break;

                case 5:
                    if(history.Count==0)
                    {
                        Console.WriteLine("Nothing to undo.");
                        break;
                    }

                    var lastAction=history.Pop();

                    if(lastAction.ActionType=="add")
                    {
                        cart.RemoveAt(cart.Count-1);
                        Console.WriteLine("Undo Add!");
                    }
                    else if(lastAction.ActionType=="remove")
                    {
                        cart.Insert(lastAction.Index, lastAction.Item);
                        Console.WriteLine("Undo Remove!");
                    }
                    break;

                case 6:
                   Console.WriteLine("EXIT..");
                     return;

                default:
                    Console.WriteLine("Invalid choice.");
                    break; 
            }
  } 
    }
}