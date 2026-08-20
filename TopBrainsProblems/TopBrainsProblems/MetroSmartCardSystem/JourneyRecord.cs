using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetroSmartCardSystem
{
    public class JourneyRecord
    {
        public int CardNumber;

        public int EntryStation;
        public int ExitStation;

        public long EntryTime;
        public long ExitTime;

        public double Fare;
    }
}
