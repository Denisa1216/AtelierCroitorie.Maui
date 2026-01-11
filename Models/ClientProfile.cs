using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtelierCroitorie.Maui.Models
{
    public class ClientProfile
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }

        [MaxLength(100)]
        public string Nume { get; set; } = "";

        [MaxLength(120)]
        public string Email { get; set; } = "";

        [MaxLength(30)]
        public string Telefon { get; set; } = "";
    }
}
