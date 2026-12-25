using System;
using System.Collections.Generic;

namespace VisionViewers.Entities
{
    public class VisionView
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
        public DateTime CreateDateTime { get; set; }
        public DateTime UpdateDateTime { get; set; }
        public virtual PLC PLC { get; set; }
        public virtual LightController LightController { get; set; }
        public virtual ICollection<MapPLC> PLCMappings { get; set; } = new HashSet<MapPLC>();
        public virtual ICollection<MapLightController> LightMappings { get; set; } = new HashSet<MapLightController>();
        public virtual ICollection<VisionViewSetting> Settings { get; set; } = new HashSet<VisionViewSetting>();
        public virtual ICollection<Result> Results { get; set; } = new HashSet<Result>();
    }
}
