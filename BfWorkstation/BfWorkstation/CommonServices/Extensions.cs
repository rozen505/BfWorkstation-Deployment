using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommonServices.SqlServerDbEntities;

namespace CommonServices
{
    public static class Extensions
    {
        public static DateTime RoundTime(this DateTime src, int minutes)
        {
            var newRoundMinuteValue = (src.Minute / minutes * minutes).ToString();
            var correctView = newRoundMinuteValue.Length == 2 ? newRoundMinuteValue : $"0{newRoundMinuteValue}";
            return DateTime.ParseExact($"{src:d} {src:HH}:{correctView}", "dd.MM.yyyy HH:mm", null);
        }

        public static double? GetAvgParameterValue<T>(this List<T> src, int parameterID) where T : IAvgValues
        {
            return src
                .Where(x => x.ParameterCode == parameterID)
                .Select(x => x.Value)
                .Average();
        }
    }
}
