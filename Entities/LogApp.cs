using System;

namespace VisionViewers.Entities
{
    public class LogApp
    {
        public long Id { get; set; }
        public int LogType { get; set; }
        public string Value { get; set; }
        public DateTime CreateDateTime { get; set; }
    }
}
