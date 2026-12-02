namespace WC3ProjectManager.Project
{
    public class WC3ProjectBuild
    {
        //Свойства
        public string GameVersion
        {
            get;
            set;
        } = "";
        public string Language
        {
            get;
            set;
        } = "";

        //Конструктор
        public WC3ProjectBuild()
        {

        }
        public WC3ProjectBuild(string gameVer, string language="Ru") : this()
        {
            GameVersion = gameVer;
            Language = language;
        }
    }
}