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
   // Создает новую заявку в системе поддержки, проверяет входные данные
        // и добавляет объект Ticket в список со статусом "Open".
        public static Ticket CreateTicket(List<Ticket> tickets, string title, string category, string priority)
        {
            if (tickets == null)
            {
                throw new ArgumentNullException("tickets", "Список заявок не создан.");
            }

            // Проверяем, что текст проблемы не пустой
            if (title == null || title.Trim() == "")
            {
                throw new ArgumentException("Описание заявки не может быть пустым.", "title");
            }

            // Проверяем и нормализуем категорию заявки
            string cleanCategory = "";
            if (category != null)
            {
                cleanCategory = category.Trim().ToLower();
            }
            if (cleanCategory == "")
            {
                throw new ArgumentException("Не указана категория обращения.", "category");
            }

            // Проверяем допустимое значение приоритета
            string cleanPriority = "";
            if (priority != null)
            {
                cleanPriority = priority.Trim().ToLower();
            }
            if (cleanPriority != "low" && cleanPriority != "medium" && cleanPriority != "high")
            {
                throw new ArgumentException("Приоритет должен быть: low, medium или high.", "priority");
            }

            // Находим максимальный Id среди существующих заявок для генерации нового номера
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
            ticket.Category = cleanCategory;
            ticket.Priority = cleanPriority;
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