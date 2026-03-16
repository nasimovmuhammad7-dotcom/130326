using task;

// Book b = new Book("Агар ҷавонӣ медонист…", "Башир Усмон", 2019);
// Console.WriteLine(b.Getinfo());

// if (b.IsPublishedRecently())
//     Console.WriteLine("Ин китоб нисбатан нав аст.");
// else
//     Console.WriteLine("Ин китоб кӯҳна аст.");

// Console.Write("Radius-ро ворид кунед: ");
// double r = Convert.ToDouble(Console.ReadLine());

// task 2

// Circle c = new Circle(r);

// Console.WriteLine("Radius: " + c.GetRadius());
// Console.WriteLine("Area: " + c.GetArea());
// Console.WriteLine("Diameter: " + c.GetDiameter());
// Console.WriteLine("Circumference: " + c.GetCircumference());

// Task 3
// Date date = new Date(1, 12, 2023);

// Console.WriteLine(date.ToString());

// date.SetDate(12, 11, 2024);

// Console.WriteLine(date.ToString());

//Task 4
BankAccount account = new BankAccount(1, 1000, "Ali Karimov");

    account.Deposit(500);
    account.Withdraw(200);

    account.FreezeAccount();
    account.Deposit(100);

    account.UnfreezeAccount();
    account.Withdraw(300);