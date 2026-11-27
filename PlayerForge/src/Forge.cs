using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using BepInEx.Configuration;
using BepInEx.Logging;
using MaxVolt;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PlayerForge
{
    internal enum Place { FreeAgent, Team, Academy, Keep }   // Keep = edit only, do not move the player

    internal static class Forge
    {
        internal static ManualLogSource L;
        public static string Slot => SlotController.CurrentSlot ?? "";
        public static GameState State
        {
            get { try { var sc = SceneController.Instance; return sc != null ? sc.CurrentState : GameState.Loading; } catch { return GameState.Loading; } }
        }
        public static bool InCareer => State == GameState.Managing && !string.IsNullOrEmpty(Slot) && GlobalValues.DataTeam != null;
        public static float MinValue { get { try { return Attributes.MinValue; } catch { return 1; } } }
        public static float MaxValue { get { try { return Attributes.MaxValue; } catch { return 20; } } }

        public static DataPlayer FindTwin(Card c)
        {
            foreach (var p in AllPlayers())
                if (p != null && Same(p.Nick, c.Nick) && Same(p.Surname, c.Surname) && Same(p.Country, c.Country)) return p;
            return null;
        }
        static bool Same(string a, string b) => string.Equals((a ?? "").Trim(), (b ?? "").Trim(), StringComparison.OrdinalIgnoreCase);

        public static Il2CppSystem.Collections.Generic.List<DataPlayer> AllPlayers() =>
            ((Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase)(object)DataPlayers.List).Cast<Il2CppSystem.Collections.Generic.List<DataPlayer>>();

        public static bool HasAcademy { get { try { return GlobalValues.DataTeam?.GetAcademyTeam() != null; } catch { return false; } } }

        public static List<DataPlayer> TeamPlayers(DataTeam t)
        {
            var res = new List<DataPlayer>();
            if (t == null) return res;
            foreach (var p in AllPlayers())
                if (p != null && p.TeamId == t.Id) res.Add(p);
            return res;
        }

        public static DataPlayer Create(Card c, Place place, Texture2D photo)
        {
            if (!InCareer) throw new InvalidOperationException("no career open");
            var gen = PlayerGeneration.Instance ?? throw new InvalidOperationException("player generator not ready");
            var p = gen.TriggerNewPlayerManual() ?? throw new InvalidOperationException("the game did not create a player");
            Apply(p, c);
            if (photo != null) SetPhoto(p, photo);
            if (place != Place.FreeAgent) Sign(p, place == Place.Academy);
            Registry.Add(Slot, p.Id, c.PhotoUrl);
            L.LogInfo($"created {p.Id} '{c.Nick}' ({c.Country}) -> {place}, team '{p.TeamId}'");
            return p;
        }

        public static void Apply(DataPlayer p, Card c, bool setPotential = true)
        {
            p.Nick = c.Nick.Trim();
            p.Name = c.Name.Trim();
            p.Surname = c.Surname.Trim();
            if (!string.IsNullOrWhiteSpace(c.Country)) p.Country = c.Country;
            p.IsMale = c.Male;
            p.BirthDate = new Il2CppSystem.DateTime(c.Birth.Ticks);
            p.MainRole = (PlayerMainRole)(c.MainRole is 1 or 2 ? c.MainRole : 2);
            p.SecondaryRole = (PlayerSecondaryRole)Card.SecondToGame(c.SecondRole);
            p.IsIGL = c.Igl;
            try { p.FromFaceIt = false; } catch { }
            float lo = MinValue, hi = MaxValue;
            for (int i = 0; i < Card.Attrs.Length; i++)
                p.Attributes.SetValue(Card.Attrs[i], Mathf.Clamp(c.Values[i], lo, hi));
            if (setPotential) try
            {
                var pot = new Il2CppSystem.Nullable<float>(Mathf.Clamp01(c.Potential));
                p._fixedPotential = pot; p._potential = pot; p._ceiling = pot;
            }
            catch (Exception e) { L.LogWarning("potential not set: " + e.Message); }
        }

        public static void ApplyEdit(DataPlayer p, Card c, Texture2D photo, Place place)
        {
            // fix the potential only when the user changed it: otherwise a real player keeps the game's own growth
            bool potChanged = true;
            try { potChanged = Math.Abs(p.Potential - c.Potential) > 0.001f; } catch { }
            Apply(p, c, potChanged);
            if (photo != null) SetPhoto(p, photo);
            // Moving is offered only for free agents (signing them is the tested 1.0 path). Releasing a player or
            // taking one from another club needs the game's own contract code (FirePlayer / transfers) - not done yet,
            // a bare TeamId = "" left the squad and the contract behind.
            if (place is Place.Team or Place.Academy && IsFree(p) && GlobalValues.DataTeam != null)
                Sign(p, place == Place.Academy && HasAcademy);
            Registry.Add(Slot, p.Id, c.PhotoUrl);
            L.LogInfo($"updated player {p.Id} '{c.Nick}' -> {place}");
        }

        public static void SetPhoto(DataPlayer p, Texture2D tex)
        {
            var key = "mvcp_" + p.Id;
            TextureStorage.SavePersistent(key, tex, true);
            p.PhotoKey = key;
            p.IsCustomPhoto = true;
        }

        static void Sign(DataPlayer p, bool academy)
        {
            var team = GlobalValues.DataTeam;
            int wage = p.ComputeWage(team.Id);
            var offer = new ContractOffer(GlobalValues.CurrentDate, 12, p, team.Id, wage, 0, TypeContract.FULLTIME, 0) { ToAcademy = academy };
            ContractEngine.CreateNewContractPlayer(offer);
        }

        public static bool IsFree(DataPlayer p) => string.IsNullOrEmpty(p.TeamId) || p.TeamId == "0";

        public static DataPlayer Get(string id) { try { return DataPlayers.Get(id); } catch { return null; } }
    }
}
