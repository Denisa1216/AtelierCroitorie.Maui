using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtelierCroitorie.Maui.Models
{
    public class ProdusMobile
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }

        public int ComandaID { get; set; }   

        [MaxLength(80)]
        public string Tip { get; set; } = ""; 

        [MaxLength(120)]
        public string Dimensiuni { get; set; } = ""; 
    }
}
