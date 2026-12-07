using System;
using System.Collections.Generic;

public class Account{
    List<Transaction> _transactions = new List<Transaction>();

    public Account(){

    }
    public Account(List<Transaction> transactions){
        _transactions = transactions;
    }

    public Transaction NewTransaction(string type){
        Console.Write("What is the name of the Transaction? ");
        string name = Console.ReadLine();
        Console.Write("What is the name of the Category ");
        string category = Console.ReadLine();
        Console.Write("What is the amount? ");
        double amount = double.Parse(Console.ReadLine());
        int frequency = 0;
        if(type == "Repeat"){
            Console.Write("How often is it paid? (In Days) ");
            frequency = int.Parse(Console.ReadLine());
        }
        Transaction transaction = null;
        if(type == "Expense"){
            transaction = new Expense(name,category,amount);
        }
        else if(type == "Income"){
            transaction = new Income(name,category,amount);
        }
        else if (type == "Repeat"){
            transaction = new RepeatExpense(name,category,amount,frequency);
        }
        else{
            Console.WriteLine("Invalid Transaction");
            return null;
        }
        _transactions.Add(transaction);
        return transaction;
    }

    public double CalculateBalance(){
        double amount = 0;
        foreach(Transaction transaction in _transactions){
                amount += transaction.CalculateImpact();
        }
        return amount;
    }
    public double GetTotalIncome(){
        double amount = 0;
        foreach(Transaction transaction in _transactions){
            if(transaction is Income income){
                amount += income.CalculateImpact();
            }
        }
        return amount;
    }
    public double GetTotalExpense(){
        double amount = 0;
        foreach(Transaction transaction in _transactions){
            if(transaction is Expense expense){
                amount += expense.CalculateImpact();
            }
        }
        return amount;
    }
    public List<Transaction> GetTransactions(){
        return _transactions;
    }
}