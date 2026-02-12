using System;
using System.Collections.Generic;
using System.Linq;
using ExpenseTracker.Models;

namespace ExpenseTracker.Services
{
    internal class ExpenseService
    {
        private List<Expense> expenses = new List<Expense>();
        private int nextId = 1;

        // Add Expense
        public void AddExpense(string title, double amount, string category)
        {
            Expense expense = new Expense
            {
                Id = nextId++,
                Title = title,
                Amount = amount,
                Category = category,
                Date = DateTime.Now
            };

            expenses.Add(expense);
            Console.WriteLine("Expense Added Successfully!");
        }

        // View All Expenses
        public void ViewExpenses()
        {
            if (expenses.Count == 0)
            {
                Console.WriteLine("No expenses found.");
                return;
            }

            foreach (var expense in expenses)
            {
                Console.WriteLine($"ID: {expense.Id} | {expense.Title} | ₹{expense.Amount} | {expense.Category} | {expense.Date}");
            }
        }

        // Delete Expense
        public void DeleteExpense(int id)
        {
            var expense = expenses.FirstOrDefault(e => e.Id == id);

            if (expense != null)
            {
                expenses.Remove(expense);
                Console.WriteLine("Expense Deleted Successfully!");
            }
            else
            {
                Console.WriteLine("Expense Not Found.");
            }
        }

        // Get Total Expense
        public void ShowTotalExpense()
        {
            double total = expenses.Sum(e => e.Amount);
            Console.WriteLine($"Total Expense: ₹{total}");
        }
    }
}
