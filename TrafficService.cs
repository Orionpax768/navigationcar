using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace navigationcar
{
    public class TrafficService
    {
        public double GetTrafficFactor()
        {
            Random rand = new Random();
            if (rand.Next(1, 11) == 10)
                throw new Exception("Ошибка подключения к серверу пробок! Проверьте интернет-соединение.");
            return rand.Next(1, 10);
        }
    }
}