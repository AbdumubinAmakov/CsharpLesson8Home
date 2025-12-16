using System;
using System.Dynamic;
namespace ClassDemo;
public class Data
{
   private int _day;
   private int _month;
   private int _year; 

   public Data(){}

   public Data(int day)
    {
        _day=day;
    }
    public Data(int day, int month)
    {
        _day=day;
        _month=month;
    }
    public Data(int day, int month, int year)
    {
        _day=day;
        _month=month;
        _year=year;
    }
    public void SetData(int day, int month, int year)
    {
        
        _day=day;
        _month=month;
        _year=year;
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
    public string ToString()
    {
        return $"{_day}/{_month}/{_year}";
    }

}