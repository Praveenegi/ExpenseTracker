using ExpenseTracker.Services;
using ExpenseTracker.Utilities;
using System;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        ExpenseService service = new ExpenseService();
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n1. Add Expense");
            Console.WriteLine("2. View Expenses");
            Console.WriteLine("3. Delete Expense");
            Console.WriteLine("4. Show Total");
            Console.WriteLine("5. Exit");

            Console.Write("Choose Option: ");
            int choice = InputHelper.ReadInt();

            switch (choice)
            {
                case 1:
                    Console.Write("Title: ");
                    string title = InputHelper.ReadString();

                    Console.Write("Amount: ");
                    double amount = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Category: ");
                    string category = InputHelper.ReadString();

                    service.AddExpense(title, amount, category);
                    break;

                case 2:
                    service.ViewExpenses();
                    break;

                case 3:
                    Console.Write("Enter Expense ID to delete: ");
                    int id = InputHelper.ReadInt();
                    service.DeleteExpense(id);
                    break;

                case 4:
                    service.ShowTotalExpense();
                    break;

                case 5:
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid Choice");
                    break;
            }
        }
    }
}
