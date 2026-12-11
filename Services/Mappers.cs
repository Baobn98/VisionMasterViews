using System;
using System.Linq;
using AutoMapper;

namespace VisionViewers.Services
{
    public static class Mappers
    {
        private static readonly Lazy<AutoMapper.IMapper> MapperInstance = new Lazy<AutoMapper.IMapper>(CreateMapper);
        public static AutoMapper.IMapper Mapper { get { return MapperInstance.Value; } }

        private static AutoMapper.IMapper CreateMapper()
        {
            var configuration = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<DateTime, long>().ConvertUsing(value => new DateTimeOffset(value.Kind == DateTimeKind.Utc ? value : value.ToUniversalTime()).ToUnixTimeMilliseconds());
                cfg.CreateMap<long, DateTime>().ConvertUsing(value => DateTimeOffset.FromUnixTimeMilliseconds(value).UtcDateTime);

                var mappingTypes = typeof(Mappers).Assembly.GetTypes()
                    .Where(type => !type.IsAbstract && typeof(IMapper).IsAssignableFrom(type));
                foreach (var type in mappingTypes)
                {
                    var mapDefinition = (IMapper)Activator.CreateInstance(type);
                    mapDefinition.CreateMappings(cfg);
                }
            });
            configuration.AssertConfigurationIsValid();
            return configuration.CreateMapper();
        }
        public static TDestination Map<TSource, TDestination>(TSource source)
        {
            return Mapper.Map<TSource, TDestination>(source);
        }
    }
}