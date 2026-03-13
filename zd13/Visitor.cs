using System;

namespace zd13
{
    public class Visitor
    {

        public string name;

        public static int totalVisitors = 0;

        // конструктор который вызывается в момент создания объекта 
        public Visitor(string name)
        {
            this.name = name;
            totalVisitors++;
        }

        // метод для получения инфо о конкретном посетителе
        public string PrintInfo()
        {
            return "Посетитель: " + name;
        }

        // статический метод который работает не с объектом, а со всем классом
        public static string ShowTotalVisitors()
        {
            return "Общее количество посетителей: " + totalVisitors;
        }
    }
}