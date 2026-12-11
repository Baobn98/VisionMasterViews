using System.Collections.Generic;
using AutoMapper;
using VisionViewers.Services;

namespace VisionViewers.Models
{
    public class ResultModel : VisionViewers.Services.IMapper
    {
        public long Id { get; set; }
        public int VisionViewId { get; set; }
        public int ResultVersion { get; set; }
        public bool IsOk { get; set; }
        public IList<ResultValue> Value { get; set; }
        public long CreateDateTime { get; set; }

        public void CreateMappings(IMapperConfigurationExpression configuration)
        {
            configuration.CreateMap<Entities.Result, ResultModel>()
                .ForMember(x => x.Value, o => o.MapFrom(x => x.Value.JsonDeserialize<IList<ResultValue>>()))
                .ReverseMap()
                .ForMember(x => x.Value, o => o.MapFrom(x => x.Value.JsonSerialize()));
        }
    }

    public class ResultValue
    {
        public string ColumnName { get; set; }
        public string Value { get; set; }
    }
}



