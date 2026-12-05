using System.Collections.ObjectModel;
using System.Linq;
using DTOs;

namespace MyProjectWPF
{
    public static class ClientsData
    {
        public static ObservableCollection<ClientDTO> Clients { get; } = new ObservableCollection<ClientDTO>
        {
            new ClientDTO { Id = 1, FirstName = "דנה", LastName = "כהן", Phone = "050-1234567", FullName = "דנה כהן" },
            new ClientDTO { Id = 2, FirstName = "יוסי", LastName = "לוי", Phone = "052-7654321", FullName = "יוסי לוי" },
            new ClientDTO { Id = 3, FirstName = "רחל", LastName = "מזרחי", Phone = "054-1112233", FullName = "רחל מזרחי" },
            new ClientDTO { Id = 4, FirstName = "אבי", LastName = "ביטון", Phone = "053-9988776", FullName = "אבי ביטון" }
        };

        public static int GetNextId()
        {
            if (Clients.Count == 0)
            {
                return 1;
            }
            return Clients.Max(c => c.Id) + 1;
        }
    }
}