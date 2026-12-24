using AutoMapper;

namespace VisionViewers.Models
{
    public class VisionViewModel : VisionViewers.Services.IMapper
    {
        public int Id { get; set; }
        public int? PLCId { get; set; }
        public int? LightControllerId { get; set; }
        public string Flow { get; set; }
        public string SelectedTool { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string CameraIP { get; set; }
        public int? CameraPort { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsLoad { get; set; }
        public int ResultVersion { get; set; }
        public string OkNgOutputKey { get; set; }
        public string OkNgPlcAddress { get; set; }
        public string PLCTriggerAddress { get; set; }
        public Enum.PlcAccessTypeEnum PLCTriggerAccessType { get; set; } = Enum.PlcAccessTypeEnum.ReadWrite;
        public long CreateDateTime { get; set; }
        public long UpdateDateTime { get; set; }
        public PLCModel PLC { get; set; }
        public LightControllerModel LightController { get; set; }

        public void CreateMappings(IMapperConfigurationExpression configuration)
        {
            configuration.CreateMap<Entities.VisionView, VisionViewModel>()
                .ForMember(x => x.PLCTriggerAddress, o => o.Ignore())
                .ForMember(x => x.PLCTriggerAccessType, o => o.Ignore());
            configuration.CreateMap<VisionViewModel, Entities.VisionView>()
                .ForMember(x => x.PLC, o => o.Ignore())
                .ForMember(x => x.LightController, o => o.Ignore())
                .ForMember(x => x.PLCMappings, o => o.Ignore())
                .ForMember(x => x.LightMappings, o => o.Ignore())
                .ForMember(x => x.Settings, o => o.Ignore())
                .ForMember(x => x.Results, o => o.Ignore());
        }
    }
}

