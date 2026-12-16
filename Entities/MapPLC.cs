using System;

namespace VisionViewers.Entities
{
    public class MapPLC
    {
        public int Id { get; set; }
        public int VisionViewId { get; set; }
        public string AddressRegister { get; set; }
        public string ColumnName { get; set; }
        public string Sig300Tag { get; set; }
        public decimal Multiplier { get; set; } = 100m;
        public int AccessType { get; set; }
        public bool IsTrigger { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime UpdateDateTime { get; set; }
        public virtual VisionView VisionView { get; set; }
    }
}
