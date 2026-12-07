using System;

public class Budget{
    
    string _category;
    double _limit;
    double _amountSpent;

    public Budget(string category,double limit, double spent){
        _category = category;
        _limit = limit;
        _amountSpent = spent;
    }

    public void AddExpense(Transaction transaction){
        if (transaction.GetCategory() == _category){
            _amountSpent += transaction.CalculateImpact();
        }
    }
    public void AddIncome(Transaction transaction){
        if (transaction.GetCategory() == _category){
            _limit += transaction.CalculateImpact();
        }
    }
    public double GetRemainingAmount(){
        return _limit - _amountSpent;
    }
    public bool IsOverLimit(){
        return _limit < _amountSpent;
    }
    public void DisplayBudget(){
        Console.WriteLine($"Category {_category}, Amount {_amountSpent}/{_limit}");
    }
    public string GetCategory(){
        return _category;
    }

}