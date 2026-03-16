using System;

namespace task;

public class Book
{
    public string _title{get; set;}
    public string _author{get; set;}
    public int _year{get; set;}
    public Book(string title, string author, int year)
    {
        _title = title;
        _author = author;
        _year = year;
    }
    public string Getinfo()
    {
        return $"Title: {_title}, Муаллиф: {_author}, Соли нашр: {_year}";
    }
    public bool IsPublishedRecently()
    {
        return _year > 2010;
    }
}
