using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;

public class BudgetManager{
    Account _account = new Account();
    List<Budget> _budgets = new List<Budget>();
    Report _report = new Report();

    public BudgetManager(){

    }

    public void Run(){

    }
    public void DisplayMenu(){
        
    }
    public void AddIncome(){
        Transaction transaction = _account.NewTransaction("Income");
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
        _report.GenerateSummary(_account);
        _report.GenerateCategorySpending(_account);
        _report.GenerateReport(_account,_budgets);
    }
    public void SaveToFile(string name){
        using(StreamWriter outputFile = new StreamWriter(name)){

            // Save Budgets
            foreach(Budget budget in _budgets){
                outputFile.WriteLine($"BUDGET|{budget.GetCategory()}|{budget.GetLimit()}|{budget.GetAmountSpent()}");
            }

            // Save Transactions
            foreach(Transaction transaction in _account.GetTransactions()){

                string date = transaction.GetDate().ToString("O");

                if(transaction is RepeatExpense repeat){
                    outputFile.WriteLine($"REPEAT|{transaction.GetName()}|{transaction.GetCategory()}|{transaction.GetAmount().ToString(CultureInfo.InvariantCulture)}|{date}|{repeat.GetFrequency()}");
                }
                else if(transaction is Income){
                    outputFile.WriteLine($"INCOME|{transaction.GetName()}|{transaction.GetCategory()}|{transaction.GetAmount().ToString(CultureInfo.InvariantCulture)}|{date}");
                }
                else if(transaction is Expense){
                    outputFile.WriteLine($"EXPENSE|{transaction.GetName()}|{transaction.GetCategory()}|{transaction.GetAmount().ToString(CultureInfo.InvariantCulture)}|{date}");
                }
            }
        }
        Console.WriteLine("File Saved!");
    }
    public void OverrideFromFile(string name){
        List<Transaction> transactions = new List<Transaction>();

        _budgets.Clear();

        using(StreamReader inputFile = new StreamReader(name)){
            string line;

            while((line = inputFile.ReadLine()) != null){
                string[] parts = line.Split('|');

                if(parts[0] == "BUDGET"){
                    string category = parts[1];
                    double limit = double.Parse(parts[2], CultureInfo.InvariantCulture);
                    double spent = double.Parse(parts[3], CultureInfo.InvariantCulture);

                    Budget budget = new Budget(category, limit, spent);
                    _budgets.Add(budget);
                }
                else{
                    string type = parts[0];
                    string transactionName = parts[1];
                    string category = parts[2];
                    double amount = double.Parse(parts[3], CultureInfo.InvariantCulture);
                    DateTime date = DateTime.Parse(parts[4], null, DateTimeStyles.RoundtripKind);

                    if(type == "INCOME"){
                        transactions.Add(new Income(transactionName, category, amount, date));
                    }
                    else if(type == "EXPENSE"){
                        transactions.Add(new Expense(transactionName, category, amount, date));
                    }
                    else if(type == "REPEAT"){
                        int frequency = int.Parse(parts[5]);

                        transactions.Add(new RepeatExpense(transactionName, category, amount, frequency, date));
                    }
                }
            }
        }

        _account = new Account(transactions);

        Console.WriteLine("File Loaded!");
    }
}
