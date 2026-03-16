using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OborudApp.Classes
{
    internal class StatusOfOrder
    {
        public static List<string> statusOfOrderList = new List<string>()
        {
            "Ожидание",
            "В процессе",
            "Доставляется",
            "Завершен",
        };
    }
}
