using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_3
{
    using System;

    class HiringDate
    {
        private int day { get; set; }
        private int month { get; set; }
        private int year { get; set; }

        public int Day
        {
            get => day;
            set { day = value > 0 && value <= 31 ? value : 1; }
        }
        public int Month
        {
            get => month;
            set { month = value > 0 && value < 31 ? value : 1; }
        }
        public int Year
        {
            get => year;
            set { year = value >= 2000 && value < DateTime.UtcNow.Year - 5 ? value : 2000; }
        }
        public HiringDate(int day, int month, int year)
        {
          this.day = day;
          this.month = month;
          this.year = year;
        }

        public HiringDate()
        {
        }

        public override string ToString()
        {
            return $"{day:D2}/{month:D2}/{year}";
        }
    }
}


