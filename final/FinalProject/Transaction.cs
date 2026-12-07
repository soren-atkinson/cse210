using System;
using System.Collections.Generic;

public abstract class Transaction{
    protected string _name;
    protected double _amount;
    protected DateTime _date;
    protected string _category;

    protected Transaction(string name,string category, double amount){
        _name = name;
        _category = category;
        _amount = amount;
        _date = DateTime.Now;
    }

    public virtual string GetString(){
        return $"{_name}, {_category}: {_amount} : {_date}";
    }

    public abstract double CalculateImpact();
    
    public string GetCategory(){
        return _category;
    }
}