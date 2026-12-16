using System;
using System.Collections.Generic;
using System.Linq;
using VisionViewers.Models;

namespace VisionViewers.Services
{
    public static class PLCService
    {
        public static PLCModel Save(PLCModel model)
        {
            Validate(model);
            using (var context = new Data.VisionDbContext())
            {
                var now = DateTime.UtcNow;
                var entity = Mappers.Map<PLCModel, Entities.PLC>(model);
                entity.CreateDateTime = now;
                entity.UpdateDateTime = now;
                entity.IsDeleted = false;
                context.PLCs.Add(entity);
                context.SaveChanges();
                return Mappers.Map<Entities.PLC, PLCModel>(entity);
            }
        }

        public static bool Update(PLCModel model)
        {
            Validate(model);
            using (var context = new Data.VisionDbContext())
            {
                var entity = context.PLCs.FirstOrDefault(x => x.Id == model.Id && !x.IsDeleted);
                if (entity == null) return false;
                entity.Name = model.Name;
                entity.IP = model.IP;
                entity.Port = model.Port;
                entity.UpdateDateTime = DateTime.UtcNow;
                context.SaveChanges();
                return true;
            }
        }

        public static IList<PLCModel> GetAll()
        {
            using (var context = new Data.VisionDbContext())
                return Mappers.Map<IList<Entities.PLC>, IList<PLCModel>>(context.PLCs.Where(x => !x.IsDeleted).OrderBy(x => x.Name).ToList());
        }

        public static PLCModel GetById(int id)
        {
            using (var context = new Data.VisionDbContext())
            {
                var entity = context.PLCs.FirstOrDefault(x => x.Id == id && !x.IsDeleted);
                return entity == null ? null : Mappers.Map<Entities.PLC, PLCModel>(entity);
            }
        }

        public static bool Delete(int id)
        {
            using (var context = new Data.VisionDbContext())
            {
                var entity = context.PLCs.FirstOrDefault(x => x.Id == id && !x.IsDeleted);
                if (entity == null) return false;
                entity.IsDeleted = true;
                entity.UpdateDateTime = DateTime.UtcNow;
                context.SaveChanges();
                return true;
            }
        }

        private static void Validate(PLCModel model)
        {
            if (model == null) throw new ArgumentNullException("model");
            if (string.IsNullOrWhiteSpace(model.Name)) throw new ArgumentException("PLC name is required.");
            if (string.IsNullOrWhiteSpace(model.IP)) throw new ArgumentException("PLC IP is required.");
            if (model.Port < 0 || model.Port > 65535) throw new ArgumentOutOfRangeException("model.Port");
        }
    }

    public static class LightControllerService
    {
        public static LightControllerModel Save(LightControllerModel model)
        {
            Validate(model);
            using (var context = new Data.VisionDbContext())
            {
                var now = DateTime.UtcNow;
                var entity = Mappers.Map<LightControllerModel, Entities.LightController>(model);
                entity.CreateDateTime = now;
                entity.UpdateDateTime = now;
                entity.IsDeleted = false;
                context.LightControllers.Add(entity);
                context.SaveChanges();
                return Mappers.Map<Entities.LightController, LightControllerModel>(entity);
            }
        }

        public static bool Update(LightControllerModel model)
        {
            Validate(model);
            using (var context = new Data.VisionDbContext())
            {
                var entity = context.LightControllers.FirstOrDefault(x => x.Id == model.Id && !x.IsDeleted);
                if (entity == null) return false;
                entity.IP = model.IP;
                entity.Port = model.Port;
                entity.UpdateDateTime = DateTime.UtcNow;
                context.SaveChanges();
                return true;
            }
        }

        public static IList<LightControllerModel> GetAll()
        {
            using (var context = new Data.VisionDbContext())
                return Mappers.Map<IList<Entities.LightController>, IList<LightControllerModel>>(context.LightControllers.Where(x => !x.IsDeleted).OrderBy(x => x.IP).ToList());
        }

        public static LightControllerModel GetById(int id)
        {
            using (var context = new Data.VisionDbContext())
            {
                var entity = context.LightControllers.FirstOrDefault(x => x.Id == id && !x.IsDeleted);
                return entity == null ? null : Mappers.Map<Entities.LightController, LightControllerModel>(entity);
            }
        }

        public static bool Delete(int id)
        {
            using (var context = new Data.VisionDbContext())
            {
                var entity = context.LightControllers.FirstOrDefault(x => x.Id == id && !x.IsDeleted);
                if (entity == null) return false;
                entity.IsDeleted = true;
                entity.UpdateDateTime = DateTime.UtcNow;
                context.SaveChanges();
                return true;
            }
        }

        private static void Validate(LightControllerModel model)
        {
            if (model == null) throw new ArgumentNullException("model");
            if (string.IsNullOrWhiteSpace(model.IP)) throw new ArgumentException("LightController IP is required.");
            if (model.Port < 0 || model.Port > 65535) throw new ArgumentOutOfRangeException("model.Port");
        }
    }

    public static class MapPLCService
    {
        public static MapPLCModel Save(MapPLCModel model)
        {
            Validate(model);
            using (var context = new Data.VisionDbContext())
            {
                var now = DateTime.UtcNow;
                var entity = Mappers.Map<MapPLCModel, Entities.MapPLC>(model);
                entity.CreateDateTime = now;
                entity.UpdateDateTime = now;
                entity.IsDeleted = false;
                entity.AccessType = GetAccessType(model);
                context.MapPLCs.Add(entity);
                context.SaveChanges();
                return Mappers.Map<Entities.MapPLC, MapPLCModel>(entity);
            }
        }

        public static bool Update(MapPLCModel model)
        {
            Validate(model);
            using (var context = new Data.VisionDbContext())
            {
                var entity = context.MapPLCs.FirstOrDefault(x => x.Id == model.Id && !x.IsDeleted);
                if (entity == null) return false;
                entity.VisionViewId = model.VisionViewId;
                entity.AddressRegister = model.AddressRegister;
                entity.ColumnName = model.ColumnName;
                entity.Multiplier = model.Multiplier;
                entity.AccessType = GetAccessType(model);
                entity.IsTrigger = model.IsTrigger;
                entity.UpdateDateTime = DateTime.UtcNow;
                context.SaveChanges();
                return true;
            }
        }

        public static IList<MapPLCModel> GetByVisionViewId(int visionViewId)
        {
            using (var context = new Data.VisionDbContext())
                return Mappers.Map<IList<Entities.MapPLC>, IList<MapPLCModel>>(context.MapPLCs.Where(x => x.VisionViewId == visionViewId && !x.IsDeleted).OrderBy(x => x.Id).ToList());
        }

        public static MapPLCModel GetById(int id)
        {
            using (var context = new Data.VisionDbContext())
            {
                var entity = context.MapPLCs.FirstOrDefault(x => x.Id == id && !x.IsDeleted);
                return entity == null ? null : Mappers.Map<Entities.MapPLC, MapPLCModel>(entity);
            }
        }

        public static bool Delete(int id)
        {
            using (var context = new Data.VisionDbContext())
            {
                var entity = context.MapPLCs.FirstOrDefault(x => x.Id == id && !x.IsDeleted);
                if (entity == null) return false;
                entity.IsDeleted = true;
                entity.UpdateDateTime = DateTime.UtcNow;
                context.SaveChanges();
                return true;
            }
        }

        private static void Validate(MapPLCModel model)
        {
            if (model == null) throw new ArgumentNullException("model");
            if (model.VisionViewId <= 0) throw new ArgumentException("VisionViewId is required.");
            if (string.IsNullOrWhiteSpace(model.AddressRegister)) throw new ArgumentException("AddressRegister is required.");
        }

        private static int GetAccessType(MapPLCModel model) =>
            (int)(model.IsTrigger && model.AccessType != VisionViewers.Enum.PlcAccessTypeEnum.Read
                ? VisionViewers.Enum.PlcAccessTypeEnum.ReadWrite : model.AccessType);
    }

    public static class MapLightControllerService
    {
        public static MapLightControllerModel Save(MapLightControllerModel model)
        {
            Validate(model);
            using (var context = new Data.VisionDbContext())
            {
                var now = DateTime.UtcNow;
                var entity = Mappers.Map<MapLightControllerModel, Entities.MapLightController>(model);
                entity.CreateDateTime = now;
                entity.UpdateDateTime = now;
                entity.IsDeleted = false;
                context.MapLightControllers.Add(entity);
                context.SaveChanges();
                return Mappers.Map<Entities.MapLightController, MapLightControllerModel>(entity);
            }
        }

        public static bool Update(MapLightControllerModel model)
        {
            Validate(model);
            using (var context = new Data.VisionDbContext())
            {
                var entity = context.MapLightControllers.FirstOrDefault(x => x.Id == model.Id && !x.IsDeleted);
                if (entity == null) return false;
                entity.VisionViewId = model.VisionViewId;
                entity.COM = model.COM;
                entity.Value = model.Value;
                entity.UpdateDateTime = DateTime.UtcNow;
                context.SaveChanges();
                return true;
            }
        }

        public static IList<MapLightControllerModel> GetByVisionViewId(int visionViewId)
        {
            using (var context = new Data.VisionDbContext())
                return Mappers.Map<IList<Entities.MapLightController>, IList<MapLightControllerModel>>(context.MapLightControllers.Where(x => x.VisionViewId == visionViewId && !x.IsDeleted).OrderBy(x => x.Id).ToList());
        }

        public static MapLightControllerModel GetById(int id)
        {
            using (var context = new Data.VisionDbContext())
            {
                var entity = context.MapLightControllers.FirstOrDefault(x => x.Id == id && !x.IsDeleted);
                return entity == null ? null : Mappers.Map<Entities.MapLightController, MapLightControllerModel>(entity);
            }
        }

        public static bool Delete(int id)
        {
            using (var context = new Data.VisionDbContext())
            {
                var entity = context.MapLightControllers.FirstOrDefault(x => x.Id == id && !x.IsDeleted);
                if (entity == null) return false;
                entity.IsDeleted = true;
                entity.UpdateDateTime = DateTime.UtcNow;
                context.SaveChanges();
                return true;
            }
        }

        private static void Validate(MapLightControllerModel model)
        {
            if (model == null) throw new ArgumentNullException("model");
            if (model.VisionViewId <= 0) throw new ArgumentException("VisionViewId is required.");
            if (model.Value < 0 || model.Value > 255) throw new ArgumentOutOfRangeException("model.Value", "Light value must be between 0 and 255.");
        }
    }

    public static class VisionViewSettingService
    {
        public static VisionViewSettingModel Save(VisionViewSettingModel model)
        {
            Validate(model);
            using (var context = new Data.VisionDbContext())
            {
                var now = DateTime.UtcNow;
                var entity = Mappers.Map<VisionViewSettingModel, Entities.VisionViewSetting>(model);
                entity.ToolResultName = model.ToolResultName.Trim();
                entity.CreateDateTime = now;
                entity.UpdateDateTime = now;
                entity.IsDeleted = false;
                context.VisionViewSettings.Add(entity);
                context.SaveChanges();
                return Mappers.Map<Entities.VisionViewSetting, VisionViewSettingModel>(entity);
            }
        }

        public static bool Update(VisionViewSettingModel model)
        {
            Validate(model);
            using (var context = new Data.VisionDbContext())
            {
                var entity = context.VisionViewSettings.FirstOrDefault(x => x.Id == model.Id && !x.IsDeleted);
                if (entity == null) return false;
                entity.VisionViewId = model.VisionViewId;
                entity.ToolName = model.ToolName;
                entity.ToolResultName = model.ToolResultName.Trim();
                entity.ColumnsJson = model.ColumnsJson;
                entity.UpdateDateTime = DateTime.UtcNow;
                context.SaveChanges();
                return true;
            }
        }

        public static IList<VisionViewSettingModel> GetByVisionViewId(int visionViewId)
        {
            using (var context = new Data.VisionDbContext())
                return Mappers.Map<IList<Entities.VisionViewSetting>, IList<VisionViewSettingModel>>(context.VisionViewSettings.Where(x => x.VisionViewId == visionViewId && !x.IsDeleted).OrderBy(x => x.ToolName).ToList());
        }

        public static VisionViewSettingModel GetById(int id)
        {
            using (var context = new Data.VisionDbContext())
            {
                var entity = context.VisionViewSettings.FirstOrDefault(x => x.Id == id && !x.IsDeleted);
                return entity == null ? null : Mappers.Map<Entities.VisionViewSetting, VisionViewSettingModel>(entity);
            }
        }

        public static bool Delete(int id)
        {
            using (var context = new Data.VisionDbContext())
            {
                var entity = context.VisionViewSettings.FirstOrDefault(x => x.Id == id && !x.IsDeleted);
                if (entity == null) return false;
                entity.IsDeleted = true;
                entity.UpdateDateTime = DateTime.UtcNow;
                context.SaveChanges();
                return true;
            }
        }

        private static void Validate(VisionViewSettingModel model)
        {
            if (model == null) throw new ArgumentNullException("model");
            if (model.VisionViewId <= 0) throw new ArgumentException("VisionViewId is required.");
            if (string.IsNullOrWhiteSpace(model.ToolName)) throw new ArgumentException("ToolName is required.");
            if (string.IsNullOrWhiteSpace(model.ToolResultName) || model.ToolResultName.Trim().Length > 256) throw new ArgumentException("ToolResultName is required (up to 256 characters).");
            if (string.IsNullOrWhiteSpace(model.ColumnsJson)) throw new ArgumentException("ColumnsJson is required.");
        }
    }
}
