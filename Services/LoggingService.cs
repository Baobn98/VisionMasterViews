using System;
using VisionViewers.Enum;

namespace VisionViewers.Services
{
    public static class LoggingService
    {
        public static long Add(string value, LoggingTypeEnum logType)
        {
            if (value == null) throw new ArgumentNullException("value");
            using (var context = new Data.VisionDbContext())
            {
                var entity = new Entities.LogApp
                {
                    LogType = (int)logType,
                    Value = value,
                    CreateDateTime = DateTime.UtcNow
                };
                context.LogApps.Add(entity);
                context.SaveChanges();
                return entity.Id;
            }
        }

        // Legacy signature compatibility. New code should use Add(value, logType).
        public static void Log(string message, int loggingTypeId, int visionViewId)
        {
            Add(message, (LoggingTypeEnum)loggingTypeId);
        }
    }
}
