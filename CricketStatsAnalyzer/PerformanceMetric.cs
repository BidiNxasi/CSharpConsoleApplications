using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CricketStatsAnalyzer
{
    public class PerformanceMetric
    {
        public string MetricName { get; }
        public double Score { get; }

        public PerformanceMetric(string metricName, double score)
        {
            MetricName = metricName;
            Score = score;
        }

    }
}
