using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialCalculator
{
    public static class FinancialCalculate
    {
        // Overload 1
        public static double CalculateCompoundInterest(double principal,double rate,int time,int compoundingFrequency)
        {
            return principal * Math.Pow(1 + rate / compoundingFrequency, compoundingFrequency * time);


        }

        // Overload 2
        public static double CalculateCompoundInterest(double principal, double rate, int time)
        {
            return CalculateCompoundInterest(principal,rate,time,1);
        }

        // Overload 3
        public static double CalculateCompoundInterest(double principal, double rate)
        {
            return CalculateCompoundInterest(principal,rate,1,1);
        }
    }
}
