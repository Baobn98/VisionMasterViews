using System;
using System.Data.Common;
using System.Linq;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Data.SQLite;
using VisionViewers.Entities;
using VisionViewers.Enum;

namespace VisionViewers.Data
{
    public sealed class VisionDbContext : DbContext
    {
        public VisionDbContext() : base(CreateConnection(), true)
        {
            Configuration.LazyLoadingEnabled = false;
            Configuration.ProxyCreationEnabled = false;
        }

        public DbSet<PLC> PLCs { get; set; }
        public DbSet<LightController> LightControllers { get; set; }
        public DbSet<VisionView> VisionViews { get; set; }
        public DbSet<MapPLC> MapPLCs { get; set; }
        public DbSet<Sig300GatewayConfiguration> Sig300GatewayConfigurations { get; set; }
        public DbSet<MapLightController> MapLightControllers { get; set; }
        public DbSet<VisionViewSetting> VisionViewSettings { get; set; }
        public DbSet<Result> Results { get; set; }
        public DbSet<LogApp> LogApps { get; set; }

        private static DbConnection CreateConnection()
        {
            return new SQLiteConnection("Data Source=" + SqlLite.SqlLiteConnect.DatabasePath + ";Version=3;Foreign Keys=True;");
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            modelBuilder.Entity<PLC>().ToTable("PLCs").HasKey(x => x.Id);
            modelBuilder.Entity<PLC>().Property(x => x.Name).IsRequired().HasMaxLength(256);
            modelBuilder.Entity<PLC>().Property(x => x.IP).IsRequired().HasMaxLength(64);

            modelBuilder.Entity<LightController>().ToTable("LightControllers").HasKey(x => x.Id);
            modelBuilder.Entity<LightController>().Property(x => x.IP).IsRequired().HasMaxLength(64);

            modelBuilder.Entity<VisionView>().ToTable("VisionViews").HasKey(x => x.Id);
            modelBuilder.Entity<VisionView>().Property(x => x.Flow).IsRequired().HasMaxLength(2048);
            modelBuilder.Entity<VisionView>().Property(x => x.Name).IsRequired().HasMaxLength(256);
            modelBuilder.Entity<VisionView>().Property(x => x.OkNgOutputKey).HasMaxLength(2048);
            modelBuilder.Entity<VisionView>().Property(x => x.OkNgPlcAddress).HasMaxLength(256);
            modelBuilder.Entity<VisionView>().HasOptional(x => x.PLC).WithMany(x => x.VisionViews).HasForeignKey(x => x.PLCId).WillCascadeOnDelete(false);
            modelBuilder.Entity<VisionView>().HasOptional(x => x.LightController).WithMany(x => x.VisionViews).HasForeignKey(x => x.LightControllerId).WillCascadeOnDelete(false);

            modelBuilder.Entity<MapPLC>().ToTable("MapPLCs").HasKey(x => x.Id);
            modelBuilder.Entity<MapPLC>().Property(x => x.AddressRegister).IsRequired().HasMaxLength(256);
            modelBuilder.Entity<MapPLC>().Property(x => x.Sig300Tag).HasMaxLength(512);
            modelBuilder.Entity<Sig300GatewayConfiguration>().ToTable("Sig300GatewayConfiguration").HasKey(x => x.Id);
            modelBuilder.Entity<MapPLC>().HasRequired(x => x.VisionView).WithMany(x => x.PLCMappings).HasForeignKey(x => x.VisionViewId).WillCascadeOnDelete(false);

            modelBuilder.Entity<MapLightController>().ToTable("MapLightControllers").HasKey(x => x.Id);
            modelBuilder.Entity<MapLightController>().Property(x => x.COM).HasMaxLength(32);
            modelBuilder.Entity<MapLightController>().HasRequired(x => x.VisionView).WithMany(x => x.LightMappings).HasForeignKey(x => x.VisionViewId).WillCascadeOnDelete(false);

            modelBuilder.Entity<VisionViewSetting>().ToTable("VisionViewSettings").HasKey(x => x.Id);
            modelBuilder.Entity<VisionViewSetting>().Property(x => x.ToolName).IsRequired();
            modelBuilder.Entity<VisionViewSetting>().Property(x => x.ToolResultName).IsRequired().HasMaxLength(256);
            modelBuilder.Entity<VisionViewSetting>().Property(x => x.ColumnsJson).IsRequired();
            modelBuilder.Entity<VisionViewSetting>().HasRequired(x => x.VisionView).WithMany(x => x.Settings).HasForeignKey(x => x.VisionViewId).WillCascadeOnDelete(false);

            modelBuilder.Entity<Result>().ToTable("Results").HasKey(x => x.Id);
            modelBuilder.Entity<Result>().Property(x => x.Value).IsRequired();
            modelBuilder.Entity<Result>().HasRequired(x => x.VisionView).WithMany(x => x.Results).HasForeignKey(x => x.VisionViewId).WillCascadeOnDelete(false);

            modelBuilder.Entity<LogApp>().ToTable("LogApps").HasKey(x => x.Id);
            modelBuilder.Entity<LogApp>().Property(x => x.Value).IsRequired();
            base.OnModelCreating(modelBuilder);
        }

        public static void InitializeDatabase()
        {
            using (var context = new VisionDbContext())
            {
                var defaultLanguage = (int)LanguageType.English;
                context.Database.ExecuteSqlCommand($@"CREATE TABLE IF NOT EXISTS AppSettings (
                    Id INTEGER PRIMARY KEY CHECK (Id = 1),
                    SolutionPath TEXT NULL,
                    IsHiddenRightPanel INTEGER NOT NULL DEFAULT 0,
                    IsHiddenFooter INTEGER NOT NULL DEFAULT 0,
                    Language INTEGER NOT NULL DEFAULT {defaultLanguage},
                    TriggerReadIntervalMs INTEGER NOT NULL DEFAULT 100,
                    ConnectReadIntervalMs INTEGER NOT NULL DEFAULT 10000,
                    PlcResultMultiplier NUMERIC NOT NULL DEFAULT 100,
                    LicenseKey TEXT NOT NULL DEFAULT ''
                );");
                using (var tx = context.Database.BeginTransaction())
                {
                    var columns = context.Database.SqlQuery<string>("SELECT name FROM pragma_table_info('AppSettings');").ToList();
                    if (!columns.Contains("Language", StringComparer.OrdinalIgnoreCase))
                        context.Database.ExecuteSqlCommand($"ALTER TABLE AppSettings ADD COLUMN Language INTEGER NOT NULL DEFAULT {defaultLanguage};");
                    if (!columns.Contains("TriggerReadIntervalMs", StringComparer.OrdinalIgnoreCase))
                        context.Database.ExecuteSqlCommand("ALTER TABLE AppSettings ADD COLUMN TriggerReadIntervalMs INTEGER NOT NULL DEFAULT 100;");
                    if (!columns.Contains("ConnectReadIntervalMs", StringComparer.OrdinalIgnoreCase))
                        context.Database.ExecuteSqlCommand("ALTER TABLE AppSettings ADD COLUMN ConnectReadIntervalMs INTEGER NOT NULL DEFAULT 10000;");
                    if (!columns.Contains("PlcResultMultiplier", StringComparer.OrdinalIgnoreCase))
                        context.Database.ExecuteSqlCommand("ALTER TABLE AppSettings ADD COLUMN PlcResultMultiplier NUMERIC NOT NULL DEFAULT 100;");
                    if (!columns.Contains("LicenseKey", StringComparer.OrdinalIgnoreCase))
                        context.Database.ExecuteSqlCommand("ALTER TABLE AppSettings ADD COLUMN LicenseKey TEXT NOT NULL DEFAULT '';");
                    tx.Commit();
                }
                context.Database.ExecuteSqlCommand("INSERT OR IGNORE INTO AppSettings (Id) VALUES (1);");
                context.Database.ExecuteSqlCommand(@"CREATE TABLE IF NOT EXISTS PLCs (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    IP TEXT NOT NULL,
                    Port INTEGER NOT NULL,
                    IsDeleted INTEGER NOT NULL DEFAULT 0,
                    CreateDateTime TEXT NOT NULL,
                    UpdateDateTime TEXT NOT NULL
                );");
                context.Database.ExecuteSqlCommand(@"CREATE TABLE IF NOT EXISTS LightControllers (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    IP TEXT NOT NULL,
                    Port INTEGER NOT NULL,
                    IsDeleted INTEGER NOT NULL DEFAULT 0,
                    CreateDateTime TEXT NOT NULL,
                    UpdateDateTime TEXT NOT NULL
                );");
                context.Database.ExecuteSqlCommand(@"CREATE TABLE IF NOT EXISTS VisionViews (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    PLCId INTEGER NULL,
                    LightControllerId INTEGER NULL,
                    Flow TEXT NOT NULL,
                    SelectedTool TEXT NULL,
                    Name TEXT NOT NULL,
                    Description TEXT NULL,
                    CameraIP TEXT NULL,
                    CameraPort INTEGER NULL,
                    IsDeleted INTEGER NOT NULL DEFAULT 0,
                    IsLoad INTEGER NOT NULL DEFAULT 0,
                    ResultVersion INTEGER NOT NULL DEFAULT 1,
                    OkNgOutputKey TEXT NULL,
                    OkNgPlcAddress TEXT NULL,
                    CreateDateTime TEXT NOT NULL,
                    UpdateDateTime TEXT NOT NULL,
                    FOREIGN KEY (PLCId) REFERENCES PLCs(Id),
                    FOREIGN KEY (LightControllerId) REFERENCES LightControllers(Id)
                );");
                using (var tx = context.Database.BeginTransaction())
                {
                    var viewColumns = context.Database.SqlQuery<string>("SELECT name FROM pragma_table_info('VisionViews');").ToList();
                    if (!viewColumns.Contains("OkNgOutputKey", StringComparer.OrdinalIgnoreCase))
                        context.Database.ExecuteSqlCommand("ALTER TABLE VisionViews ADD COLUMN OkNgOutputKey TEXT NULL;");
                    if (!viewColumns.Contains("OkNgPlcAddress", StringComparer.OrdinalIgnoreCase))
                        context.Database.ExecuteSqlCommand("ALTER TABLE VisionViews ADD COLUMN OkNgPlcAddress TEXT NULL;");
                    tx.Commit();
                }
                context.Database.ExecuteSqlCommand("CREATE UNIQUE INDEX IF NOT EXISTS UX_VisionViews_ActiveFlow ON VisionViews(Flow) WHERE IsDeleted = 0;");
                context.Database.ExecuteSqlCommand(@"CREATE TABLE IF NOT EXISTS MapPLCs (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    VisionViewId INTEGER NOT NULL,
                    AddressRegister TEXT NOT NULL,
                    ColumnName TEXT NULL,
                    Multiplier NUMERIC NOT NULL DEFAULT 100,
                    AccessType INTEGER NOT NULL,
                    IsTrigger INTEGER NOT NULL DEFAULT 0,
                    IsDeleted INTEGER NOT NULL DEFAULT 0,
                    CreateDateTime TEXT NOT NULL,
                    UpdateDateTime TEXT NOT NULL,
                    FOREIGN KEY (VisionViewId) REFERENCES VisionViews(Id)
                );");
                using (var tx = context.Database.BeginTransaction())
                {
                    // CREATE TABLE IF NOT EXISTS does not upgrade existing databases.
                    var mappingColumns = context.Database.SqlQuery<string>("SELECT name FROM pragma_table_info('MapPLCs');").ToList();
                    if (!mappingColumns.Contains("ColumnName", StringComparer.OrdinalIgnoreCase))
                        context.Database.ExecuteSqlCommand("ALTER TABLE MapPLCs ADD COLUMN ColumnName TEXT NULL;");
                    if (!mappingColumns.Contains("Multiplier", StringComparer.OrdinalIgnoreCase))
                        context.Database.ExecuteSqlCommand("ALTER TABLE MapPLCs ADD COLUMN Multiplier NUMERIC NOT NULL DEFAULT 100;");
                    if (!mappingColumns.Contains("IsTrigger", StringComparer.OrdinalIgnoreCase))
                        context.Database.ExecuteSqlCommand("ALTER TABLE MapPLCs ADD COLUMN IsTrigger INTEGER NOT NULL DEFAULT 0;");
                    context.Database.ExecuteSqlCommand("CREATE TABLE IF NOT EXISTS Sig300GatewayConfiguration (Id INTEGER PRIMARY KEY CHECK (Id = 1), Enabled INTEGER NOT NULL DEFAULT 0, RestBaseUrl TEXT NOT NULL DEFAULT '', RestPath TEXT NOT NULL DEFAULT '', RestMethod TEXT NOT NULL DEFAULT 'GET', RestTimeoutMs INTEGER NOT NULL DEFAULT 5000, RestUsername TEXT NOT NULL DEFAULT '', RestPassword TEXT NOT NULL DEFAULT '', MqttHost TEXT NOT NULL DEFAULT '', MqttPort INTEGER NOT NULL DEFAULT 1883, MqttClientId TEXT NOT NULL DEFAULT '', MqttTopic TEXT NOT NULL DEFAULT '', MqttQos INTEGER NOT NULL DEFAULT 0, MqttKeepAliveSeconds INTEGER NOT NULL DEFAULT 60, MqttUsername TEXT NOT NULL DEFAULT '', MqttPassword TEXT NOT NULL DEFAULT '');");
                    context.Database.ExecuteSqlCommand("INSERT OR IGNORE INTO Sig300GatewayConfiguration (Id) VALUES (1);");
                    if (!mappingColumns.Contains("Sig300Tag", StringComparer.OrdinalIgnoreCase))
                        context.Database.ExecuteSqlCommand("ALTER TABLE MapPLCs ADD COLUMN Sig300Tag TEXT NULL;");
                    context.Database.ExecuteSqlCommand("CREATE UNIQUE INDEX IF NOT EXISTS UX_MapPLCs_ActiveTrigger ON MapPLCs(VisionViewId) WHERE IsTrigger = 1 AND IsDeleted = 0;");
                    context.Database.ExecuteSqlCommand(
                        "UPDATE MapPLCs SET AccessType = @access WHERE IsTrigger = 1 AND AccessType NOT IN (@read, @access);",
                        new SQLiteParameter("@read", (int)PlcAccessTypeEnum.Read),
                        new SQLiteParameter("@access", (int)PlcAccessTypeEnum.ReadWrite));
                    tx.Commit();
                }
                context.Database.ExecuteSqlCommand(@"CREATE TABLE IF NOT EXISTS MapLightControllers (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    VisionViewId INTEGER NOT NULL,
                    COM TEXT NULL,
                    Value INTEGER NOT NULL,
                    IsDeleted INTEGER NOT NULL DEFAULT 0,
                    CreateDateTime TEXT NOT NULL,
                    UpdateDateTime TEXT NOT NULL,
                    FOREIGN KEY (VisionViewId) REFERENCES VisionViews(Id)
                );");
                context.Database.ExecuteSqlCommand(@"CREATE TABLE IF NOT EXISTS VisionViewSettings (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    VisionViewId INTEGER NOT NULL,
                    ToolName TEXT NOT NULL,
                    ToolResultName TEXT NOT NULL DEFAULT '',
                    ColumnsJson TEXT NOT NULL,
                    IsDeleted INTEGER NOT NULL DEFAULT 0,
                    CreateDateTime TEXT NOT NULL,
                    UpdateDateTime TEXT NOT NULL,
                    FOREIGN KEY (VisionViewId) REFERENCES VisionViews(Id)
                );");
                using (var tx = context.Database.BeginTransaction())
                {
                    var columns = context.Database.SqlQuery<string>("SELECT name FROM pragma_table_info('VisionViewSettings');").ToList();
                    if (!columns.Contains("ToolResultName", StringComparer.OrdinalIgnoreCase))
                    {
                        context.Database.ExecuteSqlCommand("ALTER TABLE VisionViewSettings ADD COLUMN ToolResultName TEXT NOT NULL DEFAULT ''; ");
                        context.Database.ExecuteSqlCommand("UPDATE VisionViewSettings SET ToolResultName = ToolName WHERE ToolResultName = ''; ");
                    }
                    tx.Commit();
                }
                context.Database.ExecuteSqlCommand("CREATE UNIQUE INDEX IF NOT EXISTS UX_VisionViewSettings_Active ON VisionViewSettings(VisionViewId) WHERE IsDeleted = 0;");
                context.Database.ExecuteSqlCommand(@"CREATE TABLE IF NOT EXISTS Results (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    VisionViewId INTEGER NOT NULL,
                    ResultVersion INTEGER NOT NULL,
                    IsOk INTEGER NOT NULL,
                    Value TEXT NOT NULL,
                    CreateDateTime TEXT NOT NULL,
                    FOREIGN KEY (VisionViewId) REFERENCES VisionViews(Id)
                );");
                context.Database.ExecuteSqlCommand(@"CREATE TABLE IF NOT EXISTS LogApps (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    LogType INTEGER NOT NULL,
                    Value TEXT NOT NULL,
                    CreateDateTime TEXT NOT NULL
                );");
            }
        }
    }
}
