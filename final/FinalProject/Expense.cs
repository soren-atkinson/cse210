using System;
using System.Collections.Generic;

public class Expense : Transaction{
    
    public Expense(string name,string category, double amount) : base(name,category,amount){
    }

    public override double CalculateImpact(){
        return -_amount;
    }
}