using System.Text.Json.Serialization;

namespace WC3ProjectManager.Project
{
    public class WC3ProjectPaths
    {
        //Проект
        public WC3Project Prj;

        //Директории
        public string Build
        {
            get;
            set;
        } = "Build";
        public string Maps
        {
            get;
            set;
        } = "Maps";
        public string Config
        {
            get;
            set;
        } = "Config";
        public string[] Objects
        {
            get;
            set;
        } = { "Objects" };
        public string[] Triggers
        {
            get;
            set;
        } = { "Triggers" };
        public string Import
        {
            get;
            set;
        } = "Import";

        //Полные директории
        [JsonIgnore]
        public string BuildFull
        {
            get
            {
                return Path.Combine(Prj.Dir, Build);
            }
        }
        [JsonIgnore]
        public string MapsFull
        {
            get
            {
                return Path.Combine(Prj.Dir, Maps);
            }
        }
        [JsonIgnore]
        public string ConfigFull
        {
            get
            {
                return Path.Combine(Prj.Dir, Config);
            }
        }
        [JsonIgnore]
        public string[] ObjectsFull
        {
            get
            {
                string[] trgs = new string[Objects.Length];
                for (int i = 0; i < trgs.Length; i++)
                {
                    trgs[i] = Path.Combine(Prj.Dir, Objects[i]);
                }
                return trgs;
            }
        }
        [JsonIgnore]
        public string[] TriggersFull
        {
            get
            {
                string[] trgs = new string[Triggers.Length];
                for (int i = 0; i < trgs.Length; i++)
                {
                    trgs[i] = Path.Combine(Prj.Dir, Triggers[i]);
                }
                return trgs;
            }
        }
        [JsonIgnore]
        public string ImportFull
        {
            get
            {
                return Path.Combine(Prj.Dir, Import);
            }
        }

        //Конструктор
        public WC3ProjectPaths()
        {
        }
    }
}