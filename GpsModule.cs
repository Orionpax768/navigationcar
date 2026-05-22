using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace navigationcar
{
    public class GpsModule
    {
        public bool IsEnabled { get; private set; }
        public void PowerOn() { IsEnabled = true; }
        public void PowerOff() { IsEnabled = false; }
    }
}