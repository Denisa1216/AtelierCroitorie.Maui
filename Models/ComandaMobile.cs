using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtelierCroitorie.Maui.Models
{
    public class ComandaMobile
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }

        [MaxLength(120)]
        public string ClientEmail { get; set; } = "";

        [MaxLength(250)]
        public string Descriere { get; set; } = "";

        public DateTime DataLivrare { get; set; } = DateTime.Today.AddDays(7);

        [MaxLength(30)]
        public string Status { get; set; } = "Noua";
    }
}
