using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace navigationcar
{
    public class NavigationFacade
    {
        private GpsModule _gps = new GpsModule();
        private TrafficService _traffic = new TrafficService();
        private RouteBuilder _routeBuilder = new RouteBuilder();

        public double CalculateTravelTime(double distance, double trafficFactor, double speedKmH = 60)
        {
            if (speedKmH <= 0)
                throw new DivideByZeroException("Скорость автомобиля должна быть больше нуля!");
            return (distance / speedKmH) * trafficFactor * 60;
        }

        public string StartTrip(string startPoint, string endPoint, out double timeInMinutes)
        {
            timeInMinutes = 0;
            _gps.PowerOn();
            double distance = _routeBuilder.CreateRoute(startPoint, endPoint);
            double traffic = _traffic.GetTrafficFactor();
            timeInMinutes = CalculateTravelTime(distance, traffic);
            return $"[GPS: Включен] Маршрут построен. Дистанция: {distance:F1} км. Пробки: x{traffic:F1}.";
        }

        public string StopTrip()
        {
            _gps.PowerOff();
            return "[GPS: Отключен] Навигационная система переведена в режим ожидания.";
        }
    }
}