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
            int maxId = 0;
            foreach (Ticket item in tickets)
            {
                if (item.Id > maxId)
                {
                    maxId = item.Id;
                }
            }

            Ticket ticket = new Ticket();
            ticket.Id = maxId + 1;
            ticket.Title = title.Trim();
            ticket.Category = category.Trim().ToLower();
            ticket.Priority = priority.Trim().ToLower();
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