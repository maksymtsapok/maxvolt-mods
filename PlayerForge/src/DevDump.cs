#if DEVDUMP
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace PlayerForge
{
    // Dev build only (dotnet build -p:DefineConstants=DEVDUMP): F11 writes the strongest players of the open career,
    // so legend codes can be calibrated against the game's own top instead of guesses.
    internal static class DevDump
    {
        public static void Run()
        {
            if (!Forge.InCareer) { Module.Toast("DevDump: open a career first"); return; }
            var rows = new List<(Card c, string team, int age, float overall)>();
            DateTime now;
            try { now = new DateTime(GlobalValues.CurrentDate.Ticks); } catch { now = DateTime.Today; }
            foreach (var p in Forge.AllPlayers())
            {
                if (p == null) continue;
                try
                {
                    var c = Card.FromPlayer(p);
                    int age = now.Year - c.Birth.Year - (now < c.Birth.AddYears(now.Year - c.Birth.Year) ? 1 : 0);
                    rows.Add((c, p.TeamId ?? "", age, c.Overall()));
                }
                catch { }
            }
            var inv = CultureInfo.InvariantCulture;
            var sb = new StringBuilder();
            sb.Append("rank;nick;team;age;role;second;igl;potential5;overall");
            foreach (var a in Card.Attrs) sb.Append(';').Append(a);
            sb.AppendLine();
            int rank = 0;
            foreach (var r in rows.OrderByDescending(x => x.overall).Take(150))
            {
                var c = r.c;
                sb.Append(++rank).Append(';').Append(c.Nick).Append(';').Append(r.team).Append(';').Append(r.age).Append(';')
                  .Append(c.MainRole == 1 ? "AWPer" : "Rifler").Append(';').Append(c.SecondRole).Append(';').Append(c.Igl ? 1 : 0).Append(';')
                  .Append((c.Potential * 5f).ToString("0.0", inv)).Append(';').Append(r.overall.ToString("0.00", inv));
                foreach (var v in c.Values) sb.Append(';').Append(v.ToString("0.0", inv));
                sb.AppendLine();
            }
            // per attribute: max and average of the top 30 by that attribute, over all players
            sb.AppendLine().AppendLine("attribute;max;top10avg;top30avg;allavg");
            for (int i = 0; i < Card.Attrs.Length; i++)
            {
                var vals = rows.Select(x => x.c.Values[i]).OrderByDescending(v => v).ToList();
                sb.Append(Card.Attrs[i]).Append(';').Append(vals.First().ToString("0.0", inv)).Append(';')
                  .Append(vals.Take(10).Average().ToString("0.00", inv)).Append(';').Append(vals.Take(30).Average().ToString("0.00", inv)).Append(';')
                  .Append(vals.Average().ToString("0.00", inv)).AppendLine();
            }
            var path = Path.Combine(BepInEx.Paths.BepInExRootPath, "PlayerForge_top.csv");
            File.WriteAllText(path, sb.ToString(), new UTF8Encoding(true));
            Forge.L.LogInfo($"DevDump: {rows.Count} players -> {path}");
            Module.Toast($"DevDump: {rows.Count} players -> PlayerForge_top.csv");
        }
    }
}
#endif
