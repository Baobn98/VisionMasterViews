using System;
using System.Collections.Generic;

namespace VisionViewers.Entities
{
    public class PLC
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string IP { get; set; }
        public int Port { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime UpdateDateTime { get; set; }
        public virtual ICollection<VisionView> VisionViews { get; set; } = new HashSet<VisionView>();
    }
}
