using System;

namespace VisionViewers.Entities
{
    public class VisionViewSetting
    {
        public int Id { get; set; }
        public int VisionViewId { get; set; }
        public string ToolName { get; set; }
        public string ToolResultName { get; set; }
        public string ColumnsJson { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime UpdateDateTime { get; set; }
        public virtual VisionView VisionView { get; set; }
    }
}
