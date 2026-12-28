using System;
using OpenTicker.Utilities.Enums;

namespace OpenTicker.Utilities.DashboardDtos
{
    public class TickerGraphData
    {
        public DateTime Date { get; set; }
        public Tuple<int, int>[] Results { get; set; }
    }
}