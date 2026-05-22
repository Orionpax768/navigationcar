using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace navigationcar
{
    public class RouteBuilder
    {
        public double CreateRoute(string from, string to)
        {
            if (from == null || to == null)
                throw new ArgumentNullException("Точки отправления и прибытия не могу быть пустыми!");
            Random rand = new Random();
            rand.Next(1, 150);
            return rand.Next(1, 150);
        }
    }
}