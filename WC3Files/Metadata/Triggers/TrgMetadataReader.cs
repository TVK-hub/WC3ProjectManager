using WC3Files.Common.Ini;
namespace WC3Files.Metadata.Triggers
{
    public class TrgMetadataReader
    {
        //Файл
        IniFile Ini;

        //Конструктор
        public TrgMetadataReader(string path)
        {
            Ini = IniFile.Load(path);
        }

        //Парсинг
        public TrgMetadata ReadData()
        {
            //Данные
            TrgMetadata data = new TrgMetadata();

            //Разбор
            foreach (IniEntry en in Ini.Entries)
            {
                switch (en.Section.Name)
                {
                    case "TriggerActions":
                    case "TriggerEvents":
                    case "TriggerConditions":
                    case "TriggerCalls":
                        //Функция
                        if (!en.Name.StartsWith("_"))
                        {
                            TrgFunction f = ReadFunction(en);
                            data.AddFunction(f, f.Name);
                        }
                        //Имя скрипта
                        else if (en.Name.EndsWith("_ScriptName"))
                        {
                            //Функция
                            string fName = en.Name.Substring(1, en.Name.Length - "_ScriptName".Length - 1);
                            TrgFunction f = data.GetFunction(fName);

                            //Скриптовое имя
                            string scrName = en.Value;
                            f.ScriptName = scrName;
                            data.AddFunction(f, scrName);
                        }
                        break;
                }
            }
            return data;
        }
        public TrgFunction ReadFunction(IniEntry en)
        {
            //Название и значение
            string name = en.Name;
            string value = en.Value;
            
            //Функция
            TrgFunction f = new TrgFunction(name);

            //Параметры
            string[] prms = value.Split(',');
            for (int i = 0; i < prms.Length; i++)
            {
                string p = prms[i];
                bool isNumeric = int.TryParse(p, out _);
                if (!isNumeric && p != "nothing")
                {
                    if (f.ReturnValue==null && en.Section.Name == "TriggerCalls") { f.ReturnValue = p; }
                    else { f.Parameters.Add(p); }
                }
            }
            return f;
        }
    }
}
