using CommonServices.NpgDbEntities;

namespace CommonServices.Extension
{
    public static class EntityAggregationExtensions
    {
        public static CastIronOutput GetAverage(this List<CastIronOutput> data)
        {
            return new CastIronOutput
            {
                Si = data.Average(x => x.Si),
                Mn = data.Average(x => x.Mn),
                S = data.Average(x => x.S),
                P = data.Average(x => x.P),
                C = data.Average(x => x.C),
                Cr = data.Average(x => x.Cr),
                Ti = data.Average(x => x.Ti),
                V = data.Average(x => x.V),
                Ni = data.Average(x => x.Ni),
                Cu = data.Average(x => x.Cu),
                ChugunWeight = data.Sum(x => x.ChugunWeight)
            };
        }
    }
}
