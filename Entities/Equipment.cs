using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Equipment
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Category { get; set; } 
        public double DailyPrice { get; set; } // מחיר השכרה ליום
        public bool IsAvailable { get; set; } // האם הציוד פנוי כרגע במלאי
    }
}
