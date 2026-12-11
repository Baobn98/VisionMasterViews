using System;

namespace VisionViewers.Entities
{
    public class MapLightController
    {
        public int Id { get; set; }
        public int VisionViewId { get; set; }
        public string COM { get; set; }
        public int Value { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime UpdateDateTime { get; set; }
        public virtual VisionView VisionView { get; set; }
    }
}
