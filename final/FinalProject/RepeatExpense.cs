using System;
using System.Collections.Generic;

public class RepeatExpense : Expense{
    
    int _frequency;
    
    public RepeatExpense(string name,string category, double amount, int frequency) : base(name,category,amount){
        _frequency = frequency;
    }
    public RepeatExpense(string name,string category, double amount, int frequency, DateTime date) : base(name,category,amount,date){
        _frequency = frequency;
    }

    public override string GetString(){
        return $"{_name}, {_category}: ${_amount}: every {_frequency} days: {_date}";
    }
    public int GetFrequency(){
    return _frequency;
}
}