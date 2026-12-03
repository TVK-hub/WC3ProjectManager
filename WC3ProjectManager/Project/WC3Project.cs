using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml.Linq;
using WC3ProjectManager.Map;
using WC3ProjectManager.Map.Config;
using WC3ProjectManager.Map.Import;
using WC3ProjectManager.Map.Jass;
using WC3ProjectManager.Map.Objects;
using WC3ProjectManager.Map.Triggers;
namespace WC3ProjectManager.Project
{
    public class WC3Project
    {
        /// <summary>
        /// Имя проекта
        /// </summary>
        public string Name
        {
            set;
            get;
        }

        /// <summary>
        /// Версия проекта
        /// </summary>
        public string Version
        {
            set;
            get;
        }

        /// <summary>
        /// Директория проекта
        /// </summary>
        [JsonIgnore]
        public string Dir
        {
            set;
            get;
        }

        /// <summary>
        /// Сборки
        /// </summary>
        public List<WC3ProjectBuild> Builds
        {
            get;
            set;
        } = new();

        /// <summary>
        /// Основная сборка
        /// </summary>
        [JsonIgnore]
        public WC3ProjectBuild BaseBuild
        {
            get
            {
                return Builds[BaseBuildIndex];
            }
        }
        public int BaseBuildIndex
        {
            set; get;
        } = 0;

        /// <summary>
        /// Пути к разделам проекта
        /// </summary>
        public WC3ProjectPaths Paths
        {
            get
            {
                return _Paths;
            }
            set
            {
                _Paths = value;
                _Paths.Prj = this;
            }
        }
        private WC3ProjectPaths _Paths;

        //Конструктор
        public WC3Project()
        {
            Paths = new();
        }
        public WC3Project(WC3Map w3x) : this()
        {
            Name = w3x.Info.LobbyInfo.Name;
            Name = w3x.Strings.Resolve(Name);
            Version = "1.0";
            Dir = Path.GetDirectoryName(w3x.Path);
            Builds.Add(new WC3ProjectBuild(w3x.GameVers));
        }
        public static WC3Project? Current;

        //Загрузка
        public static WC3Project Load(string path)
        {
            WC3Project? prj = null;
            string ext = Path.GetExtension(path);
            switch (ext)
            {
                case ".json":
                    //Загрузка из JSON
                    string json = File.ReadAllText(path);
                    prj = JsonSerializer.Deserialize<WC3Project>(json);

                    //Директория
                    prj.Dir = Path.GetDirectoryName(path);
                    break;
                case ".w3x":
                    //Создать проект на основе карты
                    WC3Map w3x = WC3Map.FromFile(path, "1.26a", WC3DataType.All);
                    prj = new WC3Project(w3x);
                    Current = prj;

                    //Извлечь данные карты
                    prj.Extract(w3x, WC3DataType.All);

                    //Перенести карту в "Maps"
                    if (!Directory.Exists(prj.Paths.MapsFull)) Directory.CreateDirectory(prj.Paths.MapsFull);
                    FileInfo f = new FileInfo(path);
                    f.MoveTo(prj.Paths.MapsFull+"/"+f.Name);

                    //Сохранить файл проекта
                    using (FileStream fstream = File.Create(prj.Dir+"\\project.json"))
                    {
                        JsonSerializerOptions options = new()
                        {
                            WriteIndented = true,
                            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                        };
                        JsonSerializer.Serialize(fstream, prj, options);
                    }
                    break;
                case "":
                    prj = Load(path+"\\project.json");
                    break;
            }
            return prj;
        }
        public static bool TryLoad(string path, out WC3Project? prj)
        {
            bool res = true;
            try
            {
                prj = Load(path);
            }
            catch (Exception exc)
            {
                prj = null;
                res = false;
#if DEBUG
                //throw exc;
#endif
            }
            return res;
        }

        /// <summary>
        /// Извлечь данные из карты.
        /// </summary>
        public void Extract(string path, WC3DataType dataType)
        {
            //Карта
            WC3Map map;
            if (string.IsNullOrEmpty(path))
            {
                map = WC3Map.FirstFromDir(Paths.MapsFull, BaseBuild.GameVersion, dataType);
            }
            else
            {
                if (!File.Exists(path))
                {
                    path = Paths.MapsFull + "\\" + path;
                }
                map = WC3Map.FromFile(path, BaseBuild.GameVersion, dataType);
            }

            //Извлечение
            Extract(map, dataType);
        }
        public void Extract(WC3Map map, WC3DataType dataType)
        {
            //Конфигурация
            if (dataType.HasFlag(WC3DataType.Config))
            {
                map.Config.SaveToProject(Paths.ConfigFull);
            }

            //Объекты
            if (dataType.HasFlag(WC3DataType.Objects))
            {
                map.Objects.SaveToProject(Paths.ObjectsFull.First());
            }

            //Триггеры
            if (dataType.HasFlag(WC3DataType.Triggers))
            {
                map.Triggers.SaveToProject(Paths.TriggersFull.First());
            }

            //Импорт
            if (dataType.HasFlag(WC3DataType.Import))
            {
                map.Import.SaveToProject(Paths.ImportFull);
            }
        }

        /// <summary>
        /// Внедрить триггеры проекта в карты.
        /// </summary>
        public void Inject(string path, WC3DataType dataType)
        {
            //Данные на внедрение
            WC3Config?     cf = dataType.HasFlag(WC3DataType.Config) ? WC3Config.LoadFromDir(Paths.ConfigFull) : null;
            WC3ObjectsSet? objs = dataType.HasFlag(WC3DataType.Objects) ? WC3ObjectsSet.LoadFromDirs(Paths.ObjectsFull, BaseBuild.GameVersion) : null;
            WC3Triggers?   triggers = dataType.HasFlag(WC3DataType.Triggers) ? WC3Triggers.LoadFromDirs(Paths.TriggersFull) : null;
            WC3Import?     import   = dataType.HasFlag(WC3DataType.Import)   ? WC3Import.LoadFromDir(Paths.ImportFull) : null;

            //Карты
            WC3Map[] maps;
            if (string.IsNullOrEmpty(path))
            {
                maps = WC3Map.FromDir(Paths.MapsFull, BaseBuild.GameVersion, dataType);
            }
            else
            {
                if (!File.Exists(path))
                {
                    path = Paths.MapsFull+"\\"+path;
                }
                maps = [WC3Map.FromFile(path, BaseBuild.GameVersion, dataType)];
            }

            //Перечисление
            foreach (WC3Map m in maps)
            {
                //Конфигурация
                if (cf != null) { m.Config.Inject(cf); }

                //Объекты
                if (objs!=null) { m.Objects.Inject(objs); }

                //Триггеры
                if (triggers != null) { m.Triggers.Inject(triggers); }

                //Импорт
                if (import!=null) { m.Import.Inject(import); }

                //Сохранить карту
                m.Save(dataType);
            }
        }

        /// <summary>
        /// Очистить триггеры в картах.
        /// </summary>
        public void Clear(string path, WC3DataType dataType)
        {
            //Карты
            WC3Map[] maps;
            if (string.IsNullOrEmpty(path))
            {
                maps = WC3Map.FromDir(Paths.MapsFull, BaseBuild.GameVersion, dataType);
            }
            else
            {
                if (!File.Exists(path))
                {
                    path = Paths.MapsFull + "\\" + path;
                }
                maps = [WC3Map.FromFile(path, BaseBuild.GameVersion, dataType)];
            }

            //Перечисление
            foreach (WC3Map m in maps)
            {
                //Конфигурация
                if (dataType.HasFlag(WC3DataType.Config)) { m.Config.Reset(); }

                //Объекты
                if (dataType.HasFlag(WC3DataType.Objects)){ m.Objects.Reset(); }

                //Триггеры
                if (dataType.HasFlag(WC3DataType.Triggers)){ m.Triggers.Clear(); }

                //Импорт
                if (dataType.HasFlag(WC3DataType.Import)){ m.Import.Clear(); }

                //Сохранить карту
                m.Save(dataType);
            }
        }

        /// <summary>
        /// Проверить триггеры проекта.
        /// </summary>
        public void Check()
        {
            //Тестовый файл
            WC3Triggers triggers = WC3Triggers.LoadFromDirs(Paths.TriggersFull);
            JassFile testFile = JassFile.Build(Dir + "\\test.j", triggers);

            //Проверка
            testFile.Check();

            //Удаление
            testFile.Delete();
        }
    }
}