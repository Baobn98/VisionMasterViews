using AutoMapper;
using VisionViewers.Enum;

namespace VisionViewers.Models
{
    public class LoggingModel : VisionViewers.Services.IMapper
    {
        public long Id { get; set; }
        public LoggingTypeEnum LogType { get; set; }
        public string Value { get; set; }
        public long CreateDateTime { get; set; }

        public void CreateMappings(IMapperConfigurationExpression configuration)
        {
            configuration.CreateMap<Entities.LogApp, LoggingModel>()
                .ForMember(x => x.LogType, o => o.MapFrom(x => (LoggingTypeEnum)x.LogType))
                .ReverseMap()
                .ForMember(x => x.LogType, o => o.MapFrom(x => (int)x.LogType));
        }
    }
}
