using System;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using MaxVolt;
using UnityEngine;

namespace AutoSponsors
{
    // Auto Sponsors by MaxVolt — a module of the MaxVolt Mods hub.
    //
    // Game rules (read from GameAssembly):
    //   * Answer (SponsorsEventEngine.ReturnAnswerSponsor): team.Rating >= MinTeamRating[tier]
    //     (D=0, C=5, B=9, A=14, S=17), PR is ignored; refusal chance = 0.4 - EventManager.Eventorganization/50.
    //     A refused sponsor is locked for a year.
    //   * Monthly income (SendPassiveIncome) is paid only by sponsors whose quests are ALL completed.
    //   * Quests are generated once per sponsor at database import and never renew. Firing has no penalty.
    //   * Sponsor devices only go to the inventory (ItemReward.Claim -> DataShopItems.AddToOwned).
    // NOTE: never Harmony-patch ReturnAnswerSponsor — it returns a struct and the interop trampoline corrupts it.
    public sealed class AutoSponsorsModule : IModule
    {
        public void Load(ModuleContext ctx)
        {
            Plugin.Ctx = ctx;
            Plugin.L = ctx.Log;
            Plugin.LowerTierFallback = ctx.Toggle("LowerTierFallback", true, new L10n
            {
                ["en"] = "Take a lower tier if the top one is empty", ["uk"] = "Брати нижчий рівень, якщо на верхньому нікого",
                ["ru"] = "Брать уровень ниже, если на верхнем никого", ["fr"] = "Prendre un niveau inférieur si le meilleur est vide",
                ["de"] = "Niedrigere Stufe nehmen, wenn die obere leer ist", ["es"] = "Bajar de nivel si en el más alto no hay nadie",
                ["pl"] = "Brać niższy poziom, gdy na najwyższym nikogo nie ma", ["pt"] = "Usar um nível abaixo se o mais alto estiver vazio",
                ["zh"] = "最高等级无人时改签低一级", ["sv"] = "Ta en lägre nivå om den högsta är tom", ["tr"] = "En üst seviye boşsa bir alttakini al",
                ["hr"] = "Uzmi nižu razinu ako na najvišoj nema nikoga", ["nl"] = "Lagere tier nemen als de hoogste leeg is", ["hu"] = "Alacsonyabb szint, ha a legfelsőn nincs senki", ["it"] = "Scendi di livello se il più alto è vuoto", ["ja"] = "最上位に空きがなければ一つ下のランクを選ぶ", ["kk"] = "Жоғарғы деңгейде ешкім болмаса, төменгісін алу", ["ko"] = "최상위 등급이 비어 있으면 한 단계 아래로", ["ro"] = "Coboară un nivel dacă cel mai înalt e gol", ["sk"] = "Vziať nižšiu úroveň, ak na najvyššej nikto nie je",
            });
            Plugin.AutoClaim = ctx.Toggle("AutoClaimRewards", true, new L10n
            {
                ["en"] = "Collect quest rewards", ["uk"] = "Забирати нагороди за завдання", ["ru"] = "Забирать награды за задания",
                ["fr"] = "Récupérer les récompenses des missions", ["de"] = "Aufgaben-Belohnungen abholen", ["es"] = "Cobrar recompensas de misiones",
                ["pl"] = "Odbierać nagrody za zadania", ["pt"] = "Resgatar recompensas de missões", ["zh"] = "自动领取任务奖励",
                ["sv"] = "Hämta uppdragsbelöningar", ["tr"] = "Görev ödüllerini al",
                ["hr"] = "Preuzimaj nagrade za zadatke", ["nl"] = "Questbeloningen ophalen", ["hu"] = "Küldetésjutalmak begyűjtése", ["it"] = "Riscuoti le ricompense delle missioni", ["ja"] = "クエスト報酬を受け取る", ["kk"] = "Тапсырма сыйақыларын алу", ["ko"] = "퀘스트 보상 받기", ["ro"] = "Încasează recompensele misiunilor", ["sk"] = "Vyberať odmeny za úlohy",
            });
            Plugin.AutoEquip = ctx.Toggle("AutoEquipBetterDevices", true, new L10n
            {
                ["en"] = "Equip better devices from sponsors", ["uk"] = "Ставити кращі девайси від спонсорів", ["ru"] = "Ставить лучшие девайсы от спонсоров",
                ["fr"] = "Installer les meilleurs équipements des sponsors", ["de"] = "Bessere Sponsor-Geräte einbauen", ["es"] = "Instalar mejores dispositivos de patrocinadores",
                ["pl"] = "Zakładać lepszy sprzęt od sponsorów", ["pt"] = "Equipar dispositivos melhores dos patrocinadores", ["zh"] = "自动装备赞助商给的更好设备",
                ["sv"] = "Installera bättre prylar från sponsorer", ["tr"] = "Sponsorlardan gelen daha iyi ekipmanı tak",
                ["hr"] = "Postavljaj bolju opremu od sponzora", ["nl"] = "Betere apparatuur van sponsors installeren", ["hu"] = "Jobb szponzori eszközök felszerelése", ["it"] = "Monta i dispositivi migliori degli sponsor", ["ja"] = "スポンサーからのより良い機材を装備", ["kk"] = "Демеушілердің жақсырақ құрылғыларын орнату", ["ko"] = "스폰서의 더 좋은 장비 장착", ["ro"] = "Echipează dispozitivele mai bune de la sponsori", ["sk"] = "Nasadzovať lepšie zariadenia od sponzorov",
            }, new L10n
            {
                ["en"] = "The game only drops them into the inventory", ["uk"] = "Гра сама їх лише кладе в інвентар", ["ru"] = "Игра сама их только кладёт в инвентарь",
                ["fr"] = "Le jeu se contente de les mettre dans l'inventaire", ["de"] = "Das Spiel legt sie nur ins Inventar", ["es"] = "El juego solo los deja en el inventario",
                ["pl"] = "Gra tylko wrzuca je do ekwipunku", ["pt"] = "O jogo só os coloca no inventário", ["zh"] = "游戏只会把它们放进库存",
                ["sv"] = "Spelet lägger dem bara i förrådet", ["tr"] = "Oyun bunları sadece envantere koyar",
                ["hr"] = "Igra ih samo stavlja u inventar", ["nl"] = "Het spel legt ze alleen in de inventaris", ["hu"] = "A játék csak a raktárba teszi őket", ["it"] = "Il gioco li mette solo nell'inventario", ["ja"] = "ゲームはインベントリに入れるだけ", ["kk"] = "Ойын оларды тек қоймаға салады", ["ko"] = "게임은 인벤토리에 넣기만 함", ["ro"] = "Jocul doar le pune în inventar", ["sk"] = "Hra ich len vloží do inventára",
            });
            Plugin.Rotate = ctx.Toggle("RotateCompletedSponsors", false, new L10n
            {
                ["en"] = "Full autopilot: swap used-up sponsors", ["uk"] = "Повний автопілот: міняти відпрацьованих спонсорів",
                ["ru"] = "Полный автопилот: менять отработанных спонсоров", ["fr"] = "Pilote automatique : remplacer les sponsors épuisés",
                ["de"] = "Autopilot: ausgeschöpfte Sponsoren tauschen", ["es"] = "Piloto automático: cambiar patrocinadores agotados",
                ["pl"] = "Pełny autopilot: wymieniać wyczerpanych sponsorów", ["pt"] = "Piloto automático: trocar patrocinadores esgotados",
                ["zh"] = "全自动：更换任务已完成的赞助商", ["sv"] = "Autopilot: byt ut förbrukade sponsorer", ["tr"] = "Tam otopilot: tükenen sponsorları değiştir",
                ["hr"] = "Puni autopilot: mijenjaj iscrpljene sponzore", ["nl"] = "Volledige autopilot: uitgeputte sponsors wisselen", ["hu"] = "Teljes robotpilóta: a kimerült szponzorok cseréje", ["it"] = "Pilota automatico: sostituisci gli sponsor esauriti", ["ja"] = "完全自動：使い切ったスポンサーを入れ替える", ["kk"] = "Толық автопилот: тапсырмасы біткен демеушілерді ауыстыру", ["ko"] = "완전 자동: 다 쓴 스폰서 교체", ["ro"] = "Pilot automat complet: schimbă sponsorii epuizați", ["sk"] = "Úplný autopilot: vymieňať vyčerpaných sponzorov",
            }, new L10n
            {
                ["en"] = "New quests, new rewards. More money than the base game gives", ["uk"] = "Нові завдання, нові нагороди. Грошей більше, ніж задумано в грі",
                ["ru"] = "Новые задания, новые награды. Денег больше, чем задумано в игре", ["fr"] = "Nouvelles missions, nouvelles récompenses. Plus d'argent que prévu",
                ["de"] = "Neue Aufgaben, neue Belohnungen. Mehr Geld als vorgesehen", ["es"] = "Misiones y recompensas nuevas. Más dinero del previsto",
                ["pl"] = "Nowe zadania, nowe nagrody. Więcej pieniędzy niż w grze bazowej", ["pt"] = "Novas missões, novas recompensas. Mais dinheiro que o previsto",
                ["zh"] = "新任务，新奖励。收入高于原版设计", ["sv"] = "Nya uppdrag, nya belöningar. Mer pengar än tänkt", ["tr"] = "Yeni görevler, yeni ödüller. Oyunun öngördüğünden fazla para",
                ["hr"] = "Novi zadaci, nove nagrade. Više novca nego što igra predviđa", ["nl"] = "Nieuwe quests, nieuwe beloningen. Meer geld dan bedoeld", ["hu"] = "Új küldetések, új jutalmak. Több pénz, mint amennyit a játék szán", ["it"] = "Nuove missioni, nuove ricompense. Più soldi del previsto", ["ja"] = "新しいクエストと報酬。本来より多くの資金", ["kk"] = "Жаңа тапсырмалар, жаңа сыйақылар. Ойында көзделгеннен көп ақша", ["ko"] = "새 퀘스트, 새 보상. 원래 의도보다 많은 돈", ["ro"] = "Misiuni noi, recompense noi. Mai mulți bani decât e prevăzut", ["sk"] = "Nové úlohy, nové odmeny. Viac peňazí, než hra počíta",
            });
            ctx.Hotkey("Status", KeyCode.F10, "Show the sponsor status now (dev build: Shift = complete all quests first).", OnHotkey);

            ctx.Harmony.PatchAll(typeof(AutoSponsorsModule).Assembly);
            Il2CppInterop.Runtime.Injection.ClassInjector.RegisterTypeInIl2Cpp<ClaimWatcher>();
            var go = new GameObject("MaxVoltAutoSponsorsClaim");
            UnityEngine.Object.DontDestroyOnLoad(go);
            go.hideFlags = HideFlags.HideAndDontSave;
            go.AddComponent<ClaimWatcher>();
            ctx.Log.LogInfo("Auto Sponsors ready");
        }

        static void OnHotkey()
        {
#if DEVDUMP
            var e = Event.current;
            if (e != null && e.shift) { try { DevDump.CompleteAllQuests(); } catch (Exception ex) { Plugin.L.LogError("[dev] " + ex); } }
            try { DevDump.Economy(); } catch (Exception ex) { Plugin.L.LogError("[economy] " + ex); }
#endif
            AutoSponsor.Tick(true);
        }
    }

    internal static class Plugin
    {
        internal static ModuleContext Ctx;
        internal static ManualLogSource L;
        internal static ConfigEntry<bool> LowerTierFallback, AutoClaim, AutoEquip, Rotate;
        internal static bool On => Ctx != null && Ctx.Enabled.Value;
    }

    internal static class Overlay
    {
        public static void Show(string text) => Plugin.Ctx?.Toast(text);
    }

    // Runs after the game has processed today's sponsor answers, so a refusal is replaced the same day.
    [HarmonyPatch(typeof(SponsorsEventEngine), nameof(SponsorsEventEngine.NextDay))]
    internal static class NextDayPatch
    {
        static void Postfix()
        {
            if (!Plugin.On) return;
            try { AutoSponsor.Tick(false); } catch (Exception e) { Plugin.L.LogError("[auto] " + e); }
        }
    }

    [HarmonyPatch(typeof(SponsorsEventEngine), nameof(SponsorsEventEngine.ContractSponsor))]
    internal static class SignedPatch
    {
        static void Postfix(DataSponsor sponsor)
        {
            if (!Plugin.On || sponsor == null || !SponsorsEventEngine.Instance.IsMySponsor(sponsor)) return;
            Plugin.L.LogInfo($"[signed] {sponsor.Name} [{sponsor.Tier}, {sponsor.Type}]");
            Overlay.Show(Loc.F("signed", sponsor.Name, sponsor.Tier, Loc.Category(sponsor.Type)));
        }
    }

    [HarmonyPatch(typeof(SponsorsEventEngine), nameof(SponsorsEventEngine.UnavailableSponsor))]
    internal static class RefusedPatch
    {
        static void Postfix(DataSponsor sponsor)
        {
            if (!Plugin.On || sponsor == null) return;
            Plugin.L.LogInfo($"[refused] {sponsor.Name} [{sponsor.Tier}, {sponsor.Type}]");
            Overlay.Show(Loc.F("refused", sponsor.Name));
        }
    }

    // The game will not move to the next day while a sponsor reward waits for "Claim", so rewards are taken as soon as
    // they appear (checked every 2 s of real time), not on the next day.
    public sealed class ClaimWatcher : MonoBehaviour
    {
        public ClaimWatcher(IntPtr p) : base(p) { }
        float _next;
        void Update()
        {
            if (Time.unscaledTime < _next) return;
            _next = Time.unscaledTime + 2f;
            if (!Plugin.On || Plugin.AutoClaim == null || !Plugin.AutoClaim.Value) return;
            var eng = SponsorsEventEngine.Instance;
            if (eng == null || GlobalValues.DataTeam == null) return;
            try { AutoSponsor.ClaimRewards(eng); } catch (Exception e) { Plugin.L.LogError("[claim] " + e.Message); }
        }
    }
}
