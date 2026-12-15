using System.Runtime.InteropServices;

namespace Work2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Task1(); // კალკულატორი
            Task2(); // ლუწი თუ კენტი
            Task3(); // სრულწლოვანების შემოწმება
            Task4(); // სამი რიცხვიდან უდიდესის პოვნა
            Task5(); // სტუდენტის შეფასება 
            Task6(); // ფასდაკლების სისტემა
            Task7(); // მარტივი ავტორიზაციის სისტემა 
            Task8(); // კვირის დღეები
            Task9(); // მარტივი საბანკო სისტემა 
            Task10(); // კინოთეატრის ბილეთების სისტემა
        }


        static void Task1() // კალკულატორი
        {
            Console.WriteLine("enter first number");
            double firstnum = double.Parse(Console.ReadLine());

            Console.WriteLine("enter second number");
            double secondnum = double.Parse(Console.ReadLine());

            Console.WriteLine($"Addition: {firstnum + secondnum}");
            Console.WriteLine($"Subtraction: {firstnum - secondnum}");
            Console.WriteLine($"Multiplication: {firstnum * secondnum}");
            Console.WriteLine($"Division: {firstnum / secondnum}");
        }


        static void Task2() // ლუწი თუ კენტი
        {
            Console.WriteLine("enter number");
            int num = int.Parse(Console.ReadLine());
            if (num % 2 == 0)
            {
                Console.WriteLine("even");
            }
            else
            {
                Console.WriteLine("odd");
            }
        }


        static void Task3() // სრულწლოვანების შემოწმება
        {
            Console.WriteLine("your age?");
            byte age = byte.Parse(Console.ReadLine());
            if (age >= 18)
            {
                Console.WriteLine("You are an adult");
            }
            else
            {
                Console.WriteLine("You are a minor");
            }
        }


        static void Task4() // სამი რიცხვიდან უდიდესის პოვნა
        {
            Console.WriteLine("enter first number");
            int num1 = int.Parse(Console.ReadLine());

            Console.WriteLine("enter second number");
            int num2 = int.Parse(Console.ReadLine());

            Console.WriteLine("enter third number");
            int num3 = int.Parse(Console.ReadLine());

            if (num1 >= num2)
            {
                num2 = num1;
            }
            if (num2 >= num3)
            {
                Console.WriteLine($"Largest number:{num2}");
            }
            else
            {
                Console.WriteLine($"Largest number:{num3}");
            }

        }


        static void Task5() // სტუდენტის შეფასება 
        {
            Console.WriteLine("enter score");
            int score = int.Parse(Console.ReadLine());
            if (score >= 90 && score <= 100) { Console.WriteLine("A"); }
            else
                if (score >= 80 && score <= 89) { Console.WriteLine("B"); }
                else
                    if (score >= 70 && score <= 79) { Console.WriteLine("C"); }
                    else
                        if (score >= 50 && score <= 69) { Console.WriteLine("D"); }
                        else
                            if (score >= 0 && score <= 49) { Console.WriteLine("F"); }
                            else { Console.WriteLine("Invalid score"); }
        }


        static void Task6() // ფასდაკლების სისტემა  
        {
            Console.WriteLine("product price:");
            double price = double.Parse(Console.ReadLine());

            Console.WriteLine("Is VIP:");
            bool isVip = bool.Parse(Console.ReadLine());

            if (isVip) { Console.WriteLine($"Discount: 20%  Final price: {price - (price / 100 * 20)} GEL"); }
            else
                if (!isVip && price > 100) { Console.WriteLine($"Discount: 10%  Final price: {price - (price / 100 * 10)} GEL"); }
                else
                {
                    Console.WriteLine($"No discount. price: {price}");
                }
        }


        static void Task7() // მარტივი ავტორიზაციის სისტემა 
        {
            Console.WriteLine("enter Username:");
            string username = Console.ReadLine();

            Console.WriteLine("enter Password:");
            string pass = Console.ReadLine();

            if (username == "admin" && pass == "12345")
            {
                Console.WriteLine("Login successful");
            }
            else
            {
                Console.WriteLine("Invalid username or password");
            }
        }


        static void Task8() // კვირის დღეები
        {
            Console.WriteLine("enter number 1-7");
            int number = int.Parse(Console.ReadLine());
            switch (number)
            {
                case 1: Console.WriteLine("Monday");
                    break;
                case 2: Console.WriteLine("Tuesday");
                    break ; 
                case 3: Console.WriteLine("Wednesday");
                    break;
                case 4: Console.WriteLine("Thursday");
                    break;
                case 5: Console.WriteLine("Friday");
                    break;
                case 6: Console.WriteLine("Saturday");
                    break;
                case 7: Console.WriteLine("Sunday");
                    break;
                default: Console.WriteLine("Invalid day");
                    break;
            }
        }


        static void Task9() // მარტივი საბანკო სისტემა
        {
            Console.WriteLine("choose operation: 1. Check balance, 2. Deposit, 3. Withdraw");
            int oper = int.Parse(Console.ReadLine());
            double amount = default;
            double balance = 1000;
            if (oper < 1 || oper > 3) { Console.WriteLine("Invalid operation"); }      
            else if (oper != 1)
            {
                Console.WriteLine("Enter amount:");
                amount = double.Parse(Console.ReadLine());
            }
            switch (oper)
            {
                case 1: 
                    Console.WriteLine($"balance: {balance}");
                    break;
                case 2:
                    Console.WriteLine($"New balance: {balance + amount}");
                    break;
                case 3:
                    if (amount > balance) { Console.WriteLine("Insufficient balance"); }
                    else { Console.WriteLine($"New balance: {balance - amount}"); }
                    break;
            }
        }


        static void Task10() //კინოთეატრის ბილეთების სისტემა
        {
            Console.WriteLine("Enter age:");        
            byte age = byte.Parse(Console.ReadLine());

            Console.WriteLine("Ticket price:");
            double tktPrice = double.Parse(Console.ReadLine());

            if (age > 0 && age < 6) { Console.WriteLine("final price: Free"); }
            else if (age >= 7 && age <= 17) { Console.WriteLine($"Ticket price: {tktPrice} GEL, Discount: 50 %, Final price: {tktPrice - (tktPrice / 100 * 50)} GEL"); }
            else if (age >= 18)
            {
                Console.WriteLine("Are you a student? false or true");
                bool isStudent = bool.Parse(Console.ReadLine());
                if (isStudent)
                {
                    Console.WriteLine($"Ticket price: {tktPrice} GEL, Discount: 20 %, Final price: {tktPrice - (tktPrice / 100 * 20)} GEL");
                }
                else { Console.WriteLine($"Ticket price: {tktPrice}"); }
            }
        }
    }
}
