using System;

namespace task;

public class Date
{
    public int _day{get; set;}
    public int _month{get; set;}
    public int _year{get; set;}
    public Date(int a, int b, int c)
    {
        _day = a;
        _month = b;
        _year = c;
    }
    public void SetDate(int a, int b, int c)
    {
        _day = a;
        _month = b;
        _year = c;
    }
    public int GetDay()
    {
        return _day;
    }
    public int GetMonth()
    {
        return _month;
    }
    public int GetYear()
    {
        return _year;
    }
    public override string ToString()
    {
        return $"{_day:D2}/{_month:D2}/{_year}";
    }
}

