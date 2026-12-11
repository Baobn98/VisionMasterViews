using AutoMapper;

namespace VisionViewers.Services
{
    /// <summary>Implemented by each view model to register its entity mappings.</summary>
    public interface IMapper
    {
        void CreateMappings(IMapperConfigurationExpression configuration);
    }
}
