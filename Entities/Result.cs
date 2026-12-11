using System;

namespace VisionViewers.Entities
{
    public class Result
    {
        public long Id { get; set; }
        public int VisionViewId { get; set; }
        public int ResultVersion { get; set; }
        public bool IsOk { get; set; }
        public string Value { get; set; }
        public DateTime CreateDateTime { get; set; }
        public virtual VisionView VisionView { get; set; }
    }
}
