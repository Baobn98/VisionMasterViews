using AutoMapper;
using VisionViewers.Enum;

namespace VisionViewers.Models
{
    public class PLCModel : VisionViewers.Services.IMapper
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string IP { get; set; }
        public int Port { get; set; }
        public bool IsDeleted { get; set; }
        public long CreateDateTime { get; set; }
        public long UpdateDateTime { get; set; }

        public void CreateMappings(IMapperConfigurationExpression configuration)
        {
            configuration.CreateMap<Entities.PLC, PLCModel>().ReverseMap();
        }
    }

    public class LightControllerModel : VisionViewers.Services.IMapper
    {
        public int Id { get; set; }
        public string IP { get; set; }
        public int Port { get; set; }
        public bool IsDeleted { get; set; }
        public long CreateDateTime { get; set; }
        public long UpdateDateTime { get; set; }

        public void CreateMappings(IMapperConfigurationExpression configuration)
        {
            configuration.CreateMap<Entities.LightController, LightControllerModel>().ReverseMap();
        }
    }

    public class MapPLCModel : VisionViewers.Services.IMapper
    {
        public int Id { get; set; }
        public int VisionViewId { get; set; }
        public string AddressRegister { get; set; }
        public string ColumnName { get; set; }
        public string Sig300Tag { get; set; }
        public decimal Multiplier { get; set; } = 100m;
        public PlcAccessTypeEnum AccessType { get; set; }
        public bool IsTrigger { get; set; }
        public bool IsDeleted { get; set; }
        public long CreateDateTime { get; set; }
        public long UpdateDateTime { get; set; }

        public void CreateMappings(IMapperConfigurationExpression configuration)
        {
            configuration.CreateMap<Entities.MapPLC, MapPLCModel>()
                .ForMember(x => x.AccessType, o => o.MapFrom(x => (PlcAccessTypeEnum)x.AccessType))
                .ReverseMap()
                .ForMember(x => x.AccessType, o => o.MapFrom(x => (int)x.AccessType));
        }
    }

    public class MapLightControllerModel : VisionViewers.Services.IMapper
    {
        public int Id { get; set; }
        public int VisionViewId { get; set; }
        public string COM { get; set; }
        public int Value { get; set; }
        public bool IsDeleted { get; set; }
        public long CreateDateTime { get; set; }
        public long UpdateDateTime { get; set; }

        public void CreateMappings(IMapperConfigurationExpression configuration)
        {
            configuration.CreateMap<Entities.MapLightController, MapLightControllerModel>().ReverseMap();
        }
    }

    public class VisionViewSettingModel : VisionViewers.Services.IMapper
    {
        public int Id { get; set; }
        public int VisionViewId { get; set; }
        public string ToolName { get; set; }
        public string ToolResultName { get; set; }
        public string ColumnsJson { get; set; }
        public bool IsDeleted { get; set; }
        public long CreateDateTime { get; set; }
        public long UpdateDateTime { get; set; }

        public void CreateMappings(IMapperConfigurationExpression configuration)
        {
            configuration.CreateMap<Entities.VisionViewSetting, VisionViewSettingModel>().ReverseMap();
        }
    }

    public class GridColumnSetting
    {
        public string Name { get; set; }
        public string Output { get; set; }
        public int Order { get; set; }
    }
}
