using System;
using System.Collections.Generic;
using System.Linq;
using VisionViewers.Models;

namespace VisionViewers.Services
{
    public enum ResultRangeMode
    {
        CurrentVersion = 0,
        ByDate = 1,
        Latest = 2
    }

    public static class ResultService
    {
        public static bool Add(ResultModel model)
        {
            if (model == null) throw new ArgumentNullException("model");
            using (var context = new Data.VisionDbContext())
            {
                var solution = context.VisionViews.FirstOrDefault(x => x.Id == model.VisionViewId && !x.IsDeleted);
                if (solution == null) return false;
                var entity = Mappers.Map<ResultModel, Entities.Result>(model);
                entity.ResultVersion = solution.ResultVersion;
                entity.CreateDateTime = DateTime.UtcNow;
                context.Results.Add(entity);
                context.SaveChanges();
                model.Id = entity.Id;
                model.ResultVersion = entity.ResultVersion;
                model.CreateDateTime = new DateTimeOffset(entity.CreateDateTime).ToUnixTimeMilliseconds();
                return true;
            }
        }

        public static bool AddRange(int visionViewId, IList<ResultModel> results)
        {
            if (results == null) throw new ArgumentNullException("results");
            using (var context = new Data.VisionDbContext())
            {
                var solution = context.VisionViews.FirstOrDefault(x => x.Id == visionViewId && !x.IsDeleted);
                if (solution == null) return false;
                var now = DateTime.UtcNow;
                foreach (var model in results)
                {
                    model.VisionViewId = visionViewId;
                    model.ResultVersion = solution.ResultVersion;
                    var entity = Mappers.Map<ResultModel, Entities.Result>(model);
                    entity.CreateDateTime = now;
                    context.Results.Add(entity);
                }
                context.SaveChanges();
                return true;
            }
        }

        // Kept for existing callers; visionViewId is authoritative for every row.
        public static bool SaveResults(int visionViewId, IList<ResultModel> results)
        {
            return AddRange(visionViewId, results);
        }

        public static bool ResetData(int visionViewId)
        {
            using (var context = new Data.VisionDbContext())
            using (var transaction = context.Database.BeginTransaction())
            {
                var solution = context.VisionViews.FirstOrDefault(x => x.Id == visionViewId && !x.IsDeleted);
                if (solution == null) return false;
                checked { solution.ResultVersion++; }
                solution.UpdateDateTime = DateTime.UtcNow;
                context.SaveChanges();
                transaction.Commit();
                return true;
            }
        }

        public static int ResetAllData()
        {
            using (var context = new Data.VisionDbContext())
            using (var transaction = context.Database.BeginTransaction())
            {
                var solutions = context.VisionViews.Where(x => !x.IsDeleted).ToList();
                foreach (var solution in solutions)
                {
                    checked { solution.ResultVersion++; }
                    solution.UpdateDateTime = DateTime.UtcNow;
                }
                context.SaveChanges();
                transaction.Commit();
                return solutions.Count;
            }
        }

        public static IList<ResultModel> GetCurrentVersion(int visionViewId)
        {
            using (var context = new Data.VisionDbContext())
            {
                var solution = context.VisionViews.FirstOrDefault(x => x.Id == visionViewId && !x.IsDeleted);
                if (solution == null) return new List<ResultModel>();
                return Map(context.Results.Where(x => x.VisionViewId == visionViewId && x.ResultVersion == solution.ResultVersion)
                    .OrderByDescending(x => x.CreateDateTime).ToList());
            }
        }

        public static IList<ResultModel> GetByDate(int visionViewId, DateTime fromUtc, DateTime toUtc, bool currentVersionOnly = true)
        {
            using (var context = new Data.VisionDbContext())
            {
                var query = context.Results.Where(x => x.VisionViewId == visionViewId && x.CreateDateTime >= fromUtc && x.CreateDateTime < toUtc);
                if (currentVersionOnly)
                {
                    var version = context.VisionViews.Where(x => x.Id == visionViewId && !x.IsDeleted).Select(x => (int?)x.ResultVersion).FirstOrDefault();
                    if (!version.HasValue) return new List<ResultModel>();
                    query = query.Where(x => x.ResultVersion == version.Value);
                }
                return Map(query.OrderByDescending(x => x.CreateDateTime).ToList());
            }
        }

        public static IList<ResultModel> GetLatest(int visionViewId, int count, bool currentVersionOnly = true)
        {
            if (count < 1) throw new ArgumentOutOfRangeException("count");
            using (var context = new Data.VisionDbContext())
            {
                var query = context.Results.Where(x => x.VisionViewId == visionViewId);
                if (currentVersionOnly)
                {
                    var version = context.VisionViews.Where(x => x.Id == visionViewId && !x.IsDeleted).Select(x => (int?)x.ResultVersion).FirstOrDefault();
                    if (!version.HasValue) return new List<ResultModel>();
                    query = query.Where(x => x.ResultVersion == version.Value);
                }
                return Map(query.OrderByDescending(x => x.CreateDateTime).ThenByDescending(x => x.Id).Take(count).ToList());
            }
        }

        public static IList<ResultModel> Get(int visionViewId, ResultRangeMode mode, DateTime? fromUtc = null, DateTime? toUtc = null, int latestCount = 100)
        {
            switch (mode)
            {
                case ResultRangeMode.CurrentVersion: return GetCurrentVersion(visionViewId);
                case ResultRangeMode.ByDate:
                    if (!fromUtc.HasValue || !toUtc.HasValue || fromUtc.Value >= toUtc.Value)
                        throw new ArgumentException("A valid UTC date range is required.");
                    return GetByDate(visionViewId, fromUtc.Value, toUtc.Value);
                case ResultRangeMode.Latest: return GetLatest(visionViewId, latestCount);
                default: throw new ArgumentOutOfRangeException("mode");
            }
        }

        private static IList<ResultModel> Map(IList<Entities.Result> entities)
        {
            return Mappers.Map<IList<Entities.Result>, IList<ResultModel>>(entities);
        }
    }
}
