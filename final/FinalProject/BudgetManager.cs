using System;
using System.Collections.Generic;
using System.Transactions;

public class BudgetManager{
    Account _account;
    List<Budget> _budgets = new List<Budget>();
    Report _report;

    public BudgetManager(){

    }

    public void Run(){

    }
    public void DisplayMenu(){
        
    }
    public void AddIncome(){
        Transaction transaction = _account.NewTransaction("Income");
        foreach(Budget budget in _budgets){
            budget.AddIncome(transaction);
        }
    }
    public void AddExpense(){
        Transaction transaction = _account.NewTransaction("Expense");
        foreach(Budget budget in _budgets){
            budget.AddExpense(transaction);
        }
    }
    public void AddRecuringExpense(){
        Transaction transaction = _account.NewTransaction("Repeat");
        foreach(Budget budget in _budgets){
            budget.AddExpense(transaction);
        }
    }
    public void ViewTransactions(){
        foreach(Transaction transaction in _account.GetTransactions()){
            Console.WriteLine(transaction.GetString());
        }
    }
    public void ViewBalance(){
        Console.WriteLine($"Balance: ${_account.CalculateBalance()}");
    }
    public void ManageBudgets(){
        Console.WriteLine("Would you like to:");
        Console.WriteLine("1.Create New Budget");
        Console.WriteLine("2.Delete Budget");
        Console.WriteLine("3.View Budgets");
        Console.Write("Please Input Here: ");
        int choice = int.Parse(Console.ReadLine());
        if(choice == 1){
            Console.Write("What is the Category of the Budget? ");
            string category = Console.ReadLine();
            Console.Write("What is the limit of the Budget");
            double limit = double.Parse(Console.ReadLine());
            Budget budget = new Budget(category,limit,0);
            _budgets.Add(budget);
        }
        else if(choice == 2){
            Console.Write("What Category Budget would you like to delete? ");
            Budget foundBudget = null;
            string category = Console.ReadLine();
            foreach(Budget budget in _budgets){
                if(budget.GetCategory() == category){
                    foundBudget = budget;
                    break;
                }
            }
            if(foundBudget != null){
                _budgets.Remove(foundBudget);
                    Console.WriteLine("Budget Deleted");
            }
            else{
                Console.WriteLine("Invalid Budget");
            }
            
        }
        else if(choice == 3){
            foreach(Budget budget in _budgets){
                budget.DisplayBudget();
            }
        }
        else{
            Console.WriteLine("Incorrect Input. Please input a 1, a 2, or a 3.");
        }
    }
    public void ViewReport(){
        
    }
    public void SaveToFile(){
        
    }
    public void OverrideFromFile(){

    }
}