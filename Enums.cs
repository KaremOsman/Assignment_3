using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_3
{
    internal class Enums
    {
        public enum Gender
        {
            Male = 0,
            M = 0,
            Female = 1,
            F = 1
        }

        [Flags]
        public enum  Permissions
        {
            Guest= 1,
            Developer = 2,
            Secretary = 4,
            DBA = 8,  //Database Administrator
            SecurityOfficer = 16

        }
    }
}
