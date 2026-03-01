using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace ChemApp
{
    public class ChemicalLog
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Name { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public string Notes { get; set; }

        public double Bleach { get; set; }
        public double Salt { get; set; }
        public double Chlorine { get; set; }
        public double ChlorineAdded { get; set; }
        public double PH { get; set; }
        public double Renew { get; set; }
        public double SpaUp { get; set; }
        public double SpaDown { get; set; }

        public bool FoamDown { get; set; }
        public bool Clarify { get; set; }
        public bool MetalGon { get; set; }
        public bool AddedWater { get; set; }

        public string FilterAction { get; set; }

        public bool IsSynced { get; set; } = false;

        public string? RemoteId { get; set; }

        public string? Technician { get; set; }
    }


}
