using System.ComponentModel.Design;

namespace banking_application
{
    //internal class Program
    //{
    //    static void Main(String[] args)


    //    {
    //        ShowWellconme();
    //        Menu();
    //        Acountdetails();

    //    }

    //    static void ShowWellconme()
    //    {
    //        Console.WriteLine("---Wellcome to the bank---");
    //    }

    //    static void Menu()

    //    {
    //        Console.WriteLine("== Banking menu ==");
    //        Console.WriteLine("1.Account details");
    //        Console.WriteLine("2.Deposit");
    //        Console.WriteLine("3.Withdrawals");
    //        Console.WriteLine("4. Exit");
    //    }

    //    static void Acountdetails()
    //    {
    //        Console.WriteLine("== Acountdetails ==");
    //        Console.WriteLine("Account holder name :");
    //        Console.WriteLine("Account number :");
    //        Console.WriteLine("Account branch :");
    //        Console.WriteLine("Account balance :");

    //    }


    //    static double Deposit(double amount, double balance)
    //    {
    //        balance += amount;
    //        return balance;

    //    }

    //    static double Withdrawal(double amount, double balance)
    //    {
    //        balance -= amount;
    //        return balance;
    //    }


    class Bankaccount
    {
        public string? Accontholder;
        public int Accountnumber;
        public double AccountBalance;
    }

    class Program
    {
        static void Main()
        {
            Bankaccount bankaccount = new Bankaccount();

            bankaccount.Accontholder = "George";
            bankaccount.Accountnumber = 3546778;
            bankaccount.AccountBalance = 1000;

            Console.WriteLine("Accontholder :" +  bankaccount.Accontholder); 
            Console.WriteLine("Accountnumber :" + bankaccount.Accountnumber); 
            Console.WriteLine("Balance :" + bankaccount.AccountBalance);
        }

          
    }
    
}
        

















        //static void Main(string[] args)
        //{
            //            Console.WriteLine(" HNB bank");
            //            Console.WriteLine("==========================");
            //            Console.WriteLine("Wellcome to the HNB bank");
            //            Console.WriteLine("--------------------------");


            //Console.WriteLine(" HNB bank");
            //Console.WriteLine("==========================");
            //Console.WriteLine("Wellcome to the HNB bank");
            //Console.WriteLine("--------------------------");



            ////Console.WriteLine("Enter your name: ");
            ////string name = Console.ReadLine();
            ////Console.WriteLine("Hello, " + name);

            //Console.Clear();

            //Console.WriteLine("Enter the opening balance: ");
            //decimal openingBalance = Convert.ToDecimal(Console.ReadLine());

            //Console.WriteLine($"Opening Balance  : {openingBalance.ToString("F2")}");

            //string accountHolder = "George";

            //Console.WriteLine("Account Holder Name: " + accountHolder);


            //string accountnumber = "52367453685";

            //Console.WriteLine("Account number: " + accountnumber);






    //        decimal Balance = 1000;

    //        while (true)
    //        {

    //            Console.WriteLine("=== Banking System Menu ===");
    //            Console.WriteLine("1. View Account");
    //            Console.WriteLine("2. Check Balance");
    //            Console.WriteLine("3. Deposit");
    //            Console.WriteLine("4. Withdraw");
    //            Console.WriteLine("5. Exit");

    //            Console.Write("Select a menu : ");



    //            int menu = Convert.ToInt32(Console.ReadLine());

    //            switch (menu)
    //            {

    //                case 1:
    //                    Console.WriteLine("--- View Account ---");
    //                    break;

    //                case 2:
    //                    Console.WriteLine("--- Check balance ---");




    //                    break;


    //                case 3:
    //                    Console.WriteLine("--- Deposit ---");
    //                    Console.WriteLine("Enter the deposit ammount");


    //                    decimal deposit = Convert.ToDecimal(Console.ReadLine());
    //                    if (deposit > 0)
    //                    {
    //                        Console.WriteLine("vaild deposit ammount");
    //                        Balance = Balance + deposit;
    //                        Console.WriteLine(Balance);

    //                    }

    //                    else
    //                    {
    //                        Console.WriteLine("invalid ammount");
    //                    }


    //                    break;

    //                case 4:
    //                    Console.WriteLine("--- Withdraw ---");
    //                    Console.WriteLine("Enter Withdrawal amount");

    //                    decimal withdrawal = Convert.ToDecimal(Console.ReadLine());

    //                    //if (withdrawal > 0)
    //                    //{
    //                    //    Console.WriteLine("valid withdrawal ammount");
    //                    //}



    //                    if (Balance >= withdrawal)
    //                    {
    //                        Balance = Balance - withdrawal;

    //                        Console.WriteLine("withdrawal succusfully");
    //                        Console.WriteLine("update balance :" + Balance);
    //                    }

    //                    else
    //                    {
    //                        Console.WriteLine("invaild withdrawal ammount");
    //                    }


    //                    break;



    //                case 5:
    //                    Console.WriteLine("--- Exit---");
    //                    break;

    //            }

                

    //        }
    //    }
    //}
//}





//        Console.WriteLine("select the number");
//int choice = Convert.ToInt32(Console.ReadLine());

//if (choice == 1)
//{
//    Console.WriteLine("Account details");
//    Console.WriteLine("Account holder : George");
//    Console.WriteLine("Account number : 654574");



//}

//if (choice == 2)
//{
//    decimal balance = 1000.00M;
//    Console.WriteLine(balance);
//            }

//if (choice == 3)
//{
//    Console.WriteLine("deposit process");
//}

//if (choice == 4)
//{
//    Console.WriteLine("Withdrawal process");
//}

//if (choice > 7)
//{
//    Console.WriteLine("invalid choice !!");
//}











//Console.WriteLine("Enter your name");
// string name = Console.ReadLine();

// Console.WriteLine("Hello"+" " + name);