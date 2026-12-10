using System;
using System.Collections.Generic;

namespace HelpdeskSystem
{
    public class Ticket
    {
        public int Id;
        public string Title;
        public string Category;
        public string Priority;
        public string Status;
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Ticket> tickets = new List<Ticket>();
            Console.WriteLine("Система обработки заявок службы поддержки запущена.");
        }
    }
}