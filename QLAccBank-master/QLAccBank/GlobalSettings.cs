using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLAccBank
{
    public static class GlobalSettings
    {
        public static string CustomerFile { get; } = @"D:\OOP\QLAccBank-master\QLAccBank-master\QLAccBank\Data\customer.csv";
        public static string BankAccountFile { get; } = @"D:\OOP\QLAccBank-master\QLAccBank-master\QLAccBank\Data\bankaccount.csv";
        public static string HistoryTransationFile { get; } = @"D:\OOP\QLAccBank-master\QLAccBank-master\QLAccBank\Data\historytransation.csv";
        //public static string _Path = AppDomain.CurrentDomain.BaseDirectory;        
    }
}
