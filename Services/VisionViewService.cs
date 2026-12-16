using System;
using System.Collections.Generic;
using System.Linq;
using VisionViewers.Models;

namespace VisionViewers.Services
{
    public static class VisionViewService
    {
        public static VisionViewModel SaveVisionView(VisionViewModel model)
        {
            if (model == null) throw new ArgumentNullException("model");
            using (var context = new Data.VisionDbContext())
            {
                var now = DateTime.UtcNow;
                var entity = Mappers.Map<VisionViewModel, Entities.VisionView>(model);
                entity.CreateDateTime = now;
                entity.UpdateDateTime = now;
                entity.ResultVersion = 1;
                context.VisionViews.Add(entity);
                context.SaveChanges();
                return Mappers.Map<Entities.VisionView, VisionViewModel>(entity);
            }
        }

        public static bool UpdateVisionView(VisionViewModel model)
        {
            if (model == null) throw new ArgumentNullException("model");
            using (var context = new Data.VisionDbContext())
            {
                var entity = context.VisionViews.FirstOrDefault(x => x.Id == model.Id && !x.IsDeleted);
                if (entity == null) return false;
                entity.PLCId = model.PLCId;
                entity.LightControllerId = model.LightControllerId;
                entity.Flow = model.Flow;
                entity.Name = model.Name;
                entity.Description = model.Description;
                entity.CameraIP = model.CameraIP;
                entity.CameraPort = model.CameraPort;
                entity.IsLoad = model.IsLoad;
                entity.UpdateDateTime = DateTime.UtcNow;
                context.SaveChanges();
                return true;
            }
        }

        public static IList<VisionViewModel> GetVisionViewModels()
        {
            using (var context = new Data.VisionDbContext())
            {
                var entities = context.VisionViews.Where(x => !x.IsDeleted).OrderBy(x => x.Name).ToList();
                var models = Mappers.Map<IList<Entities.VisionView>, IList<VisionViewModel>>(entities);
                var triggers = context.MapPLCs
                    .Where(x => x.IsTrigger && !x.IsDeleted && !x.VisionView.IsDeleted)
                    .Select(x => new { x.VisionViewId, x.AddressRegister, x.AccessType })
                    .ToList();
                foreach (var model in models)
                {
                    var trigger = triggers.FirstOrDefault(x => x.VisionViewId == model.Id);
                    model.PLCTriggerAddress = trigger?.AddressRegister;
                    if (trigger != null) model.PLCTriggerAccessType = (Enum.PlcAccessTypeEnum)trigger.AccessType;
                }
                return models;
            }
        }

        public static VisionViewModel GetVisionViewModelById(int id)
        {
            using (var context = new Data.VisionDbContext())
            {
                var entity = context.VisionViews.FirstOrDefault(x => x.Id == id && !x.IsDeleted);
                return entity == null ? null : Mappers.Map<Entities.VisionView, VisionViewModel>(entity);
            }
        }

        public static VisionViewModel GetVisionViewModelByName(string name)
        {
            using (var context = new Data.VisionDbContext())
            {
                var entity = context.VisionViews.FirstOrDefault(x => x.Name == name && !x.IsDeleted);
                return entity == null ? null : Mappers.Map<Entities.VisionView, VisionViewModel>(entity);
            }
        }

        public static void SaveSelectedTool(int id, string flow, string tool)
        {
            SqlLite.SqlLiteConnect.Execute("UPDATE VisionViews SET SelectedTool = @tool WHERE Id = @id AND Flow = @flow AND IsDeleted = 0;",
                SqlLite.SqlLiteConnect.Parameter("@tool", tool), SqlLite.SqlLiteConnect.Parameter("@id", id),
                SqlLite.SqlLiteConnect.Parameter("@flow", flow));
        }

        public static bool SetIsLoad(int id, bool isLoad)
        {
            using (var context = new Data.VisionDbContext())
            {
                var entity = context.VisionViews.FirstOrDefault(x => x.Id == id && !x.IsDeleted);
                if (entity == null) return false;
                entity.IsLoad = isLoad;
                entity.UpdateDateTime = DateTime.UtcNow;
                context.SaveChanges();
                return true;
            }
        }
    }
}
