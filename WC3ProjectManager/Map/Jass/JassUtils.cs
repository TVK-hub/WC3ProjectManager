using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using WC3Files.Metadata;
using WC3Files.Metadata.Objects;
using WC3Files.Objects;
using WC3ProjectManager.Map.Jass.Lexer;
using WC3ProjectManager.Map.Objects;
using WC3ProjectManager.Map.Triggers;
using WC3ProjectManager.Project;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace WC3ProjectManager.Map.Jass
{
    public static class JassUtils
    {
        //Сборка
        public static string Build(WC3Triggers triggers)
        {
            //Заголовок
            StringBuilder builder = new();
            builder.AppendLine(triggers.Header.Code);
            builder.AppendLine();

            //Глобальные
            builder.AppendLine("globals");
            foreach (IWC3Trigger t in triggers.All)
            {
                string name = ToTriggerVariable(t.Name);
                if (IsValidTriggerName(name))
                {
                    builder.AppendLine("trigger " + name + " = null");
                }
            }
            builder.AppendLine("endglobals");
            builder.AppendLine();

            //Триггеры
            foreach (IWC3Trigger trigger in triggers.All)
            {
                if (trigger is WC3Trigger trg && trg.Enabled)
                {
                    //GUI
                    if (trg.GUI != null)
                    {
                        throw new NotSupportedException("Обработка GUI-триггеров ещё не реализована.");
                    }
                    //Код
                    else
                    {
                        builder.AppendLine(trg.Code);
                        builder.AppendLine();
                    }
                }
            }

            //Main
            builder.AppendLine("function main takes nothing returns nothing");
            builder.AppendLine("endfunction");

            //Итоговый код
            return builder.ToString();
        }

        //Строки
        public static bool IsValidTriggerName(string name)
        {
            return Regex.IsMatch(name, @"^[a-zA-Z_][a-zA-Z0-9_]*$");
        }
        public static string ToTriggerName(string name)
        {
            return Regex.Replace(name, @"^\d+\)", "");
        }
        public static string ToTriggerVariable(string name)
        {
            return "gg_trg_" + name.Replace(' ', '_');
        }

        //Данные РО
        private static void GenerateObjectsDataLib()
        {
            WC3Project prj = WC3Project.Current;
            StringBuilder j = new StringBuilder();
            string fileName = "ObjectsData.j";
            if (!File.Exists(prj.Paths.MapsFull + "\\" + fileName))
            {
                //Библиотека
                string libName = Path.GetFileNameWithoutExtension(fileName);
                j.AppendLine($"#guard {libName}");
                j.AppendLine($"library {libName}");

                //Хэш-таблица
                string hashName = "DataHash";
                j.AppendLine($"hashtable {hashName} = InitHashtable()");

                //Функции
                j.AppendLine("string GetFieldStr(int objId, int fId){");
                j.AppendLine($"  return LoadStr({hashName}, objId, fId)");
                j.AppendLine("}");
                j.AppendLine("int GetFieldInt(int objId, int fId){");
                j.AppendLine($"  return LoadInteger({hashName}, objId, fId)");
                j.AppendLine("}");
                j.AppendLine("real GetFieldReal(int objId, int fId){");
                j.AppendLine($"  return LoadReal({hashName}, objId, fId)");
                j.AppendLine("}");

                //Завершение
                j.AppendLine("endlibrary");

                //Создать файл
                File.WriteAllText(prj.Paths.MapsFull + "\\" + fileName, j.ToString());
                File.WriteAllText(ToolsPaths.AdicHelperLibs + "\\" + fileName, j.ToString());
            }
        }
        public static void GenerateDataLib(string fileName, W3objTypes t)
        {
            //Проект и билдер
            WC3Project prj = WC3Project.Current;
            StringBuilder j = new StringBuilder();
            string objLibName = "ObjectsData";

            //Метаданные
            string gameVer = WC3Project.Current.BaseBuild.GameVersion;
            ObjMetadata metadata = WC3Metadata.GetByVers(gameVer).Objects[t];

            //Библиотека
            string tStr = W3objTypesEx.ToString(t);
            string libName = Path.GetFileNameWithoutExtension(fileName);
            j.AppendLine($"#guard {libName}");
            j.AppendLine($"include \"{objLibName}.j\"");
            j.AppendLine($"library {libName} initializer onInit uses {objLibName}");

            //Функции и вызовы
            string hashName = "DataHash";
            List<string> funcs = new List<string>();
            List<string> calls = new List<string>();
            WC3ObjectsSet? objs = WC3ObjectsSet.LoadFromDirs(prj.Paths.ObjectsFull, prj.BaseBuild.GameVersion);
            foreach (WC3Object obj in objs[t].Values)
            {
                //Функция
                string funcName = "Init_" + obj.Id;
                funcs.Add("private void " + funcName + "() {");

                //Поля
                foreach (WC3ObjectField f in obj.Fields.Values)
                {
                    if (!string.IsNullOrEmpty(f.Id) && metadata.Records.TryGetValue(f.Id, out ObjMetadataRecord? meta))
                    {
                        string v = f.Value.ToString().Replace("\"", "''").Replace("\\", "\\\\");
                        funcs.Add($"    SaveStr({hashName}, '{obj.Id}', '{f.Id}', \"{v}\")");
                    }
                }
                funcs.Add("}");

                //Вызов
                calls.Add($"    {funcName}.evaluate()");
            }
            j.AppendJoin('\n', funcs);
            j.AppendLine("private void onInit(){");
            j.AppendJoin('\n', calls);
            j.AppendLine("}");

            //Завершение
            j.AppendLine("endlibrary");

            //Файлы
            File.WriteAllText(prj.Paths.MapsFull+"\\"+fileName, j.ToString());
            File.WriteAllText(ToolsPaths.AdicHelperLibs+"\\"+fileName, j.ToString());
            GenerateObjectsDataLib(); //Общая библиотека
        }
    }
}