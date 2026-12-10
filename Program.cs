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
        public static Ticket CreateTicket(List<Ticket> tickets, string title, string category, string priority)
        {
            Ticket ticket = new Ticket();
            ticket.Id = tickets.Count + 1;
            ticket.Title = title;
            ticket.Category = category;
            ticket.Priority = priority;
            ticket.Status = "Open";

            tickets.Add(ticket);
            return ticket;
        }

        static void Main(string[] args)
        {
            List<Ticket> tickets = new List<Ticket>();
            Console.WriteLine("Система обработки заявок службы поддержки запущена.");
        }
    }
}