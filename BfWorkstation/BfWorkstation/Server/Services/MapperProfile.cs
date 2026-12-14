using AutoMapper;
using CommonServices.NpgDbEntities;
using Server.DTOs;
using Server.DTOs.ASU;
using Server.DTOs.CastIron;
using Server.DTOs.Slag;
using Server.Models;
using UBFBaseLibrary;

namespace Server.Services
{
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            CreateMap<FilterParams, FurnaceDateFilter>();

            CreateMap<CastIronOutput, UBF_Chugun>();

            CreateMap<MaterialQuality, ChargeQuality>();

            CreateMap<List<ChargeQuality>, ChargeQuality>()
                .ForMember(dest => dest.Material, opt => opt.Ignore())
                .ForMember(dest => dest.ID, opt => opt.Ignore())
                .ForMember(dest => dest.Date, opt => opt.Ignore())
                .ForMember(dest => dest.Fe, opt => opt.MapFrom(src => src.Average(x => x.Fe)))
                .ForMember(dest => dest.FeO, opt => opt.MapFrom(src => src.Average(x => x.FeO)))
                .ForMember(dest => dest.S, opt => opt.MapFrom(src => src.Average(x => x.S)))
                .ForMember(dest => dest.SiO2, opt => opt.MapFrom(src => src.Average(x => x.SiO2)))
                .ForMember(dest => dest.CaO, opt => opt.MapFrom(src => src.Average(x => x.CaO)))
                .ForMember(dest => dest.MgO, opt => opt.MapFrom(src => src.Average(x => x.MgO)))
                .ForMember(dest => dest.Al2O3, opt => opt.MapFrom(src => src.Average(x => x.Al2O3)))
                .ForMember(dest => dest.TiO2, opt => opt.MapFrom(src => src.Average(x => x.TiO2)))
                .ForMember(dest => dest.Osn, opt => opt.MapFrom(src => src.Average(x => x.Osn)))
                .ForMember(dest => dest.P, opt => opt.MapFrom(src => src.Average(x => x.P)))
                .ForMember(dest => dest.Zn, opt => opt.MapFrom(src => src.Average(x => x.Zn)))
                .ForMember(dest => dest.Cr, opt => opt.MapFrom(src => src.Average(x => x.Cr)))
                .ForMember(dest => dest.CaF2, opt => opt.MapFrom(src => src.Average(x => x.CaF2)))
                .ForMember(dest => dest.MnO, opt => opt.MapFrom(src => src.Average(x => x.MnO)))
                .ForMember(dest => dest.Mn, opt => opt.MapFrom(src => src.Average(x => x.Mn)))
                .ForMember(dest => dest.H2O, opt => opt.MapFrom(src => src.Average(x => x.H2O)))
                .ForMember(dest => dest.P_15, opt => opt.MapFrom(src => src.Average(x => x.P_15)))
                .ForMember(dest => dest.P_10_15, opt => opt.MapFrom(src => src.Average(x => x.P_10_15)))
                .ForMember(dest => dest.P_5_10, opt => opt.MapFrom(src => src.Average(x => x.P_5_10)))
                .ForMember(dest => dest.P_0_5, opt => opt.MapFrom(src => src.Average(x => x.P_0_5)));

            #region -- SlagOutput

            CreateMap<IGrouping<DateTime, SlagOutput>, SlagOutput>()
                .ForMember(dest => dest.StartedAt, opt => opt.MapFrom(src => src.Key))
                .ForMember(dest => dest.S, opt => opt.MapFrom(src => src.Average(x => x.S)))
                .ForMember(dest => dest.SiO2, opt => opt.MapFrom(src => src.Average(x => x.SiO2)))
                .ForMember(dest => dest.TiO2, opt => opt.MapFrom(src => src.Average(x => x.TiO2)))
                .ForMember(dest => dest.Al2O3, opt => opt.MapFrom(src => src.Average(x => x.Al2O3)))
                .ForMember(dest => dest.CaO, opt => opt.MapFrom(src => src.Average(x => x.CaO)))
                .ForMember(dest => dest.FeO, opt => opt.MapFrom(src => src.Average(x => x.FeO)))
                .ForMember(dest => dest.K2O, opt => opt.MapFrom(src => src.Average(x => x.K2O)))
                .ForMember(dest => dest.MgO, opt => opt.MapFrom(src => src.Average(x => x.MgO)))
                .ForMember(dest => dest.MnO, opt => opt.MapFrom(src => src.Average(x => x.MnO)))
                .ForMember(dest => dest.NaO, opt => opt.MapFrom(src => src.Average(x => x.NaO)))
                .ForMember(dest => dest.Base1, opt => opt.MapFrom(src => src.Average(x => x.Base1)))
                .ForMember(dest => dest.Base2, opt => opt.MapFrom(src => src.Average(x => x.Base2)))
                .ForMember(dest => dest.Base3, opt => opt.MapFrom(src => src.Average(x => x.Base3)))
                .ForMember(dest => dest.TiO2_Ti, opt => opt.MapFrom(src => src.Average(x => x.TiO2_Ti)))
                .ForMember(dest => dest.NaO_And_K2O, opt => opt.MapFrom(src => src.Average(x => x.NaO_And_K2O)))
                .ForMember(dest => dest.SlagWeight, opt => opt.MapFrom(src => src.Sum(x => x.SlagWeight)));

            CreateMap<List<SlagOutput>, SlagOutput>()
               .ForMember(dest => dest.StartedAt, opt => opt.Ignore())
               .ForMember(dest => dest.S, opt => opt.MapFrom(src => src.Average(x => x.S)))
               .ForMember(dest => dest.SiO2, opt => opt.MapFrom(src => src.Average(x => x.SiO2)))
               .ForMember(dest => dest.TiO2, opt => opt.MapFrom(src => src.Average(x => x.TiO2)))
               .ForMember(dest => dest.Al2O3, opt => opt.MapFrom(src => src.Average(x => x.Al2O3)))
               .ForMember(dest => dest.CaO, opt => opt.MapFrom(src => src.Average(x => x.CaO)))
               .ForMember(dest => dest.FeO, opt => opt.MapFrom(src => src.Average(x => x.FeO)))
               .ForMember(dest => dest.K2O, opt => opt.MapFrom(src => src.Average(x => x.K2O)))
               .ForMember(dest => dest.MgO, opt => opt.MapFrom(src => src.Average(x => x.MgO)))
               .ForMember(dest => dest.MnO, opt => opt.MapFrom(src => src.Average(x => x.MnO)))
               .ForMember(dest => dest.NaO, opt => opt.MapFrom(src => src.Average(x => x.NaO)))
               .ForMember(dest => dest.Base1, opt => opt.MapFrom(src => src.Average(x => x.Base1)))
               .ForMember(dest => dest.Base2, opt => opt.MapFrom(src => src.Average(x => x.Base2)))
               .ForMember(dest => dest.Base3, opt => opt.MapFrom(src => src.Average(x => x.Base3)))
               .ForMember(dest => dest.TiO2_Ti, opt => opt.MapFrom(src => src.Average(x => x.TiO2_Ti)))
               .ForMember(dest => dest.NaO_And_K2O, opt => opt.MapFrom(src => src.Average(x => x.NaO_And_K2O)))
               .ForMember(dest => dest.SlagWeight, opt => opt.MapFrom(src => src.Sum(x => x.SlagWeight)));

            #endregion

            #region -- CastIronOutput

            CreateMap<IGrouping<DateTime, CastIronOutput>, CastIronOutput>()
                .ForMember(dest => dest.StartedAt, opt => opt.MapFrom(src => src.Key))
                .ForMember(dest => dest.Si, opt => opt.MapFrom(src => src.Average(x => x.Si)))
                .ForMember(dest => dest.Mn, opt => opt.MapFrom(src => src.Average(x => x.Mn)))
                .ForMember(dest => dest.S, opt => opt.MapFrom(src => src.Average(x => x.S)))
                .ForMember(dest => dest.P, opt => opt.MapFrom(src => src.Average(x => x.P)))
                .ForMember(dest => dest.C, opt => opt.MapFrom(src => src.Average(x => x.C)))
                .ForMember(dest => dest.Cr, opt => opt.MapFrom(src => src.Average(x => x.Cr)))
                .ForMember(dest => dest.Ti, opt => opt.MapFrom(src => src.Average(x => x.Ti)))
                .ForMember(dest => dest.V, opt => opt.MapFrom(src => src.Average(x => x.V)))
                .ForMember(dest => dest.Ni, opt => opt.MapFrom(src => src.Average(x => x.Ni)))
                .ForMember(dest => dest.Cu, opt => opt.MapFrom(src => src.Average(x => x.Cu)))
                .ForMember(dest => dest.ChugunWeight, opt => opt.MapFrom(src => src.Sum(x => x.ChugunWeight)));

            CreateMap<List<CastIronOutput>, CastIronOutput>()
                .ForMember(dest => dest.StartedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Si, opt => opt.MapFrom(src => src.Average(x => x.Si)))
                .ForMember(dest => dest.Mn, opt => opt.MapFrom(src => src.Average(x => x.Mn)))
                .ForMember(dest => dest.S, opt => opt.MapFrom(src => src.Average(x => x.S)))
                .ForMember(dest => dest.P, opt => opt.MapFrom(src => src.Average(x => x.P)))
                .ForMember(dest => dest.C, opt => opt.MapFrom(src => src.Average(x => x.C)))
                .ForMember(dest => dest.Cr, opt => opt.MapFrom(src => src.Average(x => x.Cr)))
                .ForMember(dest => dest.Ti, opt => opt.MapFrom(src => src.Average(x => x.Ti)))
                .ForMember(dest => dest.V, opt => opt.MapFrom(src => src.Average(x => x.V)))
                .ForMember(dest => dest.Ni, opt => opt.MapFrom(src => src.Average(x => x.Ni)))
                .ForMember(dest => dest.Cu, opt => opt.MapFrom(src => src.Average(x => x.Cu)))
                .ForMember(dest => dest.ChugunWeight, opt => opt.MapFrom(src => src.Sum(x => x.ChugunWeight)));

            #endregion

            #region -- AvgDataPerFurnance

            CreateMap<IGrouping<DateTime, AvgDataPerFurnance>, AvgDataPerFurnance>()
                .ForMember(dest => dest.StartedAt, opt => opt.MapFrom(src => src.Key))
                .ForMember(dest => dest.PeripheralGas1Temp, opt => opt.MapFrom(src => src.Average(x => x.PeripheralGas1Temp)))
                .ForMember(dest => dest.PeripheralGas2Temp, opt => opt.MapFrom(src => src.Average(x => x.PeripheralGas2Temp)))
                .ForMember(dest => dest.PeripheralGas3Temp, opt => opt.MapFrom(src => src.Average(x => x.PeripheralGas3Temp)))
                .ForMember(dest => dest.PeripheralGas4Temp, opt => opt.MapFrom(src => src.Average(x => x.PeripheralGas4Temp)))
                .ForMember(dest => dest.PeripheralGas5Temp, opt => opt.MapFrom(src => src.Average(x => x.PeripheralGas5Temp)))
                .ForMember(dest => dest.PeripheralGas6Temp, opt => opt.MapFrom(src => src.Average(x => x.PeripheralGas6Temp)))
                .ForMember(dest => dest.CoulterGas1Temp, opt => opt.MapFrom(src => src.Average(x => x.CoulterGas1Temp)))
                .ForMember(dest => dest.CoulterGas2Temp, opt => opt.MapFrom(src => src.Average(x => x.CoulterGas2Temp)))
                .ForMember(dest => dest.CoulterGas3Temp, opt => opt.MapFrom(src => src.Average(x => x.CoulterGas3Temp)))
                .ForMember(dest => dest.CoulterGas4Temp, opt => opt.MapFrom(src => src.Average(x => x.CoulterGas4Temp)))
                .ForMember(dest => dest.CoulterGasCO, opt => opt.MapFrom(src => src.Average(x => x.CoulterGasCO)))
                .ForMember(dest => dest.CoulterGasCO2, opt => opt.MapFrom(src => src.Average(x => x.CoulterGasCO2)))
                .ForMember(dest => dest.CoulterGasH2, opt => opt.MapFrom(src => src.Average(x => x.CoulterGasH2)))
                .ForMember(dest => dest.CoulterGasPres, opt => opt.MapFrom(src => src.Average(x => x.CoulterGasPres)))
                .ForMember(dest => dest.CoulterGasOutput, opt => opt.MapFrom(src => src.Average(x => x.CoulterGasOutput)))
                // Hot Blast
                .ForMember(dest => dest.HotBlastRashod, opt => opt.MapFrom(src => src.Average(x => x.HotBlastRashod)))
                .ForMember(dest => dest.HotBlastTemp, opt => opt.MapFrom(src => src.Average(x => x.HotBlastTemp)))
                .ForMember(dest => dest.HotBlastO2, opt => opt.MapFrom(src => src.Average(x => x.HotBlastO2)))
                .ForMember(dest => dest.HotBlastSteamFlow, opt => opt.MapFrom(src => src.Average(x => x.HotBlastSteamFlow)))
                .ForMember(dest => dest.HotBlastPres, opt => opt.MapFrom(src => src.Average(x => x.HotBlastPres)))
                .ForMember(dest => dest.NaturalGasFlow, opt => opt.MapFrom(src => src.Average(x => x.NaturalGasFlow)))
                .ForMember(dest => dest.CommonPresDiff, opt => opt.MapFrom(src => src.Average(x => x.CommonPresDiff)))
                //
                .ForMember(dest => dest.FillLevelWest, opt => opt.MapFrom(src => src.Average(x => x.FillLevelWest)))
                .ForMember(dest => dest.FillLevelEast, opt => opt.MapFrom(src => src.Average(x => x.FillLevelEast)));

            CreateMap<List<AvgDataPerFurnance>, AvgDataPerFurnance>()
                .ForMember(dest => dest.StartedAt, opt => opt.Ignore())
                .ForMember(dest => dest.PeripheralGas1Temp, opt => opt.MapFrom(src => src.Average(x => x.PeripheralGas1Temp)))
                .ForMember(dest => dest.PeripheralGas2Temp, opt => opt.MapFrom(src => src.Average(x => x.PeripheralGas2Temp)))
                .ForMember(dest => dest.PeripheralGas3Temp, opt => opt.MapFrom(src => src.Average(x => x.PeripheralGas3Temp)))
                .ForMember(dest => dest.PeripheralGas4Temp, opt => opt.MapFrom(src => src.Average(x => x.PeripheralGas4Temp)))
                .ForMember(dest => dest.PeripheralGas5Temp, opt => opt.MapFrom(src => src.Average(x => x.PeripheralGas5Temp)))
                .ForMember(dest => dest.PeripheralGas6Temp, opt => opt.MapFrom(src => src.Average(x => x.PeripheralGas6Temp)))
                .ForMember(dest => dest.CoulterGas1Temp, opt => opt.MapFrom(src => src.Average(x => x.CoulterGas1Temp)))
                .ForMember(dest => dest.CoulterGas2Temp, opt => opt.MapFrom(src => src.Average(x => x.CoulterGas2Temp)))
                .ForMember(dest => dest.CoulterGas3Temp, opt => opt.MapFrom(src => src.Average(x => x.CoulterGas3Temp)))
                .ForMember(dest => dest.CoulterGas4Temp, opt => opt.MapFrom(src => src.Average(x => x.CoulterGas4Temp)))
                .ForMember(dest => dest.CoulterGasCO, opt => opt.MapFrom(src => src.Average(x => x.CoulterGasCO)))
                .ForMember(dest => dest.CoulterGasCO2, opt => opt.MapFrom(src => src.Average(x => x.CoulterGasCO2)))
                .ForMember(dest => dest.CoulterGasH2, opt => opt.MapFrom(src => src.Average(x => x.CoulterGasH2)))
                .ForMember(dest => dest.CoulterGasPres, opt => opt.MapFrom(src => src.Average(x => x.CoulterGasPres)))
                .ForMember(dest => dest.CoulterGasOutput, opt => opt.MapFrom(src => src.Average(x => x.CoulterGasOutput)))
                // Hot Blast
                .ForMember(dest => dest.HotBlastRashod, opt => opt.MapFrom(src => src.Average(x => x.HotBlastRashod)))
                .ForMember(dest => dest.HotBlastTemp, opt => opt.MapFrom(src => src.Average(x => x.HotBlastTemp)))
                .ForMember(dest => dest.HotBlastO2, opt => opt.MapFrom(src => src.Average(x => x.HotBlastO2)))
                .ForMember(dest => dest.HotBlastSteamFlow, opt => opt.MapFrom(src => src.Average(x => x.HotBlastSteamFlow)))
                .ForMember(dest => dest.HotBlastPres, opt => opt.MapFrom(src => src.Average(x => x.HotBlastPres)))
                .ForMember(dest => dest.NaturalGasFlow, opt => opt.MapFrom(src => src.Average(x => x.NaturalGasFlow)))
                .ForMember(dest => dest.CommonPresDiff, opt => opt.MapFrom(src => src.Average(x => x.CommonPresDiff)))
                //
                .ForMember(dest => dest.FillLevelWest, opt => opt.MapFrom(src => src.Average(x => x.FillLevelWest)))
                .ForMember(dest => dest.FillLevelEast, opt => opt.MapFrom(src => src.Average(x => x.FillLevelEast)));

            #endregion

            CreateMap<AvgDataPerFurnance, ASURecord>()
                .ForMember(dest => dest.StartedAt, opt => opt.MapFrom(src => src.StartedAt.ToString("dd.MM.yyyy HH:mm")));

            CreateMap<CastIronOutput, CastIronRecord>()
                .ForMember(dest => dest.StartedAt, opt => opt.MapFrom(src => src.StartedAt.ToString("dd.MM.yyyy HH:mm")));

            CreateMap<SlagOutput, SlagRecord>()
                .ForMember(dest => dest.StartedAt, opt => opt.MapFrom(src => src.StartedAt.ToString("dd.MM.yyyy HH:mm")));
        }
    }
}
