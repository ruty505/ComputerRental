using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Rental
    {
        [Key] 
        public int  Id { get; set; }
        [ForeignKey("Client")]
        public int? ClientId { get; set; } // מזהה הלקוח שלקח את הציוד
        [ForeignKey("Equipment")]
        public int? EquipmentId { get; set; } // מזהה הציוד המושכר
        public DateTime StartDate { get; set; } // תאריך לקיחת הציוד
        public DateTime EndDate { get; set; } // תאריך החזרה מתוכנן או בפועל
    }
}
