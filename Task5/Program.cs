using System;
using System.Collections.Generic;

class Program
{
    static List<string> storeItems = new List<string> { "Item 1", "Item 2", "Item 3" };
    static List<string> cart = new List<string>();
    static Stack<string> history = new Stack<string>();

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n=== Shopping System ===");
            Console.WriteLine("1. Add Item to Cart");
            Console.WriteLine("2. View Cart");
            Console.WriteLine("3. Remove Item from Cart");
            Console.WriteLine("4. Checkout");
            Console.WriteLine("5. Undo Last Action");
            Console.WriteLine("6. Exit");
            Console.Write("Select an option: ");

            string choice = Console.ReadLine();

            if (choice == "1") AddToCart();
            else if (choice == "2") ViewCart();
            else if (choice == "3") RemoveFromCart();
            else if (choice == "4") Checkout();
            else if (choice == "5") Undo();
            else if (choice == "6") break;
            else Console.WriteLine("Invalid choice! Try again.");
        }
    }

    static void AddToCart()
    {
        Console.WriteLine("\nAvailable: Item 1, Item 2, Item 3");
        Console.Write("Enter Item Name: ");
        string item = Console.ReadLine();

        if (storeItems.Contains(item))
        {
            cart.Add(item);
            history.Push("add:" + item); 
            Console.WriteLine($"{item} added successfully.");
        }
        else
        {
            Console.WriteLine("Sorry, this item doesn't exist.");
        }
    }

    static void ViewCart()
    {
        Console.WriteLine("\n--- Your Current Cart ---");
        if (cart.Count == 0)
        {
            Console.WriteLine("Your cart is empty.");
        }
        else
        {
            foreach (string item in cart)
            {
                Console.WriteLine("- " + item);
            }
        }
    }

    static void RemoveFromCart()
    {
        Console.Write("\nEnter item name to remove: ");
        string item = Console.ReadLine();

        if (cart.Remove(item))
        {
            history.Push("remove:" + item); 
            Console.WriteLine($"{item} removed from cart.");
        }
        else
        {
            Console.WriteLine("Item not found in your cart.");
        }
    }

    static void Checkout()
    {
        if (cart.Count == 0)
        {
            Console.WriteLine("\nNothing to checkout!");
            return;
        }

        Console.WriteLine($"\nDone! You bought {cart.Count} items.");
        cart.Clear();
        history.Clear(); 
    }

    static void Undo()
    {
        if (history.Count == 0)
        {
            Console.WriteLine("\nNo actions to undo.");
            return;
        }

        string lastAction = history.Pop();
        string[] parts = lastAction.Split(':');
        string actionType = parts[0];
        string itemName = parts[1];

        if (actionType == "add")
        {
            cart.Remove(itemName); 
        }
        else if (actionType == "remove")
        {
            cart.Add(itemName); 
        }

        Console.WriteLine($"Undo Done: Reversed '{actionType}' for {itemName}.");
    }
}