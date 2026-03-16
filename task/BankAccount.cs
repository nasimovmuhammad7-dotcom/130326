using System;

namespace task;

public class BankAccount
{
    public int _account{get;}
    public decimal _balanse{get; set;}
    public string _ownername{get; private set;}
    public bool isFrozen{get; private set;}
    public BankAccount(int a, decimal b, string c)
    {
        _account = a;
        _balanse = b;
        _ownername = c;
        isFrozen = false;

    }
    public void Deposit(decimal amount)
    {
        if (isFrozen)
        {
            Console.WriteLine("Ҳисоб махкам аст. Амалиёт иҷозат нест.");
            return;
        }
        if (amount <= 0)
        {
            Console.WriteLine("Маблағ бояд мусбат бошад.");
            return;
        }

        _balanse += amount;
        Console.WriteLine($"Ба ҳисоб {amount} илова шуд. Бақия: {Balance}");
    }
    public void FreezeAccount()
    {
        isFrozen = true;
        Console.WriteLine("Ҳисоб махкам карда шуд.");
    }

    public void UnfreezeAccount()
    {
        isFrozen = false;
        Console.WriteLine("Ҳисоб боз кушода шуд.");
    }
    public void Withdraw(decimal amount)
    {
        if (isFrozen)
        {
            Console.WriteLine("Ҳисоб махкам аст.");
            return;
        }

        if (amount <= 0)
        {
            Console.WriteLine("Маблағ бояд мусбат бошад.");
            return;
        }

        if (amount > _balanse)
        {
            Console.WriteLine("Маблағ нокифоя аст.");
            return;
        }

        _balanse -= amount;
        Console.WriteLine($"Аз ҳисоб {amount} гирифта шуд. Бақия: {Balance}");
    }

    public void FreezeAccount()
    {
        isFrozen = true;
        Console.WriteLine("Ҳисоб махкам карда шуд.");
    }

    public void UnfreezeAccount()
    {
        isFrozen = false;
        Console.WriteLine("Ҳисоб боз кушода шуд.");
    }

}
