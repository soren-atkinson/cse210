using System;
using System.Collections.Generic;
using System.Transactions;

public class Report{


    public Report(){}
    
    public void GenerateReport(Account account, List<Budget> budgets){
        List<Transaction> transactions = account.GetTransactions();
        Console.WriteLine("");
        Console.WriteLine("Budgets:");
        foreach(Budget budget in budgets){
            budget.DisplayBudget();
        }
        Console.WriteLine("");
        Console.WriteLine("Income:");
        foreach(Transaction transaction in transactions){
            if(transaction is Income){
                Console.WriteLine(transaction.GetString());
            }
        }
        Console.WriteLine("");
        Console.WriteLine("Expense:");
        foreach(Transaction transaction in transactions){
            if(transaction is Expense){
                Console.WriteLine(transaction.GetString());
            }
        }
    }
    public void GenerateSummary(Account account){
        double Income = account.GetTotalIncome();
        double Expense = account.GetTotalExpense();
        double Balance = account.CalculateBalance();
        Console.WriteLine($"Income: {Income}");
        Console.WriteLine($"Expense: {Expense}");
        Console.WriteLine($"Total: {Balance}");
    }
    public void GenerateCategorySpending(Account account){
        List<Transaction> transactions = account.GetTransactions();
        Dictionary<string, double> categorySpending = new Dictionary<string, double>();
        foreach(Transaction transaction in transactions){
            if(transaction is Expense){
                string category = transaction.GetCategory();
                double amount = transaction.GetAmount();

                if(categorySpending.ContainsKey(category)){
                    categorySpending[category] += amount;
                }
                else{
                    categorySpending.Add(category, amount);
                }
            }
        }

        Console.WriteLine("Category Spending:");
        foreach(var category in categorySpending){
            Console.WriteLine($"{category.Key}: ${category.Value}");
        }
    }
    }
