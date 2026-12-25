using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net;
using Newtonsoft.Json;
using VisionViewers.Data;
using VisionViewers.Entities;
using VisionViewers.Enum;
using VisionViewers.Models;

namespace VisionViewers.Services
{
    // One context/transaction is needed here; the individual CRUD services own their contexts.
    internal static class SettingsEditorService
    {
        internal sealed class Session
        {
            public DeviceDraft[] Plcs { get; set; }
            public DeviceDraft[] Controllers { get; set; }
            public GatewayDraft Gateway { get; set; } = new GatewayDraft();
            public BindingList<VisionViewDraft> VisionViews { get; } = new BindingList<VisionViewDraft>();
            internal string Baseline { get; set; }
        }

        internal sealed class GatewayDraft
        {
            public bool Enabled { get; set; }
            public string RestBaseUrl { get; set; } = "";
            public string RestPath { get; set; } = "";
            public string RestMethod { get; set; } = "GET";
            public int RestTimeoutMs { get; set; } = 5000;
            public string RestUsername { get; set; } = "";
            public string RestPassword { get; set; } = "";
            public string MqttHost { get; set; } = "";
            public int MqttPort { get; set; } = 1883;
            public string MqttClientId { get; set; } = "";
            public string MqttTopic { get; set; } = "";
            public int MqttQos { get; set; }
            public int MqttKeepAliveSeconds { get; set; } = 60;
            public string MqttUsername { get; set; } = "";
            public string MqttPassword { get; set; } = "";
        }

        internal sealed class DeviceDraft
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Ip { get; set; }
            public int Port { get; set; }
            public override string ToString() => Name + " · " + Ip;
        }

        internal sealed class VisionViewDraft
        {
            public int Id { get; set; }
            public string Name { get; set; } = "New VisionView";
            public string DisplayName => string.IsNullOrWhiteSpace(Name) ? "Untitled VisionView" : Name.Trim();
            public string Flow { get; set; } = "";
            public DeviceDraft Plc { get; set; }
            public DeviceDraft Controller { get; set; }
            public int TriggerMappingId { get; set; }
            public string TriggerAddress { get; set; } = "";
            public bool ResetTrigger { get; set; } = true;
            public string OkNgOutputKey { get; set; } = "";
            public string OkNgPlcAddress { get; set; } = "";
            public int LightMappingId { get; set; }
            public bool HasLightMapping { get; set; }
            public string Com { get; set; } = "";
            public int LightValue { get; set; }
            public BindingList<PlcMappingDraft> Mappings { get; } = new BindingList<PlcMappingDraft>();
            public BindingList<ToolDraft> Tools { get; } = new BindingList<ToolDraft>();
        }

        internal sealed class PlcMappingDraft
        {
            public int Id { get; set; }
            public string Address { get; set; } = "";
            public string ColumnName { get; set; } = "";
            public string Sig300Tag { get; set; } = "";
            public decimal Multiplier { get; set; } = 100m;
            public string Access { get; set; } = nameof(PlcAccessTypeEnum.Read);
        }

        internal sealed class ToolDraft
        {
            public int Id { get; set; }
            public string Name { get; set; } = "";
            public string ToolResultName { get; set; } = "";
            public string InvalidJson { get; set; }
            public List<ColumnDraft> Columns { get; } = new List<ColumnDraft>();
            public override string ToString() => string.IsNullOrWhiteSpace(ToolResultName) ? (string.IsNullOrWhiteSpace(Name) ? "Untitled tool" : Name.Trim()) : ToolResultName.Trim();
        }

        internal sealed class ColumnDraft
        {
            public string Number { get; set; }
            public string Name { get; set; } = "";
            public string Output { get; set; } = "";
        }

        internal sealed class ValidationError : InvalidOperationException
        {
            public ValidationError(string message, string field = null, VisionViewDraft solution = null,
                ToolDraft tool = null, DeviceDraft device = null) : base(message)
            { Field = field; VisionView = solution; Tool = tool; Device = device; }
            public string Field { get; }
            public VisionViewDraft VisionView { get; }
            public ToolDraft Tool { get; }
            public DeviceDraft Device { get; }
        }

        public static Session Load()
        {
            using (var db = new VisionDbContext())
            {
                var session = Read(db);
                session.Baseline = Snapshot(session);
                return session;
            }
        }

        public static string Snapshot(Session session) => JsonConvert.SerializeObject(session);

        private static Session Read(VisionDbContext db)
        {
            var session = new Session
            {
                Plcs = db.PLCs.Where(x => !x.IsDeleted).OrderBy(x => x.Id).ToList()
                    .Select(x => new DeviceDraft { Id = x.Id, Name = x.Name, Ip = x.IP, Port = x.Port }).ToArray(),
                Controllers = db.LightControllers.Where(x => !x.IsDeleted).OrderBy(x => x.Id).ToList()
                    .Select(x => new DeviceDraft { Id = x.Id, Name = "Controller #" + x.Id, Ip = x.IP, Port = x.Port }).ToArray(),
                Gateway = db.Sig300GatewayConfigurations.Select(x => new GatewayDraft { Enabled = x.Enabled, RestBaseUrl = x.RestBaseUrl, RestPath = x.RestPath, RestMethod = x.RestMethod, RestTimeoutMs = x.RestTimeoutMs, RestUsername = x.RestUsername, RestPassword = x.RestPassword, MqttHost = x.MqttHost, MqttPort = x.MqttPort, MqttClientId = x.MqttClientId, MqttTopic = x.MqttTopic, MqttQos = x.MqttQos, MqttKeepAliveSeconds = x.MqttKeepAliveSeconds, MqttUsername = x.MqttUsername, MqttPassword = x.MqttPassword }).FirstOrDefault() ?? new GatewayDraft()
            };
            var mappings = db.MapPLCs.Where(x => !x.IsDeleted && !x.VisionView.IsDeleted).OrderBy(x => x.Id).ToList().ToLookup(x => x.VisionViewId);
            var lights = db.MapLightControllers.Where(x => !x.IsDeleted).OrderBy(x => x.Id).ToList();
            var duplicate = lights.GroupBy(x => x.VisionViewId).FirstOrDefault(x => x.Count() > 1);
            if (duplicate != null)
                throw new ValidationError($"VisionView #{duplicate.Key} has multiple active light mappings. Resolve the duplicate records before opening Settings.");
            var lightByVisionView = lights.ToDictionary(x => x.VisionViewId);
            var tools = db.VisionViewSettings.Where(x => !x.IsDeleted && !x.VisionView.IsDeleted).OrderBy(x => x.Id).ToList().ToLookup(x => x.VisionViewId);
            foreach (var solution in db.VisionViews.Where(x => !x.IsDeleted).OrderBy(x => x.Id).ToList())
            {
                var draft = new VisionViewDraft
                {
                    Id = solution.Id, Name = solution.Name, Flow = solution.Flow,
                    Plc = ResolveDevice(session.Plcs, solution.PLCId),
                    Controller = ResolveDevice(session.Controllers, solution.LightControllerId),
                    OkNgOutputKey = solution.OkNgOutputKey ?? "",
                    OkNgPlcAddress = solution.OkNgPlcAddress ?? ""
                };
                foreach (var map in mappings[solution.Id])
                {
                    if (map.IsTrigger)
                    {
                        draft.TriggerMappingId = map.Id;
                        draft.TriggerAddress = map.AddressRegister;
                        draft.ResetTrigger = map.AccessType == (int)PlcAccessTypeEnum.ReadWrite;
                    }
                    else
                        draft.Mappings.Add(new PlcMappingDraft { Id = map.Id, Address = map.AddressRegister, ColumnName = map.ColumnName ?? "", Sig300Tag = map.Sig300Tag ?? "", Multiplier = map.Multiplier, Access = ((PlcAccessTypeEnum)map.AccessType).ToString() });
                }
                if (lightByVisionView.TryGetValue(solution.Id, out var light))
                {
                    draft.LightMappingId = light.Id;
                    draft.HasLightMapping = true;
                    draft.Com = light.COM;
                    draft.LightValue = light.Value;
                }
                foreach (var tool in tools[solution.Id])
                {
                    var item = new ToolDraft { Id = tool.Id, Name = tool.ToolName, ToolResultName = tool.ToolResultName };
                    try
                    {
                        var columns = JsonConvert.DeserializeObject<List<GridColumnSetting>>(tool.ColumnsJson);
                        if (columns == null || columns.Any(x => x == null)) throw new JsonSerializationException();
                        var resultModule = VisionRuntime.GetTools(solution.Flow).FirstOrDefault(x => x.Key == tool.ToolName)?.Module;
                        var vmOutputs = VisionRuntime.GetOutputs(resultModule);
                        item.Columns.AddRange(columns.OrderBy(x => x.Order).Select(x => new ColumnDraft
                        {
                            Number = x.Order.ToString(), Name = x.Name,
                            Output = string.IsNullOrWhiteSpace(x.Output) ? vmOutputs.FirstOrDefault(o => o.IO.Name == x.Name)?.Key ?? x.Name : x.Output
                        }));
                    }
                    catch (JsonException) { item.InvalidJson = tool.ColumnsJson ?? ""; }
                    draft.Tools.Add(item);
                }
                session.VisionViews.Add(draft);
            }
            return session;
        }

        private static DeviceDraft ResolveDevice(DeviceDraft[] devices, int? id) => !id.HasValue ? null :
            devices.FirstOrDefault(x => x.Id == id.Value) ?? new DeviceDraft { Id = id.Value, Name = "Unavailable device #" + id.Value };

        public static bool ValidEndpoint(string ip, int port) => IPAddress.TryParse(ip?.Trim(), out _) && port >= 1 && port <= 65535;

        private static void Validate(Session session, Session original)
        {
            var editablePlc = session.Plcs.FirstOrDefault();
            if (editablePlc != null && (string.IsNullOrWhiteSpace(editablePlc.Name) || editablePlc.Name.Trim().Length > 256))
                throw new ValidationError("Enter a PLC device name (up to 256 characters).", "plcDevice", device: editablePlc);
            foreach (var device in session.Plcs.Take(1).Concat(session.Controllers))
                if (!ValidEndpoint(device.Ip, device.Port))
                    throw new ValidationError($"Enter a valid IP address and port (1–65535) for {device.Name}.", "device", device: device);
                if (session.Gateway.RestBaseUrl?.Length > 2048 || session.Gateway.RestPath?.Length > 1024 || session.Gateway.RestMethod?.Length > 10 || session.Gateway.RestTimeoutMs < 100 || session.Gateway.RestTimeoutMs > 120000 || session.Gateway.MqttHost?.Length > 255 || session.Gateway.MqttPort < 1 || session.Gateway.MqttPort > 65535 || session.Gateway.MqttClientId?.Length > 256 || session.Gateway.MqttTopic?.Length > 512 || session.Gateway.MqttQos < 0 || session.Gateway.MqttQos > 2 || session.Gateway.MqttKeepAliveSeconds < 1 || session.Gateway.MqttKeepAliveSeconds > 65535 || session.Gateway.RestUsername?.Length > 256 || session.Gateway.RestPassword?.Length > 1024 || session.Gateway.MqttUsername?.Length > 256 || session.Gateway.MqttPassword?.Length > 1024)
                    throw new ValidationError("SIG300 settings contain an invalid value or exceed the allowed length.", "sig300");
            var assigned = new Dictionary<string, VisionViewDraft>(StringComparer.Ordinal);
            foreach (var solution in session.VisionViews)
            {
                var previous = original.VisionViews.FirstOrDefault(x => x.Id == solution.Id);
                if (string.IsNullOrWhiteSpace(solution.Name) || solution.Name.Trim().Length > 256)
                    throw new ValidationError("Enter a VisionView name (up to 256 characters).", "visionViewName", solution);
                if (string.IsNullOrWhiteSpace(solution.Flow) || solution.Flow.Trim().Length > 2048)
                    throw new ValidationError("Select an available Flow.", "visionViewFlow", solution);
                if (previous?.Flow != solution.Flow && !VisionRuntime.TryGetFlow(solution.Flow, out _))
                    throw new ValidationError("Select a Flow from the loaded Solution.", "visionViewFlow", solution);
                if (assigned.TryGetValue(solution.Flow, out var owner))
                    throw new ValidationError($"Flow '{solution.Flow}' is already assigned to '{owner.Name}'.", "visionViewFlow", solution);
                assigned.Add(solution.Flow, solution);
                if (solution.Tools.Count > 1)
                    throw new ValidationError("Only one Tool Result is allowed per VisionView.", "toolName", solution);
                if (solution.Plc != null && !session.Plcs.Contains(solution.Plc) && solution.Plc.Id != previous?.Plc?.Id)
                    throw new ValidationError("Select an active PLC or None.", "visionViewPlc", solution);
                if (solution.Controller != null && !session.Controllers.Contains(solution.Controller) && solution.Controller.Id != previous?.Controller?.Id)
                    throw new ValidationError("Select an active controller or None.", "visionViewController", solution);
                if (solution.TriggerAddress?.Trim().Length > 256)
                    throw new ValidationError("Enter a PLC trigger address of up to 256 characters.", "visionViewTriggerAddress", solution);
                if (string.IsNullOrWhiteSpace(solution.OkNgOutputKey) != string.IsNullOrWhiteSpace(solution.OkNgPlcAddress) ||
                    solution.OkNgOutputKey?.Length > 2048 || solution.OkNgPlcAddress?.Trim().Length > 256)
                    throw new ValidationError("Select a Boolean output and enter its PLC address, or clear both fields.", "okNgOutput", solution);
                if (!string.IsNullOrWhiteSpace(solution.OkNgOutputKey))
                {
                    try { Mc3EClient.ParseRegisterAddress(solution.OkNgPlcAddress); }
                    catch (Exception ex) when (ex is ArgumentException || ex is NotSupportedException)
                    { throw new ValidationError("Enter a valid PLC register address for the OK/NG output.", "okNgAddress", solution); }
                    var booleanOutputExists = VisionRuntime.GetBooleanOutputs(solution.Flow).Any(x => x.Key == solution.OkNgOutputKey);
                    var unchangedOutput = previous?.Flow == solution.Flow && previous.OkNgOutputKey == solution.OkNgOutputKey;
                    if (!booleanOutputExists && !unchangedOutput)
                        throw new ValidationError("Select a Boolean output from this VisionView’s Flow.", "okNgOutput", solution);
                }
                if (solution.Mappings.Any(x => string.IsNullOrWhiteSpace(x.Address) || x.Address.Trim().Length > 256 || x.Sig300Tag?.Length > 512 ||
                    (x.Access != nameof(PlcAccessTypeEnum.Read) && x.Access != nameof(PlcAccessTypeEnum.Write))))
                    throw new ValidationError("Enter an address and select Read or Write for every PLC mapping.", "plcMappings", solution);
                var resultColumnNames = new HashSet<string>(solution.Tools.SelectMany(x => x.Columns).Select(x => x.Name), StringComparer.Ordinal);
                if (solution.Mappings.Any(x => x.Access == nameof(PlcAccessTypeEnum.Write) &&
                    (string.IsNullOrWhiteSpace(x.ColumnName) || !resultColumnNames.Contains(x.ColumnName))))
                    throw new ValidationError("Select a valid Tool Result column for every Write mapping.", "plcMappings", solution);
                if (solution.HasLightMapping && (solution.LightValue < 0 || solution.LightValue > 255 || solution.Com?.Length > 32))
                    throw new ValidationError("Enter a light mapping value from 0 to 255 and a COM name of up to 32 characters.", "lightMappingValue", solution);
                foreach (var tool in solution.Tools)
                {
                    if (tool.InvalidJson != null)
                    {
                        var oldTool = previous?.Tools.FirstOrDefault(x => x.Id == tool.Id);
                        if (oldTool != null && tool.Name == oldTool.Name && tool.ToolResultName == oldTool.ToolResultName && tool.Columns.Count == 0) continue;
                        throw new ValidationError("This tool contains invalid stored column data. Delete and recreate it to replace the data.", "columns", solution, tool);
                    }
                    if (string.IsNullOrWhiteSpace(tool.ToolResultName) || tool.ToolResultName.Trim().Length > 256)
                        throw new ValidationError("Enter a Tool Result name (up to 256 characters).", "toolResultName", solution, tool);
                    if (string.IsNullOrWhiteSpace(tool.Name))
                        throw new ValidationError("Select a Tool Result.", "toolName", solution, tool);
                    var previousTool = previous?.Tools.FirstOrDefault(x => x.Id == tool.Id);
                    if ((previousTool == null || previous?.Flow != solution.Flow || previousTool.Name != tool.Name) &&
                        !VisionRuntime.GetTools(solution.Flow).Any(x => x.Key == tool.Name))
                        throw new ValidationError("Select a Tool Result from this view’s Flow.", "toolName", solution, tool);
                    var module = VisionRuntime.GetTools(solution.Flow).FirstOrDefault(x => x.Key == tool.Name)?.Module;
                    var availableOutputs = VisionRuntime.GetOutputs(module).Select(x => x.Key).ToHashSet(StringComparer.Ordinal);
                    var numbers = new HashSet<int>();
                    if (tool.Columns.Any(x =>
                    {
                        var outputExists = availableOutputs.Contains(x.Output) || (module == null && previousTool?.Columns.Any(old =>
                            old.Number == x.Number && old.Name == x.Name && old.Output == x.Output) == true);
                        return !int.TryParse(x.Number, out var n) || n <= 0 || !numbers.Add(n) ||
                            string.IsNullOrWhiteSpace(x.Name) || string.IsNullOrWhiteSpace(x.Output) || !outputExists;
                    }))
                        throw new ValidationError("Each result column needs a unique number, a column name, and a valid VM output.", "columns", solution, tool);
                }
            }
        }

        public static void Save(Session session)
        {
            using (var db = new VisionDbContext())
            using (var tx = db.Database.BeginTransaction())
            {
                var original = Read(db);
                if (Snapshot(original) != session.Baseline)
                    throw new ValidationError("Settings changed in the database. Copy any pending edits, then reopen Settings and try again.");
                Validate(session, original);
                var now = DateTime.UtcNow;
                var gateway = db.Sig300GatewayConfigurations.Single(x => x.Id == 1);
                var g = session.Gateway;
                gateway.Enabled = g.Enabled; gateway.RestBaseUrl = g.RestBaseUrl?.Trim() ?? ""; gateway.RestPath = g.RestPath?.Trim() ?? ""; gateway.RestMethod = string.IsNullOrWhiteSpace(g.RestMethod) ? "GET" : g.RestMethod.Trim().ToUpperInvariant(); gateway.RestTimeoutMs = g.RestTimeoutMs; gateway.RestUsername = g.RestUsername ?? ""; gateway.RestPassword = g.RestPassword ?? ""; gateway.MqttHost = g.MqttHost?.Trim() ?? ""; gateway.MqttPort = g.MqttPort; gateway.MqttClientId = g.MqttClientId?.Trim() ?? ""; gateway.MqttTopic = g.MqttTopic?.Trim() ?? ""; gateway.MqttQos = g.MqttQos; gateway.MqttKeepAliveSeconds = g.MqttKeepAliveSeconds; gateway.MqttUsername = g.MqttUsername ?? ""; gateway.MqttPassword = g.MqttPassword ?? "";
                var solutions = db.VisionViews.Where(x => !x.IsDeleted).ToList().ToDictionary(x => x.Id);
                var mapRows = db.MapPLCs.Where(x => !x.IsDeleted).ToList().ToLookup(x => x.VisionViewId);
                var lightRows = db.MapLightControllers.Where(x => !x.IsDeleted).ToList().ToLookup(x => x.VisionViewId);
                var toolRows = db.VisionViewSettings.Where(x => !x.IsDeleted).ToList().ToLookup(x => x.VisionViewId);
                var savedIds = session.VisionViews.Where(x => x.Id != 0).Select(x => x.Id).ToHashSet();
                var newVisionViews = new List<KeyValuePair<VisionViewDraft, VisionView>>();
                var newMappings = new List<KeyValuePair<PlcMappingDraft, MapPLC>>();
                var newTriggers = new List<KeyValuePair<VisionViewDraft, MapPLC>>();
                var newLights = new List<KeyValuePair<VisionViewDraft, MapLightController>>();
                var newTools = new List<KeyValuePair<ToolDraft, VisionViewSetting>>();

                db.Database.ExecuteSqlCommand("CREATE UNIQUE INDEX IF NOT EXISTS UX_Settings_ActiveLightMapping ON MapLightControllers(VisionViewId) WHERE IsDeleted = 0;");

                var plcDraft = session.Plcs.FirstOrDefault();
                PLC newPlc = null;
                if (plcDraft != null)
                {
                    var name = plcDraft.Name.Trim();
                    var ip = plcDraft.Ip.Trim();
                    PLC entity;
                    if (plcDraft.Id == 0)
                    {
                        entity = newPlc = new PLC { CreateDateTime = now };
                        db.PLCs.Add(entity);
                    }
                    else
                        entity = db.PLCs.Single(x => !x.IsDeleted && x.Id == plcDraft.Id);
                    if (entity.Name != name || entity.IP != ip || entity.Port != plcDraft.Port)
                    {
                        entity.Name = name;
                        entity.IP = ip;
                        entity.Port = plcDraft.Port;
                        entity.UpdateDateTime = now;
                    }
                }
                foreach (var entity in db.LightControllers.Where(x => !x.IsDeleted).ToList())
                {
                    var draft = session.Controllers.Single(x => x.Id == entity.Id);
                    var old = original.Controllers.Single(x => x.Id == entity.Id);
                    if (draft.Ip == old.Ip && draft.Port == old.Port) continue;
                    entity.IP = draft.Ip.Trim(); entity.Port = draft.Port; entity.UpdateDateTime = now;
                }
                foreach (var solution in solutions.Values.Where(x => !savedIds.Contains(x.Id)))
                {
                    if (solution.IsLoad) throw new ValidationError($"Stop '{solution.Name}' before deleting it.");
                    solution.IsDeleted = true; solution.UpdateDateTime = now;
                    // Keep historical results and tool definitions for recovery; the deleted parent hides them.
                }
                foreach (var draft in session.VisionViews.Where(x => x.Id != 0))
                {
                    var entity = solutions[draft.Id];
                    if (entity.Flow != draft.Flow) entity.Flow = "__pending_" + Guid.NewGuid().ToString("N");
                    foreach (var row in toolRows[draft.Id].Where(x => draft.Tools.All(t => t.Id != x.Id)))
                    { row.IsDeleted = true; row.UpdateDateTime = now; }
                }
                db.SaveChanges();
                foreach (var draft in session.VisionViews)
                {
                    var old = original.VisionViews.FirstOrDefault(x => x.Id == draft.Id);
                    var entity = draft.Id == 0 ? new VisionView { CreateDateTime = now, ResultVersion = 1 } : solutions[draft.Id];
                    if (old == null)
                    {
                        db.VisionViews.Add(entity);
                        newVisionViews.Add(new KeyValuePair<VisionViewDraft, VisionView>(draft, entity));
                    }
                    if (old == null || draft.Name != old.Name || draft.Flow != old.Flow || draft.Plc?.Id != old.Plc?.Id || draft.Controller?.Id != old.Controller?.Id || draft.OkNgOutputKey != old.OkNgOutputKey || draft.OkNgPlcAddress != old.OkNgPlcAddress)
                    {
                        if (old == null || draft.Flow != old.Flow)
                            entity.SelectedTool = VisionRuntime.GetTools(draft.Flow).FirstOrDefault()?.Key;
                        entity.Name = draft.Name.Trim(); entity.Flow = draft.Flow; entity.PLCId = draft.Plc?.Id;
                        entity.LightControllerId = draft.Controller?.Id;
                        entity.OkNgOutputKey = string.IsNullOrWhiteSpace(draft.OkNgOutputKey) ? null : draft.OkNgOutputKey.Trim();
                        entity.OkNgPlcAddress = string.IsNullOrWhiteSpace(draft.OkNgPlcAddress) ? null : draft.OkNgPlcAddress.Trim();
                        entity.UpdateDateTime = now;
                    }
                    foreach (var row in mapRows[draft.Id].Where(x => !x.IsTrigger && draft.Mappings.All(m => m.Id != x.Id)))
                    { row.IsDeleted = true; row.UpdateDateTime = now; }
                    foreach (var item in draft.Mappings)
                    {
                        var row = item.Id == 0 ? new MapPLC { VisionView = entity, CreateDateTime = now } : mapRows[draft.Id].Single(x => x.Id == item.Id);
                        var access = (int)System.Enum.Parse(typeof(PlcAccessTypeEnum), item.Access);
                        if (row.AddressRegister != item.Address || row.AccessType != access || row.ColumnName != item.ColumnName || row.Sig300Tag != item.Sig300Tag || row.Multiplier != item.Multiplier)
                        { row.AddressRegister = item.Address.Trim(); row.AccessType = access; row.ColumnName = string.IsNullOrWhiteSpace(item.ColumnName) ? null : item.ColumnName.Trim(); row.Sig300Tag = string.IsNullOrWhiteSpace(item.Sig300Tag) ? null : item.Sig300Tag.Trim(); row.Multiplier = item.Multiplier; row.UpdateDateTime = now; }
                        if (item.Id == 0) { db.MapPLCs.Add(row); newMappings.Add(new KeyValuePair<PlcMappingDraft, MapPLC>(item, row)); }
                    }
                    var trigger = mapRows[draft.Id].SingleOrDefault(x => x.IsTrigger);
                    var triggerAddress = draft.TriggerAddress?.Trim();
                    if (string.IsNullOrEmpty(triggerAddress))
                    {
                        if (trigger != null) { trigger.IsDeleted = true; trigger.UpdateDateTime = now; }
                    }
                    else
                    {
                        if (trigger == null)
                        {
                            trigger = new MapPLC { VisionView = entity, IsTrigger = true, CreateDateTime = now };
                            db.MapPLCs.Add(trigger);
                            newTriggers.Add(new KeyValuePair<VisionViewDraft, MapPLC>(draft, trigger));
                        }
                        var triggerAccess = (int)(draft.ResetTrigger ? PlcAccessTypeEnum.ReadWrite : PlcAccessTypeEnum.Read);
                        if (trigger.AddressRegister != triggerAddress || trigger.AccessType != triggerAccess)
                        {
                            trigger.AddressRegister = triggerAddress;
                            trigger.AccessType = triggerAccess;
                            trigger.UpdateDateTime = now;
                        }
                    }
                    var light = lightRows[draft.Id].SingleOrDefault();
                    if (light != null && !draft.HasLightMapping) { light.IsDeleted = true; light.UpdateDateTime = now; }
                    if (draft.HasLightMapping)
                    {
                        if (light == null)
                        {
                            light = new MapLightController { VisionView = entity, CreateDateTime = now, UpdateDateTime = now };
                            db.MapLightControllers.Add(light);
                            newLights.Add(new KeyValuePair<VisionViewDraft, MapLightController>(draft, light));
                        }
                        if (light.COM != draft.Com || light.Value != draft.LightValue)
                        { light.COM = draft.Com; light.Value = draft.LightValue; light.UpdateDateTime = now; }
                    }
                    foreach (var tool in draft.Tools.Where(x => x.InvalidJson == null))
                    {
                        var oldTool = old?.Tools.FirstOrDefault(x => x.Id == tool.Id);
                        if (oldTool != null && JsonConvert.SerializeObject(tool) == JsonConvert.SerializeObject(oldTool)) continue;
                        var row = tool.Id == 0 ? new VisionViewSetting { VisionView = entity, CreateDateTime = now } : toolRows[draft.Id].Single(x => x.Id == tool.Id);
                        row.ToolName = tool.Name;
                        row.ToolResultName = tool.ToolResultName.Trim();
                        row.ColumnsJson = JsonConvert.SerializeObject(tool.Columns.Select(x => new GridColumnSetting { Order = int.Parse(x.Number), Name = x.Name.Trim(), Output = x.Output }).OrderBy(x => x.Order));
                        row.UpdateDateTime = now;
                        if (tool.Id == 0) { db.VisionViewSettings.Add(row); newTools.Add(new KeyValuePair<ToolDraft, VisionViewSetting>(tool, row)); }
                    }
                }
                db.SaveChanges();
                var persisted = Snapshot(Read(db));
                tx.Commit();
                if (newPlc != null) plcDraft.Id = newPlc.Id;
                foreach (var item in newVisionViews) item.Key.Id = item.Value.Id;
                foreach (var item in newMappings) item.Key.Id = item.Value.Id;
                foreach (var draft in session.VisionViews.Where(x => !x.HasLightMapping)) draft.LightMappingId = 0;
                foreach (var draft in session.VisionViews.Where(x => string.IsNullOrWhiteSpace(x.TriggerAddress)))
                    draft.TriggerMappingId = 0;
                foreach (var item in newTriggers) item.Key.TriggerMappingId = item.Value.Id;
                foreach (var item in newLights) item.Key.LightMappingId = item.Value.Id;
                foreach (var item in newTools) item.Key.Id = item.Value.Id;
                session.Baseline = persisted;
            }
        }
    }
}
