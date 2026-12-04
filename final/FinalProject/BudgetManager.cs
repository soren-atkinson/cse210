using System;
using System.Collections.Generic;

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
        _account.NewTransaction("Income");
    }
    public void AddExpense(){
        _account.NewTransaction("Expense");
    }
    public void AddRecuringExpense(){
        _account.NewTransaction("Repeat");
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
        
    }
    public void ViewReport(){
        
    }
    public void SaveToFile(){
        
    }
    public void OverrideFromFile(){

    }
}