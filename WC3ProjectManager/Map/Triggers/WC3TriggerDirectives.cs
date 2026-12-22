using System.Diagnostics;
using WC3Files.Objects;
using WC3ProjectManager.Map.Jass;
using static System.Net.Mime.MediaTypeNames;

namespace WC3ProjectManager.Map.Triggers
{
    public static class WC3TriggerDirectives
    {
        public static void Parse(WC3Trigger trg)
        {
            if (!string.IsNullOrEmpty(trg.Code))
            {
                List<string> lines = new(trg.Code.Split('\n'));
                List<string> code = new();
                for (int i = 0; i < lines.Count; i++)
                {
                    string line = lines[i];
                    switch (line.Trim())
                    {
                        case "//@init":
                            trg.RunOnInit = true;
                            break;
                        case "//@disabled":
                            trg.Enabled = false;
                            break;
                        case "//@initiallyoff":
                            trg.IsInitiallyOff = true;
                            break;
                        case "include \"UnitsData.j\"":
                            JassUtils.GenerateDataLib("UnitsData.j", W3objTypes.Unit);
                            code.Add(line);
                            break;
                        case "include \"AbilitiesData.j\"":
                            JassUtils.GenerateDataLib("AbilitiesData.j", W3objTypes.Ability);
                            code.Add(line);
                            break;

                        default:
                            code.Add(line);
                            break;
                    }
                }
                trg.Code = string.Join("\n", code);
            }
        }
        public static string Generate(WC3Trigger trg)
        {
            string d = "";
            if (trg.RunOnInit)      { d += "//@init" + "\n"; }
            if (!trg.Enabled)       { d += "//@disabled" + "\n"; }
            if (trg.IsInitiallyOff) { d += "//@initiallyoff" + "\n"; }
            return d + trg.Code;
        }
    }
}