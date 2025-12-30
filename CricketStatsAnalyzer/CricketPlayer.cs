
namespace CricketStatsAnalyzer
{
    public class CricketPlayer
    {
        public int Rank { get; }
        public string Player { get; }
        public string Team { get; }
        private List<PerformanceMetric> PMetrics { get; }

        public CricketPlayer(int rank, string player, string team)
        {
            Rank = rank;
            Player = player;
            Team = team;
            PMetrics = new List<PerformanceMetric>();
        }

        public void AddPerformanceMetric(PerformanceMetric metric)
        {
            PMetrics.Add(metric);
        }

        public PerformanceMetric this[string metricName]
        {
            get
            {
                PerformanceMetric metric = PMetrics.FirstOrDefault(m => m.MetricName == metricName);
                return metric;
            }
        }

        //public Performance Performance =>
        //    this["ESPN Rating"].Score >= 80 ? Performance.Excellent :
        //    this["ESPN Rating"].Score >= 65 ? Performance.VeryGood :
        //    this["ESPN Rating"].Score >= 50 ? Performance.Good : Performance.Average;

        public Performance Performance
        {
            get
            {
                PerformanceMetric espnRating = PMetrics.FirstOrDefault(cp => cp.MetricName == "ESPN Rating");
                double espnRate = espnRating == null ? 0 : espnRating.Score;
                if (espnRate >= 800) return Performance.Excellent;
                else if (espnRate >= 700) return Performance.VeryGood;
                else if (espnRate >= 650) return Performance.Good;
                else return Performance.Average;
            }
        }
    }

}

