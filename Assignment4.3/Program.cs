/*
Write a program in C# Sharp to calculate and print the Electricity bill of a given customer. The customer id., name and unit consumed by the user should be taken from the keyboard and display the total amount to pay to the customer. The charge are as follows: (you may change the charge sheet values)
Unit

Charge/unit

upto 199

@1.20

200 and above but less than 400

@1.50

400 and above but less than 600

@1.80

600 and above

@2.00

If bill exceeds $ 400 then a surcharge of 15% will be charged.
*/

// Program to calculate and print the Electricity bill of a given customer
using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter Customer ID: ");
        string customerId = Console.ReadLine();

        Console.Write("Enter Customer Name: ");
        string customerName = Console.ReadLine();

        Console.Write("Enter Units Consumed: ");
        int units = int.Parse(Console.ReadLine());

        double amount = 0;

        if (units < 200)
            amount = units * 1.20;
        else if (units < 400)
            amount = units * 1.50;
        else if (units < 600)
            amount = units * 1.80;
        else
            amount = units * 2.00;

        if (amount > 400)
            amount += amount * 0.15;

        Console.WriteLine($"Customer ID: {customerId}");
        Console.WriteLine($"Customer Name: {customerName}");
        Console.WriteLine($"Units Consumed: {units}");
        Console.WriteLine($"Total Amount: {amount:C}");
    }
}
