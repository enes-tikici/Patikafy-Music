using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patikafy_Music
{
    public class Singer
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public int Year { get; set; }
        public int Sales { get; set; }

        public Singer(string name, string type, int year, int sales)
        {
            Name = name;
            Type = type;
            Year = year;
            Sales = sales;
        }
    }
}

    
