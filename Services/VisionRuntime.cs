using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using VisionViewers.Data;
using VisionViewers.Enum;
using VisionViewers.Models;
using VM.Core;

namespace VisionViewers.Services
{
    internal static class VisionRuntime
    {
        internal sealed class Tool
        {
            public string Key { get; set; }
            public string Label { get; set; }
            public VmModule Module { get; set; }
            public override string ToString() => Label;
        }

        private static readonly Dictionary<string, VmProcedure> Flows = new Dictionary<string, VmProcedure>(StringComparer.Ordinal);
        private static readonly SemaphoreSlim RunGate = new SemaphoreSlim(1);
        private static VmSolution _solution;
        private static bool _initialized;
        public static string Status { get; private set; } = "Chưa cấu hình Solution chung.";
        public static string LoadError { get; private set; }
        public static string ActivePath { get; private set; }
        public static int PendingRuns { get; private set; } // UI thread only
        public static string[] FlowNames => Flows.Keys.ToArray();

        public static void Initialize(string path)
        {
            if (_initialized) return;
            _initialized = true;
            if (string.IsNullOrWhiteSpace(path)) return;
            try
            {
                var fullPath = AppSettingsService.ValidateSolutionPath(path);
                VmSolution.Load(fullPath);
                _solution = VmSolution.Instance ?? throw new InvalidOperationException("VmSolution.Instance = null (kiểm tra SDK x64).");
                var processes = _solution.GetAllProcedureList();
                foreach (var item in (processes.astProcessInfo ?? Array.Empty<ProcessInfo>()).Take((int)processes.nNum))
                    if (_solution[item.strProcessName] is VmProcedure procedure) Flows.Add(item.strProcessName, procedure);
                ActivePath = fullPath;
                Status = Flows.Count == 0 ? "Solution không có Flow." : null;
            }
            catch (Exception ex)
            {
                Flows.Clear();
                LoadError = ex.Message;
                Status = "Không thể nạp Solution: " + LoadError;
                Log(ex);
            }
        }

        public static void Shutdown()
        {
            Flows.Clear();
            try { _solution?.CloseSolution(); }
            catch (Exception ex) { Log(ex); }
            try { _solution?.Dispose(); }
            catch (Exception ex) { Log(ex); }
            _solution = null;
        }

        public static bool TryGetFlow(string name, out VmProcedure procedure) => Flows.TryGetValue(name ?? "", out procedure);

        internal sealed class OutputChoice
        {
            public string Key { get; set; }
            public string Label { get; set; }
            public VmIO IO { get; set; }
            public override string ToString() => Label;
        }

        public static IList<OutputChoice> GetOutputs(VmModule module)
        {
            var outputs = new List<OutputChoice>();
            if (module == null) return outputs;
            foreach (var io in module.Outputs)
            {
                var key = (module.FullName ?? module.Name ?? "") + "::" + (io.UniqueName ?? io.Name ?? "");
                if (string.IsNullOrWhiteSpace(key)) continue;
                outputs.Add(new OutputChoice { Key = key, Label = (io.ModulePathName ?? io.Name ?? key) + "  [" + io.TypeName + "]", IO = io });
            }
            return outputs;
        }

        public static IList<Tool> GetTools(string flow)
        {
            var tools = new List<Tool>();
            if (TryGetFlow(flow, out var procedure)) AddTools(procedure, "", "", tools);
            return tools;
        }

        private static void AddTools(VmModuleSet parent, string keyPrefix, string labelPrefix, IList<Tool> tools)
        {
            foreach (VmModule module in parent.Modules)
            {
                var group = module as VmModuleSet;
                var name = module.Name ?? "";
                var key = keyPrefix + Uri.EscapeDataString(name);
                var label = labelPrefix + name;
                tools.Add(new Tool { Key = key, Label = label + (group != null ? " [Nhóm]" : ""), Module = module });
                if (group != null) AddTools(group, key + "/", label + " / ", tools);
            }
        }

        private sealed class ToolRunResult
        {
            public string Status { get; set; }
            public IList<ResultValue> Values { get; set; }
        }

        public static async Task<string> RunOnceAsync(int viewId, string flow, VmProcedure procedure, IList<Tool> tools,
            Action started, Func<IList<ResultValue>, Task<string>> resultAvailable)
        {
            PendingRuns++;
            try
            {
                await RunGate.WaitAsync();
                try
                {
                    started();
                    return await Task.Run(async () =>
                    {
                        procedure.SyncRun();
                        if (procedure.IsRunOK == false) return "Flow báo lượt chạy không thành công; không lưu kết quả.";
                        var result = SaveToolResult(viewId, flow, tools, procedure.IsRunOK == true);
                        if (result.Values != null && resultAvailable != null)
                        {
                            var writeStatus = await resultAvailable(result.Values).ConfigureAwait(false);
                            if (!string.IsNullOrWhiteSpace(writeStatus)) result.Status += " " + writeStatus;
                        }
                        return result.Status;
                    });
                }
                finally { RunGate.Release(); }
            }
            finally { PendingRuns--; }
        }

        public static async Task<bool> ResetDataAsync(int viewId)
        {
            PendingRuns++;
            try
            {
                await RunGate.WaitAsync();
                try { return await Task.Run(() => ResultService.ResetData(viewId)); }
                finally { RunGate.Release(); }
            }
            finally { PendingRuns--; }
        }

        public static async Task<int> ResetAllDataAsync()
        {
            PendingRuns++;
            try
            {
                await RunGate.WaitAsync();
                try { return await Task.Run(() => ResultService.ResetAllData()); }
                finally { RunGate.Release(); }
            }
            finally { PendingRuns--; }
        }

        private static ToolRunResult SaveToolResult(int viewId, string flow, IList<Tool> tools, bool isOk)
        {
            using (var db = new VisionDbContext())
            {
                if (!db.VisionViews.Any(x => x.Id == viewId && x.Flow == flow && !x.IsDeleted))
                    return new ToolRunResult { Status = "View đã đổi cấu hình." };
                var config = db.VisionViewSettings.SingleOrDefault(x => x.VisionViewId == viewId && !x.IsDeleted);
                var module = config == null ? null : tools.FirstOrDefault(x => x.Key == config.ToolName)?.Module;
                if (module == null) return new ToolRunResult { Status = "Chưa có Tool Result hợp lệ; không lưu kết quả." };
                var columns = config.ColumnsJson.JsonDeserialize<List<GridColumnSetting>>();
                if (columns == null || columns.Count == 0) return new ToolRunResult { Status = "Tool Result chưa có cột; không lưu kết quả." };
                var values = new List<ResultValue>();
                foreach (var column in columns.OrderBy(x => x.Order))
                {
                    var prefix = (module.FullName ?? module.Name ?? "") + "::";
                    var ioKey = column.Output != null && column.Output.StartsWith(prefix, StringComparison.Ordinal)
                        ? column.Output.Substring(prefix.Length) : column.Output;
                    var io = module.Outputs.FirstOrDefault(x => x.UniqueName == ioKey ||
                        (string.IsNullOrEmpty(x.UniqueName) && x.Name == ioKey));
                    if (io == null) io = module.Outputs.FirstOrDefault(x => x.Name == column.Name);
                    var raw = io?.GetCurValue();
                    if (raw == null) return new ToolRunResult { Status = "Không đọc được output '" + column.Output + "'; không lưu kết quả." };
                    string value = raw is System.Collections.IEnumerable sequence && !(raw is string)
                        ? string.Join(", ", sequence.Cast<object>().Select(x => Convert.ToString(x, CultureInfo.InvariantCulture)))
                        : Convert.ToString(raw, CultureInfo.InvariantCulture);
                    values.Add(new ResultValue { ColumnName = column.Name, Value = value });
                }
                if (!ResultService.Add(new ResultModel { VisionViewId = viewId, IsOk = isOk, Value = values }))
                    return new ToolRunResult { Status = "Không lưu được kết quả." };
                return new ToolRunResult { Status = "Đã lưu kết quả.", Values = values };
            }
        }
        public static void Log(Exception ex)
        {
            try { LoggingService.Add(ex.ToString(), LoggingTypeEnum.VisionView); }
            catch { /* Preserve original error. */ }
        }
    }
}
