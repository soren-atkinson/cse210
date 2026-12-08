using System;
using System.Collections.Generic;

public class Income : Transaction{

    public Income(string name,string category, double amount) : base(name,category,amount){
    }
    public Income(string name,string category, double amount, DateTime date) : base(name,category,amount,date){
    }

    public override double CalculateImpact(){
        return _amount;
    }
    
}