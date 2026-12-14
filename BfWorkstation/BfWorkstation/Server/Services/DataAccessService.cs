using AutoMapper;
using CommonServices.DbContexts;
using CommonServices.NpgDbEntities;
using Microsoft.EntityFrameworkCore;
using Server.DTOs;
using Server.DTOs.ASU;
using Server.DTOs.CastIron;
using Server.DTOs.Slag;
using Server.Models;
using System.Reflection;

namespace Server.Services
{
    public class DataAccessService
    {
        private readonly NpgContext _npgContext;
        private readonly IMapper _mapper;

        public DataAccessService(NpgContext npgContext, IMapper mapper)
        {
            _npgContext = npgContext;
            _mapper = mapper;
        }

        public async Task<List<Furnance>> GetFurnances()
        {
            return await _npgContext.Furnances.ToListAsync();
        }

        public async Task<List<AvgDataPerFurnance>> GetAsuData(FurnaceDateFilter filter)
        {
            var query = _npgContext.AvgFurnancesData
                .Where(x => x.StartedAt >= filter.From && x.FurnanceID == filter.FurnanceNumber)
                .AsQueryable();

            if (filter.ExcludedDates != null)
                query = query.Where(x => !filter.ExcludedDates.Contains(DateOnly.FromDateTime(x.StartedAt.Date))).AsQueryable();

            if (filter.To != null)
                query = query.Where(x => x.StartedAt < filter.To).AsQueryable();

            var data = await query.ToListAsync();

            return data;
        }

        public async Task<List<CastIronOutput>> GetCastIronData(FurnaceDateFilter filter)
        {
            var query = _npgContext.CastIronOutputs
                .Where(x => x.StartedAt >= filter.From && x.FurnanceNumber == filter.FurnanceNumber)
                .AsQueryable();

            if (filter.ExcludedDates != null)
                query = query.Where(x => !filter.ExcludedDates.Contains(DateOnly.FromDateTime(x.StartedAt.Date))).AsQueryable();

            if (filter.To != null)
                query = query.Where(x => x.StartedAt < filter.To).AsQueryable();

            var data = await query.ToListAsync();

            return data;
        }

        public async Task<List<SlagOutput>> GetSlagData(FurnaceDateFilter filter)
        {
            var query = _npgContext.SlagOutputs
                .Where(x => x.StartedAt >= filter.From && x.FurnanceNumber == filter.FurnanceNumber)
                .AsQueryable();

            if (filter.ExcludedDates != null)
                query = query.Where(x => !filter.ExcludedDates.Contains(DateOnly.FromDateTime(x.StartedAt.Date))).AsQueryable();

            if (filter.To != null)
                query = query.Where(x => x.StartedAt < filter.To).AsQueryable();

            var data = await query.ToListAsync();

            return data;
        }

        #region -- Average data

        public async Task<AvgDataPerFurnance> GetAvgAsuData(FurnaceDateFilter filter)
        {
            var data = await GetAsuData(filter);
            var result = _mapper.Map<AvgDataPerFurnance>(data);

            return result;
        }

        public async Task<CastIronOutput> GetAvgCastIronData(FurnaceDateFilter filter)
        {
            var data = await GetCastIronData(filter);
            var result = _mapper.Map<CastIronOutput>(data);

            return result;
        }

        public async Task<SlagOutput> GetAvgSlagData(FurnaceDateFilter filter)
        {
            var data = await GetSlagData(filter);
            var result = _mapper.Map<SlagOutput>(data);

            return result;
        }

        #endregion

        #region -- Paginated data 

        public async Task<PaginatedResponse<ASURecord>> GetAvgFurnanceDataPaginated(FilterParams filterParams)
        {
            var filter = _mapper.Map<FurnaceDateFilter>(filterParams);

            var data = await GetAsuData(filter);

            data = filterParams.Grouping switch
            {
                Grouping.Date => data.Where(x => x.Period == PeriodType.FiveMinutes)
                    .GroupBy(x => x.StartedAt.Date)
                    .Select(_mapper.Map<AvgDataPerFurnance>)
                    .ToList(),
                Grouping.Output => data
                    .Where(x => x.Period == PeriodType.Output)
                    .Select(_mapper.Map<AvgDataPerFurnance>)
                    .ToList(),
                _ => data
            };

            if (!string.IsNullOrWhiteSpace(filterParams.SortingProperty))
                data = SortDataByProp(data, filterParams.SortingProperty, filterParams.SortingOrder).ToList();
            else
                data = data.OrderBy(x => x.StartedAt).ToList();

            var totalCount = data.Count;

            var castedData = data
                .Skip(filterParams.Offset)
                .Take(filterParams.Count)
                .Select(_mapper.Map<ASURecord>);

            var response = new PaginatedResponse<ASURecord>(filterParams.Offset, filterParams.Count, totalCount, castedData);

            return response;
        }

        public async Task<PaginatedResponse<SlagRecord>> GetPaginatedSlagData(FilterParams filterParams)
        {
            var filter = _mapper.Map<FurnaceDateFilter>(filterParams);
            var data = await GetSlagData(filter);

            data = filterParams.Grouping switch
            {
                Grouping.NoGrouping => data
                    .OrderBy(x => x.StartedAt)
                    .ToList(),
                Grouping.Date => data
                    .GroupBy(x => x.StartedAt.Date)
                    .OrderBy(x => x.Key)
                    .Select(_mapper.Map<SlagOutput>)
                    .ToList(),
                _ => throw new ArgumentException("Данные по шлаку можно группировать только по дате", nameof(filterParams.Grouping))
            };

            var totalCount = data.Count;

            var slicedData = data
                .Skip(filterParams.Offset)
                .Take(filterParams.Count);

            var castedData = slicedData
                .Select(_mapper.Map<SlagRecord>)
                .Append(new SlagRecord
                {
                    StartedAt = "Средние данные",
                    S = slicedData.Average(x => x.S),
                    SiO2 = slicedData.Average(x => x.SiO2),
                    TiO2 = slicedData.Average(x => x.TiO2),
                    Al2O3 = slicedData.Average(x => x.Al2O3),
                    CaO = slicedData.Average(x => x.CaO),
                    FeO = slicedData.Average(x => x.FeO),
                    K2O = slicedData.Average(x => x.K2O),
                    MgO = slicedData.Average(x => x.MgO),
                    MnO = slicedData.Average(x => x.MnO),
                    NaO = slicedData.Average(x => x.NaO),
                    Base1 = slicedData.Average(x => x.Base1),
                    Base2 = slicedData.Average(x => x.Base2),
                    Base3 = slicedData.Average(x => x.Base3),
                    TiO2_Ti = slicedData.Average(x => x.TiO2_Ti),
                    NaO_And_K2O = slicedData.Average(x => x.NaO_And_K2O),
                    SlagWeight = slicedData.Sum(x => x.SlagWeight)
                });

            var response = new PaginatedResponse<SlagRecord>(filterParams.Offset, filterParams.Count, totalCount, castedData);

            return response;
        }

        public async Task<PaginatedResponse<CastIronRecord>> GetPaginatedCastIronData(FilterParams filterParams)
        {
            var filter = _mapper.Map<FurnaceDateFilter>(filterParams);
            var data = await GetCastIronData(filter);

            data = filterParams.Grouping switch
            {
                Grouping.NoGrouping => data
                    .OrderBy(x => x.StartedAt)
                    .ToList(),
                Grouping.Date => data
                    .GroupBy(x => x.StartedAt.Date)
                    .OrderBy(x => x.Key)
                    .Select(_mapper.Map<CastIronOutput>)
                    .ToList(),
                _ => throw new ArgumentException("Данные по шлаку можно группировать только по дате", nameof(filterParams.Grouping))
            };

            var totalCount = data.Count;

            var slicedData = data
                .Skip(filterParams.Offset)
                .Take(filterParams.Count);

            var castedData = slicedData
                .Select(_mapper.Map<CastIronRecord>)
                .Append(new CastIronRecord
                {
                    StartedAt = "Средние данные",
                    Si = slicedData.Average(x => x.Si),
                    Mn = slicedData.Average(x => x.Mn),
                    S = slicedData.Average(x => x.S),
                    P = slicedData.Average(x => x.P),
                    C = slicedData.Average(x => x.C),
                    Cr = slicedData.Average(x => x.Cr),
                    Ti = slicedData.Average(x => x.Ti),
                    V = slicedData.Average(x => x.V),
                    Ni = slicedData.Average(x => x.Ni),
                    Cu = slicedData.Average(x => x.Cu),
                    ChugunWeight = slicedData.Sum(x => x.ChugunWeight)
                });

            var response = new PaginatedResponse<CastIronRecord>(filterParams.Offset, filterParams.Count, totalCount, castedData);

            return response;
        }

        #endregion

        private IOrderedEnumerable<TValue> SortDataByProp<TValue>(IEnumerable<TValue> src, string propName, string? order)
        {
            var prop = typeof(TValue)
                .GetProperty(propName, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public);

            if (prop == null)
                return src.OrderBy(x => x.GetHashCode());

            return string.IsNullOrWhiteSpace(order) || order == "ASC"
                ? src.OrderBy(x => prop.GetValue(x))
                : src.OrderByDescending(x => prop.GetValue(x));
        }
    }
}
