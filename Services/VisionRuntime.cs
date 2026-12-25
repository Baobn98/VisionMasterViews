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
            _initialized = false;
            ActivePath = null;
            LoadError = null;
            Status = "Chưa cấu hình Solution chung.";
        }

        public static bool RefreshFlows()
        {
            if (_solution == null) return false;
            try
            {
                var refreshedFlows = new Dictionary<string, VmProcedure>(StringComparer.Ordinal);
                var processes = _solution.GetAllProcedureList();
                foreach (var item in (processes.astProcessInfo ?? Array.Empty<ProcessInfo>()).Take((int)processes.nNum))
                    if (_solution[item.strProcessName] is VmProcedure procedure)
                        refreshedFlows[item.strProcessName] = procedure;

                Flows.Clear();
                foreach (var flow in refreshedFlows) Flows.Add(flow.Key, flow.Value);
                LoadError = null;
                Status = Flows.Count == 0 ? "Solution không có Flow." : null;
                return Flows.Count != 0;
            }
            catch (Exception ex)
            {
                LoadError = ex.Message;
                Status = "Không thể làm mới Flow: " + LoadError;
                Log(ex);
                return false;
            }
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

        public static IList<OutputChoice> GetBooleanOutputs(string flow)
        {
            return GetTools(flow).SelectMany(tool => GetOutputs(tool.Module))
                .Where(output => IsBooleanTypeName(output.IO?.TypeName)).ToList();
        }

        private static bool IsBooleanTypeName(string typeName) =>
            string.Equals(typeName?.Trim(), "Boolean", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(typeName?.Trim(), "bool", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(typeName?.Trim(), "System.Boolean", StringComparison.OrdinalIgnoreCase);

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
            public bool? Verdict { get; set; }
            public string VerdictAddress { get; set; }
        }

        public static async Task<string> RunOnceAsync(int viewId, string flow, VmProcedure procedure, IList<Tool> tools,
            Action started, Func<IList<ResultValue>, bool?, string, Task<string>> resultAvailable)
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
                            var writeStatus = await resultAvailable(result.Values, result.Verdict, result.VerdictAddress).ConfigureAwait(false);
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
                var view = db.VisionViews.SingleOrDefault(x => x.Id == viewId && x.Flow == flow && !x.IsDeleted);
                if (view == null) return new ToolRunResult { Status = "View đã đổi cấu hình." };
                bool? verdict = null;
                var verdictAddress = view.OkNgPlcAddress?.Trim();
                var hasOutput = !string.IsNullOrWhiteSpace(view.OkNgOutputKey);
                var hasAddress = !string.IsNullOrWhiteSpace(verdictAddress);
                if (hasOutput != hasAddress)
                    return new ToolRunResult { Status = "Cấu hình OK/NG chưa đủ output hoặc địa chỉ; không ghi PLC." };
                if (hasOutput)
                {
                    var choice = GetBooleanOutputs(flow).FirstOrDefault(x => x.Key == view.OkNgOutputKey);
                    var rawVerdict = choice?.IO?.GetCurValue();
                    if (!(rawVerdict is bool))
                        return new ToolRunResult { Status = "Không đọc được Boolean OK/NG output; không ghi PLC." };
                    verdict = (bool)rawVerdict;
                }
                var config = db.VisionViewSettings.SingleOrDefault(x => x.VisionViewId == viewId && !x.IsDeleted);
                var module = config == null ? null : tools.FirstOrDefault(x => x.Key == config.ToolName)?.Module;
                if (module == null && !verdict.HasValue) return new ToolRunResult { Status = "Chưa có Tool Result hợp lệ; không lưu kết quả." };
                var columns = config == null ? new List<GridColumnSetting>() : config.ColumnsJson.JsonDeserialize<List<GridColumnSetting>>();
                if (columns == null) return new ToolRunResult { Status = "Tool Result chứa cấu hình cột không hợp lệ; không lưu kết quả." };
                if (columns.Count == 0 && !verdict.HasValue) return new ToolRunResult { Status = "Tool Result chưa có cột; không lưu kết quả." };
                var values = new List<ResultValue>();
                foreach (var column in columns.OrderBy(x => x.Order))
                {
                    if (module == null) break;
                    var prefix = (module.FullName ?? module.Name ?? "") + "::";
                    var ioKey = column.Output != null && column.Output.StartsWith(prefix, StringComparison.Ordinal)
                        ? column.Output.Substring(prefix.Length) : column.Output;
                    var io = module.Outputs.FirstOrDefault(x => x.UniqueName == ioKey ||
                        (string.IsNullOrEmpty(x.UniqueName) && x.Name == ioKey));
                    if (io == null) io = module.Outputs.FirstOrDefault(x => x.Name == column.Name);
                    var raw = io?.GetCurValue();
                    if (raw == null)
                        return verdict.HasValue
                            ? new ToolRunResult { Status = "Không đọc được output '" + column.Output + "'; không lưu Tool Result.", Values = new List<ResultValue>(), Verdict = verdict, VerdictAddress = verdictAddress }
                            : new ToolRunResult { Status = "Không đọc được output '" + column.Output + "'; không lưu kết quả." };
                    string value = raw is System.Collections.IEnumerable sequence && !(raw is string)
                        ? string.Join(", ", sequence.Cast<object>().Select(x => Convert.ToString(x, CultureInfo.InvariantCulture)))
                        : Convert.ToString(raw, CultureInfo.InvariantCulture);
                    values.Add(new ResultValue { ColumnName = column.Name, Value = value });
                }
                if (!ResultService.Add(new ResultModel { VisionViewId = viewId, IsOk = verdict ?? isOk, Value = values }))
                    return new ToolRunResult { Status = "Không lưu được kết quả." };
                return new ToolRunResult { Status = "Đã lưu kết quả.", Values = values, Verdict = verdict, VerdictAddress = verdictAddress };
            }
        }
        public static void Log(Exception ex)
        {
            try { LoggingService.Add(ex.ToString(), LoggingTypeEnum.VisionView); }
            catch { /* Preserve original error. */ }
        }
    }
}
