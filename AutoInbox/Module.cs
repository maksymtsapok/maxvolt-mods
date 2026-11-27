using System;
using System.Collections.Generic;
using BepInEx.Configuration;
using HarmonyLib;
using MaxVolt;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace AutoInbox
{
    // Auto Inbox by MaxVolt (started as the unreleased Smart Inbox) — routine chat questions and mail spam handled for the player.
    //   * Not delivered (prefix of DataEmails.Add): news and rumours about other clubs (transfer digests with a deal of
    //     ours still arrive), "tournament finished / play-off" letters of tournaments we are not in
    //     (TournamentFinalContent.Data / PlayoffTeamsContent.Data list the teams), the same sender + subject again
    //     within 30 days.
    //   * Scout pitches: ScoutChatFeed.FlushScoutChatCandidates turns market finds into chat dialogs and fire-sale
    //     emails; answering "not for us" costs morale, so the scout simply does not pitch.
    //   * Tickets / hotel questions answered as "let's think" (standard option, no morale change), see DialogPatch.
    public sealed class AutoInboxModule : IModule
    {
        internal static ModuleContext Ctx;
        internal static ConfigEntry<bool> QuietNews, QuietTournaments, QuietRepeats, NoScoutPitches, AutoTravel, QuietPR, QuietEvents, QuietVacation, ShowButton;
        internal static ConfigEntry<bool> AutoBudget, AutoConfirm, AutoLawsuits;
        internal static ConfigEntry<int> WageReserveMonths;

        public void Load(ModuleContext ctx)
        {
            Ctx = ctx;
            QuietNews = ctx.Toggle("QuietOtherNews", true, T.QuietNews, T.QuietNewsHint);
            QuietTournaments = ctx.Toggle("QuietOtherTournaments", true, T.QuietTournaments, T.QuietTournamentsHint);
            QuietRepeats = ctx.Toggle("QuietRepeats", true, T.QuietRepeats, T.QuietRepeatsHint);
            NoScoutPitches = ctx.Toggle("NoScoutPitches", true, T.NoScout, T.NoScoutHint);
            AutoTravel = ctx.Toggle("AutoTravel", true, T.AutoTravel, T.AutoTravelHint);
            QuietPR = ctx.Toggle("QuietPrOffers", false, T.QuietPR, T.QuietPRHint);
            QuietEvents = ctx.Toggle("QuietTeamEvents", false, T.QuietEvents, T.QuietEventsHint);
            QuietVacation = ctx.Toggle("QuietVacation", false, T.QuietVacation, T.QuietVacationHint);
            AutoConfirm = ctx.Toggle("AutoConfirmNotices", true, T.AutoConfirm, T.AutoConfirmHint);
            AutoLawsuits = ctx.Toggle("AutoLawsuits", true, T.AutoLawsuits, T.AutoLawsuitsHint);
            AutoBudget = ctx.Toggle("AutoBudget", true, T.AutoBudget, T.AutoBudgetHint);
            ShowButton = ctx.Toggle("ShowButton", true, T.ShowBtn, T.ShowBtnHint);
            WageReserveMonths = ctx.Choice("WageReserveMonths", 3, new[] { 0, 1, 2, 3, 6 }, T.WageReserve);
            ctx.Harmony.PatchAll(typeof(AutoInboxModule).Assembly);
            Il2CppInterop.Runtime.Injection.ClassInjector.RegisterTypeInIl2Cpp<Runner>();
            var runner = new GameObject("MaxVoltAutoInbox"); UnityEngine.Object.DontDestroyOnLoad(runner); runner.hideFlags = HideFlags.HideAndDontSave;
            runner.AddComponent<Runner>();
#if DEVTEST
            Il2CppInterop.Runtime.Injection.ClassInjector.RegisterTypeInIl2Cpp<DevDriver>();
            var go = new GameObject("MaxVoltAutoInboxDev"); UnityEngine.Object.DontDestroyOnLoad(go); go.hideFlags = HideFlags.HideAndDontSave;
            go.AddComponent<DevDriver>();
            // started only by the test probe: "invoke AutoInbox.DevDriver Start" (F12 is Steam's screenshot key)
#endif
            ctx.Log.LogInfo("Auto Inbox ready");
        }

        internal static bool On => Ctx != null && Ctx.Enabled.Value;
    }

    // ticks the parts of the mod that are not hooks (budget)
    public class Runner : MonoBehaviour
    {
        public Runner(IntPtr p) : base(p) { }
        void Update()
        {
            try { Notices.Tick(); Budget.Tick(); JournalWindow.Tick(); } catch (Exception e) { AutoInboxModule.Ctx.Log.LogError(e); }
#if DEVTEST
            DevSelfTest.Tick();
#endif
        }
    }

    internal enum Cat { All, Tournaments, Transfers, News, Sponsors, Finance, Staff, Other, Unread }

    internal static class Mail
    {
        public static Cat Classify(DataEmail e)
        {
            string cn = "";
            try { cn = e.Content?.GetIl2CppType().Name ?? ""; } catch { }
            switch (cn)
            {
                case "TournamentFinalContent": case "PlayoffTeamsContent": case "TournamentRegistrationContent":
                case "MapPoolContent": case "MapStatsReportContent":
                    return Cat.Tournaments;
                case "TransferOfferContent": case "ContractOfferContent": case "RosterBuyoutContent":
                    return Cat.Transfers;
                case "TransferNewsContent": case "ClubRatingRecalcContent": case "ReputationChangesContent":
                case "PlayerOfYearAwardContent": case "AnnualERSRebalanceContent":
                    return Cat.News;
                case "SponsorTypeContent":
                    return Cat.Sponsors;
                case "FinanceReportContent": case "BudgetTypeContent": case "StickerMoneyContent":
                case "MonthlyReportContent": case "BankruptcyWarningContent":
                    return Cat.Finance;
                case "ScoutRecomendationContent": case "TrainingReportContent":
                    return Cat.Staff;
            }
            EmailAuthorType at;
            try { at = e.Author.Type; } catch { return Cat.Other; }
            return at switch
            {
                EmailAuthorType.Tournament => Cat.Tournaments,
                EmailAuthorType.News => Cat.News,
                EmailAuthorType.Sponsor => Cat.Sponsors,
                EmailAuthorType.Player => Cat.Transfers,
                EmailAuthorType.Team => Cat.Transfers,
                EmailAuthorType.Staff => Cat.Staff,
                _ => Cat.Other,
            };
        }

        static readonly HashSet<string> ImportantContent = new()
        {
            "ContractOfferContent", "TransferOfferContent", "RosterBuyoutContent", "TournamentRegistrationContent",
            "LawsuitEmailContent", "BankruptcyWarningContent", "InactivityWarningContent",
        };

        // waiting for our answer (DataEmail.IsActive), an offer or invitation, a warning — and not a letter we quieted
        public static bool IsImportant(DataEmail e)
        {
            if (e == null || !e.IsIncoming) return false;
            try { return !e.IsRead; } catch { return false; }
        }

        static readonly Dictionary<IntPtr, bool> QuietCache = new();
        static string _quietKey = "";
        public static bool IsQuiet(DataEmail e)
        {
            if (e == null || !e.IsIncoming) return false;
            string key = $"{DataEmails.Emails?.Count}|{AutoInboxModule.QuietNews.Value}|{AutoInboxModule.QuietTournaments.Value}|{AutoInboxModule.QuietRepeats.Value}";
            if (key != _quietKey) { _quietKey = key; QuietCache.Clear(); }
            if (QuietCache.TryGetValue(e.Pointer, out var q)) return q;
            try { q = QuietReason(e) != null; } catch { q = false; }
            QuietCache[e.Pointer] = q;
            return q;
        }

        // letters the game opened by itself while a category was picked: shown in that category until it changes
        internal static readonly HashSet<IntPtr> Pinned = new();
        public static bool Matches(DataEmail e, Cat c) =>
            c == Cat.All || Pinned.Contains(e.Pointer) || (c == Cat.Unread ? IsImportant(e) : Classify(e) == c);

        // ---- does a letter concern us? ----
        static long _day = -1;
        static readonly List<string> OurNames = new();
        static void RefreshNames()
        {
            long day = GlobalValues.CurrentDate.Ticks / TimeSpan.TicksPerDay;
            if (day == _day && OurNames.Count > 0) return;
            _day = day; OurNames.Clear();
            var team = GlobalValues.DataTeam;
            if (team == null) return;
            if (!string.IsNullOrEmpty(team.Name)) OurNames.Add(team.Name);
            try { var ac = team.GetAcademyTeam(); if (ac != null && !string.IsNullOrEmpty(ac.Name)) OurNames.Add(ac.Name); } catch { }
            try
            {
                var all = team.GetAllPlayersAndAcademy();
                if (all != null)
                    for (int i = 0; i < all.Count; i++)
                    {
                        var nick = all[i]?.Nick;
                        if (!string.IsNullOrEmpty(nick) && nick.Length >= 3) OurNames.Add(nick);
                    }
            }
            catch { }
        }

        static bool Ours(string teamId)
        {
            if (string.IsNullOrEmpty(teamId)) return false;
            try { return DataTeam.IsOwnedByUser(teamId); } catch { return false; }
        }

        static bool MentionsUs(DataEmail e)
        {
            RefreshNames();
            string text = (e.Subject ?? "") + "\n" + SafeBody(e);
            foreach (var n in OurNames)
                if (text.IndexOf(n, StringComparison.OrdinalIgnoreCase) >= 0) return true;
            return false;
        }

        static string SafeBody(DataEmail e)
        {
            try { return (e.BodyBeforeContent ?? "") + "\n" + (e.BodyAfterContent ?? "") + "\n" + (e.Body ?? ""); } catch { return ""; }
        }

        // null = not a quiet letter; otherwise a short reason for the log
        public static string QuietReason(DataEmail e)
        {
            string cn = "";
            try { cn = e.Content?.GetIl2CppType().Name ?? ""; } catch { }

            if (AutoInboxModule.QuietTournaments.Value)
            {
                if (cn == "TournamentFinalContent")
                {
                    var c = e.Content.TryCast<TournamentFinalContent>();
                    if (c?.Data != null && c.Data.Count > 0)
                    {
                        for (int i = 0; i < c.Data.Count; i++) if (Ours(c.Data[i]?.TeamId)) return null;
                        return "tournament without us (final)";
                    }
                }
                if (cn == "PlayoffTeamsContent")
                {
                    var c = e.Content.TryCast<PlayoffTeamsContent>();
                    if (c?.Data != null && c.Data.Count > 0)
                    {
                        for (int i = 0; i < c.Data.Count; i++) if (Ours(c.Data[i]?.TeamId)) return null;
                        return "tournament without us (play-off)";
                    }
                }
            }

            if (AutoInboxModule.QuietNews.Value)
            {
                bool news = false;
                try { news = e.Author.Type == EmailAuthorType.News; } catch { }
                if (cn == "TransferNewsContent")
                {
                    news = true;
                    var c = e.Content.TryCast<TransferNewsContent>();
                    if (c?.OffersData != null)
                        for (int i = 0; i < c.OffersData.Count; i++)
                        {
                            var o = c.OffersData[i];
                            if (o != null && (Ours(o.TeamInput) || Ours(o.TeamOutput))) return null;
                        }
                }
                // rumours ("X is watching Y") are quieted even when Y is ours; only digests with our own deals stay
                if (news) return cn == "TransferNewsContent" ? "transfer news about other clubs" : "news / rumours";
            }
            // the same sender with the same subject again (contract refusals, reminders): only the first stays unread
            // a pre-match analysis is about one match: a rematch within 30 days brings a new report, never a repeat
            // offers, contracts, lawsuits, invitations are never repeats: each round of a negotiation is a new letter with
            // the same sender and subject, and quieting it left the player without the answer
            if (AutoInboxModule.QuietRepeats.Value && cn != "MapStatsReportContent" && !ImportantContent.Contains(cn))
            {
                try
                {
                    string aid = e.Author.AuthorId, subj = e.Subject;
                    if (!string.IsNullOrEmpty(aid) && !string.IsNullOrEmpty(subj))
                    {
                        var all = DataEmails.Emails; var since = GlobalValues.CurrentDate.AddDays(-30);
                        for (int i = 0; i < all.Count; i++)
                        {
                            var o = all[i];
                            if (o == null || o.Pointer == e.Pointer || !o.IsIncoming || o.Subject != subj || o.Date < since || o.Date > e.Date) continue;
                            if (o.Author.AuthorId == aid) return "repeat of an earlier letter";
                        }
                    }
                }
                catch { }
            }
            return null;
        }
    }

    // ---- quiet mail on arrival ----
    [HarmonyPatch(typeof(DataEmails), nameof(DataEmails.Add))]
    internal static class AddPatch
    {
        static int _quiet, _seen;
        static bool Prefix(DataEmail email)
        {
            if (!AutoInboxModule.On || email == null || !email.IsIncoming) return true;
            if (++_seen <= 300)
                try { AutoInboxModule.Ctx.Log.LogInfo($"[mail] {Mail.Classify(email)} | {email.Content?.GetIl2CppType().Name ?? "-"} | {email.Author.Type} | '{email.Subject}'"); } catch { }
            string why = null;
            try { why = Mail.QuietReason(email); } catch (Exception ex) { AutoInboxModule.Ctx.Log.LogWarning("[quiet] " + ex.Message); }
            if (why == null) return true;
            Journal.Count(ref Journal.MailQuiet);
            if (++_quiet <= 30 || _quiet % 50 == 0)
                AutoInboxModule.Ctx.Log.LogInfo($"[spam] #{_quiet} '{email.Subject}' ({why}) not delivered");
            return false;
        }
    }

    // ---- scout pitches ----
    [HarmonyPatch(typeof(ScoutChatFeed), nameof(ScoutChatFeed.FlushScoutChatCandidates))]
    internal static class ScoutPitchPatch
    {
        static int _skipped;
        static bool Prefix(Il2CppSystem.Collections.Generic.List<Il2CppSystem.ValueTuple<DataPlayer, DialogSubject>> candidates)
        {
            if (!AutoInboxModule.On || !AutoInboxModule.NoScoutPitches.Value) return true;
            int n = candidates?.Count ?? 0;
            if (n > 0)
            {
                _skipped += n;
                Journal.Count(ref Journal.ScoutQuiet, n);
                AutoInboxModule.Ctx.Log.LogInfo($"[scout] {n} pitch(es) not sent ({_skipped} so far)");
                candidates.Clear();
            }
            return false;
        }
    }

    // ---- staff requests in chat ----
    // TalkEventEngine.CheckDialogResult (read from GameAssembly): for tickets / hotel the "no" answer buys the standard
    // option and costs the asker 1 morale, "let's think" buys the standard option with no morale change, "yes" buys
    // the premium one. With AutoTravel on, the question is not asked and the standard option is bought, as "let's think".
    [HarmonyPatch(typeof(TalkEventEngine), nameof(TalkEventEngine.CreateDialog))]
    internal static class DialogPatch
    {
        static readonly HashSet<DialogSubject> Pr = new() { DialogSubject.photoshoot, DialogSubject.charity_stream, DialogSubject.social_media_promotion };
        static int _n;

        static bool Prefix(int idDialog, DataUser user, string dynamicValue)
        {
            if (!AutoInboxModule.On) return true;
            DialogSubject subject;
            try { var d = DataChatDialogs.ReturnChatDialogById(idDialog); if (d == null) return true; subject = d.Subject; }
            catch { return true; }

            if (AutoInboxModule.AutoTravel.Value && (subject == DialogSubject.business_class_tickets || subject == DialogSubject.five_star_hotel))
            {
                try
                {
                    var fin = FinancesEventEngine.Instance;
                    if (fin == null) return true;
                    var team = TalkEventEngine.TravellingTeamOf(dynamicValue);
                    if (subject == DialogSubject.business_class_tickets) fin.BuyTickets(false, team);
                    else fin.FiveStarHotel(false, team);
                    Log($"[chat] {subject}: answered for you, standard option bought ({team?.Name ?? "our team"})");
                    Journal.Count(ref Journal.Questions);
                    Journal.Add(string.Format(T.Get(subject == DialogSubject.business_class_tickets ? T.TravelTickets : T.TravelHotel), team?.Name ?? GlobalValues.DataTeam?.Name), toast: false);
                    return false;
                }
                catch (Exception e) { AutoInboxModule.Ctx.Log.LogWarning("[chat] travel " + e.Message); return true; }
            }
            if (AutoInboxModule.QuietPR.Value && Pr.Contains(subject)) { Log($"[chat] {subject}: not asked"); Journal.Count(ref Journal.Questions); return false; }
            // "training stopped due to event" (Event Manager): "yes" sends the whole team to a paid 7-day event (no training,
            // some PR, +1 morale to the asker), "no" and ignoring cost 1 morale, "let's think" does nothing. Not asking = "let's think".
            if (AutoInboxModule.QuietEvents.Value && subject == DialogSubject.training_stopped_due_to_event) { Log($"[chat] team event offer: not asked"); Journal.Count(ref Journal.Questions); return false; }
            if (AutoInboxModule.QuietVacation.Value && subject == DialogSubject.vacation) { Log($"[chat] vacation request of {user?.Nick}: not asked"); Journal.Count(ref Journal.Questions); return false; }
            Asked(subject, user);
            return true;
        }

        // research: which questions still reach the player (subject counts in the log, every 10th repeat)
        static readonly Dictionary<DialogSubject, int> AskedCount = new();
        static void Asked(DialogSubject s, DataUser user)
        {
            AskedCount.TryGetValue(s, out var n); AskedCount[s] = ++n;
            if (n <= 3 || n % 10 == 0) AutoInboxModule.Ctx.Log.LogInfo($"[chat] asked the player: {s} (from {user?.Nick ?? "?"}, #{n})");
        }

        static void Log(string m) { if (++_n <= 50 || _n % 25 == 0) AutoInboxModule.Ctx.Log.LogInfo(m); }
    }

    internal static partial class T
    {
        // in a nested class: T is partial, and field initializers of other files may run before this one
        static class Langs { internal static readonly string[] K = { "en", "uk", "ru", "fr", "de", "es", "pl", "pt", "zh", "sv", "tr", "hr", "nl", "hu", "it", "ja", "kk", "ko", "ro", "sk" }; }
        static string[] K => Langs.K;
        static L10n M(params string[] v) { var l = new L10n(); for (int i = 0; i < K.Length && i < v.Length; i++) l[K[i]] = v[i]; return l; }
        public static string Get(L10n t) => t.Get(Hub.Lang);
        public static readonly L10n AutoLawsuits = M("Handle lawsuits for me", "Вирішувати позови за мене", "Решать иски за меня", "Gérer les procès pour moi", "Klagen für mich regeln", "Resolver demandas por mí", "Załatwiaj pozwy za mnie", "Resolver processos por mim", "替我处理诉讼", "Sköt stämningar åt mig", "Davaları benim yerime çöz", "Rješavaj tužbe umjesto mene", "Rechtszaken voor mij afhandelen", "Perek intézése helyettem", "Gestisci le cause per me", "訴訟を代わりに処理", "Сот талаптарын мен үшін шешу", "소송 대신 처리", "Rezolvă procesele în locul meu", "Riešiť žaloby za mňa");
        public static readonly L10n AutoLawsuitsHint = M("Court only with a lawyer of legal knowledge 13+ (never costs more than paying half), otherwise pay half", "Суд лише з юристом, що має юридичні знання 13+ (ніколи не дорожче за половину), інакше сплатити половину", "Суд только с юристом с юридическими знаниями 13+ (никогда не дороже половины), иначе заплатить половину", "Tribunal seulement avec un avocat de connaissances juridiques 13+ (jamais plus cher que la moitié), sinon payer la moitié", "Gericht nur mit Anwalt ab Rechtskenntnis 13 (nie teurer als die Hälfte), sonst die Hälfte zahlen", "Juicio solo con un abogado de conocimiento legal 13+ (nunca cuesta más que la mitad); si no, pagar la mitad", "Sąd tylko z prawnikiem o wiedzy prawniczej 13+ (nigdy drożej niż połowa), inaczej zapłać połowę", "Tribunal só com advogado de conhecimento jurídico 13+ (nunca custa mais que a metade); senão, pagar a metade", "只有律师法律知识达到 13 以上才上法庭（绝不比支付一半更贵），否则支付一半", "Domstol bara med en advokat med juridisk kunskap 13+ (aldrig dyrare än halva), annars betala hälften", "Yalnızca hukuk bilgisi 13+ olan avukatla mahkemeye (asla yarısından pahalı değil), yoksa yarısını öde", "Sud samo s odvjetnikom pravnog znanja 13+ (nikad skuplje od pola), inače platiti pola", "Rechtbank alleen met een advocaat met juridische kennis 13+ (nooit duurder dan de helft), anders de helft betalen", "Bíróság csak 13+ jogi tudású ügyvéddel (sosem drágább a felénél), különben a fele kifizetése", "Tribunale solo con un avvocato con conoscenza legale 13+ (mai più caro della metà), altrimenti pagare metà", "法律知識 13 以上の弁護士がいる時だけ裁判（半額より高くならない）、それ以外は半額を支払う", "Құқықтық білімі 13+ заңгер болса ғана сот (ешқашан жартысынан қымбат емес), әйтпесе жартысын төлеу", "법률 지식 13 이상 변호사가 있을 때만 재판(절반보다 비싸지 않음), 아니면 절반 지불", "Instanță doar cu un avocat cu cunoștințe juridice 13+ (niciodată mai scump decât jumătate), altfel plătește jumătate", "Súd len s právnikom s právnymi znalosťami 13+ (nikdy drahšie ako polovica), inak zaplatiť polovicu");
        public static readonly L10n LawsuitCourt = M("Lawsuit '{0}': went to court (lawyer {1}/20)", "Позов «{0}»: пішли до суду (юрист {1}/20)", "Иск «{0}»: пошли в суд (юрист {1}/20)", "Procès « {0} » : direction le tribunal (avocat {1}/20)", "Klage „{0}“: vor Gericht gegangen (Anwalt {1}/20)", "Demanda «{0}»: a juicio (abogado {1}/20)", "Pozew „{0}”: idziemy do sądu (prawnik {1}/20)", "Processo “{0}”: fomos ao tribunal (advogado {1}/20)", "诉讼「{0}」：已上法庭（律师 {1}/20）", "Stämning ”{0}”: till domstol (advokat {1}/20)", "Dava «{0}»: mahkemeye gidildi (avukat {1}/20)", "Tužba „{0}”: idemo na sud (odvjetnik {1}/20)", "Rechtszaak ‘{0}’: naar de rechter (advocaat {1}/20)", "Per: „{0}” – bíróság elé (ügyvéd {1}/20)", "Causa «{0}»: in tribunale (avvocato {1}/20)", "訴訟「{0}」：裁判へ（弁護士 {1}/20）", "Сот талабы «{0}»: сотқа бардық (заңгер {1}/20)", "소송 '{0}': 재판 진행 (변호사 {1}/20)", "Proces „{0}”: la instanță (avocat {1}/20)", "Žaloba „{0}“: ideme na súd (právnik {1}/20)");
        public static readonly L10n LawsuitSettle = M("Lawsuit '{0}': paid half, {1}", "Позов «{0}»: сплачено половину, {1}", "Иск «{0}»: оплачена половина, {1}", "Procès « {0} » : moitié payée, {1}", "Klage „{0}“: Hälfte gezahlt, {1}", "Demanda «{0}»: pagada la mitad, {1}", "Pozew „{0}”: zapłacono połowę, {1}", "Processo “{0}”: metade paga, {1}", "诉讼「{0}」：已支付一半，{1}", "Stämning ”{0}”: hälften betald, {1}", "Dava «{0}»: yarısı ödendi, {1}", "Tužba „{0}”: plaćena polovica, {1}", "Rechtszaak ‘{0}’: helft betaald, {1}", "Per: „{0}” – a fele kifizetve, {1}", "Causa «{0}»: pagata la metà, {1}", "訴訟「{0}」：半額を支払い、{1}", "Сот талабы «{0}»: жартысы төленді, {1}", "소송 '{0}': 절반 지불, {1}", "Proces „{0}”: plătită jumătate, {1}", "Žaloba „{0}“: zaplatená polovica, {1}");
        public static readonly L10n AutoConfirm = M("Confirm notice-only letters for me", "Підтверджувати за мене листи «лише до відома»", "Подтверждать за меня письма «только к сведению»", "Confirmer pour moi les lettres d'information", "Reine Info-Briefe für mich bestätigen", "Confirmar por mí las cartas solo informativas", "Potwierdzaj za mnie listy tylko do wiadomości", "Confirmar por mim cartas só informativas", "替我确认仅通知类邮件", "Bekräfta rena informationsbrev åt mig", "Yalnızca bilgi amaçlı mektupları benim yerime onayla", "Potvrđuj umjesto mene pisma samo na znanje", "Alleen-ter-info-brieven voor mij bevestigen", "Csak tájékoztató levelek jóváhagyása helyettem", "Conferma per me le lettere solo informative", "お知らせだけのメールを代わりに確認", "Тек хабарлама хаттарын мен үшін растау", "알림용 메일 대신 확인", "Confirmă în locul meu scrisorile doar informative", "Potvrdzovať za mňa listy len na vedomie");
        public static readonly L10n AutoConfirmHint = M("Bonuses, reports: letters with a single OK button. Offers and contracts stay yours", "Бонуси, звіти: листи з однією кнопкою OK. Пропозиції й контракти лишаються вам", "Бонусы, отчёты: письма с одной кнопкой OK. Предложения и контракты остаются вам", "Primes, rapports : lettres avec un seul bouton OK. Offres et contrats restent à vous", "Boni, Berichte: Briefe mit nur einem OK-Knopf. Angebote und Verträge bleiben bei dir", "Bonos, informes: cartas con un solo botón OK. Ofertas y contratos siguen siendo tuyos", "Premie, raporty: listy z jednym przyciskiem OK. Oferty i kontrakty zostają dla ciebie", "Bônus, relatórios: cartas com um só botão OK. Ofertas e contratos continuam com você", "奖金、报告：只有一个确定按钮的邮件。报价和合同仍由你处理", "Bonusar, rapporter: brev med bara en OK-knapp. Bud och kontrakt sköter du", "Primler, raporlar: tek OK düğmeli mektuplar. Teklifler ve sözleşmeler sende kalır", "Bonusi, izvješća: pisma s jednim gumbom OK. Ponude i ugovori ostaju tebi", "Bonussen, rapporten: brieven met één OK-knop. Aanbiedingen en contracten blijven bij jou", "Bónuszok, jelentések: csak OK gombos levelek. Ajánlatok és szerződések nálad maradnak", "Bonus, rapporti: lettere con un solo pulsante OK. Offerte e contratti restano a te", "ボーナスやレポートなど OK ボタンだけのメール。オファーと契約はあなたが判断", "Бонустар, есептер: бір ғана OK түймесі бар хаттар. Ұсыныстар мен келісімшарттар сізде қалады", "보너스, 보고서 등 확인 버튼만 있는 메일. 제안과 계약은 직접 처리", "Bonusuri, rapoarte: scrisori cu un singur buton OK. Ofertele și contractele rămân la tine", "Bonusy, správy: listy s jedným tlačidlom OK. Ponuky a zmluvy ostávajú tebe");
        public static readonly L10n NoticeDone = M("Confirmed for you: {0}", "Підтверджено за вас: {0}", "Подтверждено за вас: {0}", "Confirmé pour vous : {0}", "Für dich bestätigt: {0}", "Confirmado por ti: {0}", "Potwierdzono za ciebie: {0}", "Confirmado por você: {0}", "已替你确认：{0}", "Bekräftat åt dig: {0}", "Senin yerine onaylandı: {0}", "Potvrđeno umjesto tebe: {0}", "Voor je bevestigd: {0}", "Jóváhagyva helyetted: {0}", "Confermato per te: {0}", "代わりに確認しました：{0}", "Сіз үшін расталды: {0}", "대신 확인함: {0}", "Confirmat în locul tău: {0}", "Potvrdené za teba: {0}");
        public static readonly L10n AutoBudget = M("Distribute free money for me", "Розподіляти вільні гроші за мене", "Распределять свободные деньги за меня", "Répartir l'argent libre pour moi", "Freies Geld für mich verteilen", "Repartir el dinero libre por mí", "Rozdzielaj wolne pieniądze za mnie", "Distribuir o dinheiro livre por mim", "替我分配未分配资金", "Fördela fria pengar åt mig", "Boştaki parayı benim yerime dağıt", "Raspodijeli slobodan novac umjesto mene", "Vrij geld voor mij verdelen", "Szabad pénz elosztása helyettem", "Distribuisci i soldi liberi al posto mio", "未配分の資金を代わりに配分", "Бос ақшаны мен үшін бөлу", "남는 자금 대신 배분", "Distribuie banii liberi în locul meu", "Rozdeľovať voľné peniaze za mňa");
        public static readonly L10n AutoBudgetHint = M("Wages first, the rest to transfers", "Спершу зарплати, решта в трансфери", "Сначала зарплаты, остальное в трансферы", "D'abord les salaires, le reste aux transferts", "Zuerst Gehälter, der Rest in Transfers", "Primero salarios, el resto a fichajes", "Najpierw pensje, reszta na transfery", "Primeiro salários, o resto para transferências", "先保证工资，其余转入转会预算", "Först löner, resten till övergångar", "Önce maaşlar, kalanı transfere", "Prvo plaće, ostatak za transfere", "Eerst salarissen, de rest naar transfers", "Először fizetések, a többi átigazolásra", "Prima gli stipendi, il resto ai trasferimenti", "まず給与、残りは移籍予算へ", "Алдымен жалақы, қалғаны трансферге", "급여 먼저, 나머지는 이적 예산으로", "Întâi salariile, restul la transferuri", "Najprv mzdy, zvyšok na prestupy");
        public static readonly L10n WageReserve = M("Months of wages to keep", "Скільки місяців зарплат тримати", "Сколько месяцев зарплат держать", "Mois de salaires en réserve", "Monate Gehälter als Reserve", "Meses de salarios en reserva", "Ile miesięcy pensji trzymać", "Meses de salários em reserva", "保留几个月的工资", "Månader av löner i reserv", "Kaç aylık maaş ayrılsın", "Koliko mjeseci plaća čuvati", "Maanden salaris als reserve", "Hány havi fizetés maradjon", "Mesi di stipendi da tenere", "給与を何か月分確保するか", "Неше айлық жалақы сақтау", "보유할 급여 개월 수", "Câte luni de salarii să păstrez", "Koľko mesiacov miezd držať");
        public static readonly L10n BudgetDone = M("Free money {0}: {1} to wages, {2} to transfers", "Вільні гроші {0}: {1} у зарплати, {2} у трансфери", "Свободные деньги {0}: {1} в зарплаты, {2} в трансферы", "Argent libre {0} : {1} aux salaires, {2} aux transferts", "Freies Geld {0}: {1} in Gehälter, {2} in Transfers", "Dinero libre {0}: {1} a salarios, {2} a fichajes", "Wolne pieniądze {0}: {1} na pensje, {2} na transfery", "Dinheiro livre {0}: {1} para salários, {2} para transferências", "未分配资金 {0}：{1} 转入工资，{2} 转入转会", "Fria pengar {0}: {1} till löner, {2} till övergångar", "Boştaki para {0}: {1} maaşa, {2} transfere", "Slobodan novac {0}: {1} za plaće, {2} za transfere", "Vrij geld {0}: {1} naar salarissen, {2} naar transfers", "Szabad pénz {0}: {1} fizetésre, {2} átigazolásra", "Soldi liberi {0}: {1} agli stipendi, {2} ai trasferimenti", "未配分の資金 {0}：給与へ {1}、移籍へ {2}", "Бос ақша {0}: жалақыға {1}, трансферге {2}", "남는 자금 {0}: 급여 {1}, 이적 {2}", "Bani liberi {0}: {1} la salarii, {2} la transferuri", "Voľné peniaze {0}: {1} na mzdy, {2} na prestupy");

        public static readonly L10n Filter = M("Category filter in Mail", "Фільтр за категоріями в пошті", "Фильтр по категориям в почте", "Filtre par catégorie dans le courrier",
            "Kategorienfilter in der Post", "Filtro por categorías en el correo", "Filtr kategorii w poczcie", "Filtro por categoria no correio", "邮件分类筛选",
            "Kategorifilter i posten", "Postada kategori filtresi", "Filtar kategorija u pošti", "Categoriefilter in de post", "Kategóriaszűrő a postában",
            "Filtro per categoria nella posta", "メールのカテゴリ絞り込み", "Поштада санат бойынша сүзгі", "메일 카테고리 필터", "Filtru pe categorii în poștă", "Filter kategórií v pošte");
        public static readonly L10n FilterHint = M("Tournaments, transfers, news, sponsors, finance, staff", "Турніри, трансфери, новини, спонсори, фінанси, штат",
            "Турниры, трансферы, новости, спонсоры, финансы, штат", "Tournois, transferts, actus, sponsors, finances, staff", "Turniere, Transfers, News, Sponsoren, Finanzen, Personal",
            "Torneos, fichajes, noticias, patrocinadores, finanzas, personal", "Turnieje, transfery, newsy, sponsorzy, finanse, sztab", "Torneios, transferências, notícias, patrocinadores, finanças, equipe",
            "赛事、转会、新闻、赞助、财务、员工", "Turneringar, övergångar, nyheter, sponsorer, ekonomi, personal", "Turnuvalar, transferler, haberler, sponsorlar, finans, personel",
            "Turniri, transferi, vijesti, sponzori, financije, osoblje", "Toernooien, transfers, nieuws, sponsors, financiën, staf", "Tornák, átigazolások, hírek, szponzorok, pénzügy, stáb",
            "Tornei, trasferimenti, notizie, sponsor, finanze, staff", "大会・移籍・ニュース・スポンサー・財務・スタッフ", "Турнирлер, трансферлер, жаңалықтар, демеушілер, қаржы, штат",
            "대회, 이적, 뉴스, 스폰서, 재정, 스태프", "Turnee, transferuri, știri, sponsori, finanțe, staff", "Turnaje, prestupy, správy, sponzori, financie, personál");
        public static readonly L10n QuietNews = M("No news about other clubs", "Без новин про інші клуби", "Без новостей о других клубах", "Pas d'actus sur les autres clubs", "Keine News über andere Clubs", "Sin noticias de otros clubes", "Bez newsów o innych klubach", "Sem notícias de outros clubes", "不再接收其他俱乐部的新闻", "Inga nyheter om andra klubbar", "Diğer kulüplerin haberleri yok", "Bez vijesti o drugim klubovima", "Geen nieuws over andere clubs", "Nincsenek hírek más klubokról", "Niente notizie su altri club", "他クラブのニュースなし", "Басқа клубтар туралы жаңалықсыз", "다른 클럽 뉴스 받지 않기", "Fără știri despre alte cluburi", "Bez správ o iných kluboch");
        public static readonly L10n QuietNewsHint = M("Rumours too; deals of our club still arrive", "І чуток теж; угоди нашого клубу приходять", "И слухов тоже; сделки нашего клуба приходят", "Ni rumeurs ; les transferts de notre club arrivent", "Auch keine Gerüchte; Deals unseres Clubs kommen an", "Ni rumores; los fichajes de nuestro club llegan", "Ani plotek; transfery naszego klubu przychodzą", "Nem rumores; negócios do nosso clube chegam", "传闻也不收；涉及我们俱乐部的交易照常送达", "Inga rykten heller; vår klubbs affärer kommer fram", "Söylenti de yok; kulübümüzün transferleri gelir", "Ni glasina; transferi našeg kluba stižu", "Ook geen geruchten; deals van onze club komen binnen", "Pletykák sem; a klubunk üzletei megérkeznek", "Né voci; gli affari del nostro club arrivano", "噂もなし。自クラブの取引は届く", "Қауесет те жоқ; клубымыздың мәмілелері келеді", "소문도 제외, 우리 클럽 거래는 도착", "Nici zvonuri; tranzacțiile clubului nostru sosesc", "Ani fámy; obchody nášho klubu prídu");
        public static readonly L10n QuietTournaments = M("No letters about tournaments without us", "Без листів про турніри без нас", "Без писем о турнирах без нас", "Pas de lettres sur les tournois sans nous", "Keine Briefe zu Turnieren ohne uns", "Sin cartas de torneos sin nosotros", "Bez listów o turniejach bez nas", "Sem cartas de torneios sem nós", "不再接收我们未参加的赛事邮件", "Inga brev om turneringar utan oss", "Katılmadığımız turnuva mektupları yok", "Bez pisama o turnirima bez nas", "Geen brieven over toernooien zonder ons", "Nincs levél a nélkülünk zajló tornákról", "Niente lettere su tornei senza di noi", "不参加の大会のメールなし", "Біз қатыспайтын турнир хаттарысыз", "우리가 없는 대회 메일 받지 않기", "Fără scrisori despre turnee fără noi", "Bez listov o turnajoch bez nás");
        public static readonly L10n QuietTournamentsHint = M("Results and play-off letters", "Листи про результати й плей-оф", "Письма о результатах и плей-офф",
            "Résultats et phases finales", "Ergebnisse und Play-offs", "Resultados y playoffs", "Wyniki i play-offy", "Resultados e playoffs", "结果和季后赛邮件",
            "Resultat och slutspel", "Sonuçlar ve playoff", "Rezultati i doigravanje", "Uitslagen en play-offs", "Eredmények és rájátszás", "Risultati e playoff",
            "結果とプレーオフのメール", "Нәтижелер мен плей-офф хаттары", "결과·플레이오프 메일", "Rezultate și play-off", "Výsledky a play-off");
        public static readonly L10n DropQuiet = M("Don't keep those at all", "Не зберігати їх узагалі", "Не сохранять их вообще", "Ne pas les garder du tout",
            "Gar nicht erst behalten", "No guardarlos en absoluto", "W ogóle ich nie zapisywać", "Não guardar de forma alguma", "完全不保留这些邮件",
            "Spara dem inte alls", "Hiç saklama", "Uopće ih ne čuvati", "Helemaal niet bewaren", "Egyáltalán ne tárolja őket", "Non conservarle affatto",
            "そもそも保存しない", "Мүлде сақтамау", "아예 보관하지 않음", "Nu le păstra deloc", "Vôbec ich neukladať");
        public static readonly L10n DropQuietHint = M("Off: they stay in their category", "Вимкнено: вони лежать у своїй категорії", "Выключено: они лежат в своей категории",
            "Désactivé : elles restent dans leur catégorie", "Aus: sie bleiben in ihrer Kategorie", "Desactivado: se quedan en su categoría", "Wyłączone: zostają w swojej kategorii",
            "Desligado: ficam na sua categoria", "关闭时：它们保留在各自分类中", "Av: de ligger kvar i sin kategori", "Kapalı: kendi kategorilerinde kalır",
            "Isključeno: ostaju u svojoj kategoriji", "Uit: ze blijven in hun categorie", "Ki: a saját kategóriájukban maradnak", "Disattivato: restano nella loro categoria",
            "オフ：各カテゴリに残る", "Өшірулі: өз санатында қалады", "끄면: 각 카테고리에 남음", "Oprit: rămân în categoria lor", "Vypnuté: zostanú vo svojej kategórii");
        public static readonly L10n NoScout = M("Scout stops pitching players in chat", "Скаут не нав'язує гравців у чаті", "Скаут не навязывает игроков в чате",
            "Le scout ne propose plus de joueurs dans le chat", "Scout preist keine Spieler mehr im Chat an", "El ojeador deja de ofrecer jugadores en el chat", "Skaut nie wciska graczy na czacie",
            "O olheiro para de oferecer jogadores no chat", "球探不再在聊天中推销选手", "Scouten slutar tjata om spelare i chatten", "Gözlemci sohbette oyuncu önermeyi bırakır",
            "Skaut prestaje nuditi igrače u chatu", "Scout stopt met spelers aanprijzen in de chat", "A megfigyelő nem ajánlgat játékosokat a csetben", "L'osservatore smette di proporre giocatori in chat",
            "スカウトがチャットで選手を勧めなくなる", "Скаут чатта ойыншыларды ұсынбайды", "스카우트가 채팅으로 선수를 권하지 않음", "Scoutul nu mai propune jucători în chat", "Skaut prestane ponúkať hráčov v chate");
        public static readonly L10n NoScoutHint = M("Saying 'not for us' costs morale", "Відповідь «не для нас» знижує мораль", "Ответ «не для нас» снижает мораль",
            "Répondre « pas pour nous » coûte du moral", "„Nichts für uns“ kostet Moral", "Responder «no es para nosotros» baja la moral", "Odpowiedź „nie dla nas” obniża morale",
            "Responder «não é para nós» reduz a moral", "回答“不适合我们”会降低士气", "Att svara 'inte för oss' sänker moralen", "'Bize göre değil' demek morali düşürür",
            "Odgovor 'nije za nas' smanjuje moral", "'Niets voor ons' kost moraal", "A „nem nekünk való” válasz rontja a morált", "Rispondere «non fa per noi» abbassa il morale",
            "「今は不要」と答えると士気が下がる", "«Бізге емес» деп жауап беру моральді түсіреді", "'우리와 안 맞음' 답변은 사기를 낮춤", "Răspunsul „nu e pentru noi” scade moralul", "Odpoveď „nie pre nás“ znižuje morálku");

        public static readonly L10n QuietRepeats = M("No repeated letters", "Без повторних листів", "Без повторных писем", "Pas de lettres répétées", "Keine wiederholten Briefe", "Sin cartas repetidas", "Bez powtórzonych listów", "Sem cartas repetidas", "不再接收重复邮件", "Inga upprepade brev", "Tekrarlanan mektup yok", "Bez ponovljenih pisama", "Geen herhaalde brieven", "Nincsenek ismétlődő levelek", "Niente lettere ripetute", "繰り返しのメールなし", "Қайталанған хаттарсыз", "반복 메일 받지 않기", "Fără scrisori repetate", "Bez opakovaných listov");
        public static readonly L10n QuietRepeatsHint = M("Same sender and subject within 30 days", "Той самий відправник і тема протягом 30 днів", "Тот же отправитель и тема в течение 30 дней",
            "Même expéditeur et même objet sur 30 jours", "Gleicher Absender und Betreff binnen 30 Tagen", "Mismo remitente y asunto en 30 días", "Ten sam nadawca i temat w ciągu 30 dni",
            "Mesmo remetente e assunto em 30 dias", "30 天内同一发件人同一主题", "Samma avsändare och ämne inom 30 dagar", "30 gün içinde aynı gönderen ve konu",
            "Isti pošiljatelj i tema unutar 30 dana", "Zelfde afzender en onderwerp binnen 30 dagen", "Ugyanaz a feladó és tárgy 30 napon belül", "Stesso mittente e oggetto entro 30 giorni",
            "30日以内の同じ差出人・件名", "30 күн ішінде бір жіберуші мен тақырып", "30일 내 같은 발신자·제목", "Același expeditor și subiect în 30 de zile", "Rovnaký odosielateľ a predmet do 30 dní");
        public static readonly L10n AutoTravel = M("Answer ticket and hotel questions for me", "Відповідати за мене про квитки й готелі", "Отвечать за меня про билеты и отели",
            "Répondre pour moi sur les billets et hôtels", "Fragen zu Tickets und Hotels für mich beantworten", "Responder por mí sobre billetes y hoteles", "Odpowiadać za mnie o bilety i hotele",
            "Responder por mim sobre passagens e hotéis", "替我回答机票和酒店问题", "Svara åt mig om biljetter och hotell", "Bilet ve otel sorularını benim yerime yanıtla",
            "Odgovaraj umjesto mene o kartama i hotelima", "Vragen over tickets en hotels voor mij beantwoorden", "Válaszoljon helyettem a jegyekről és szállodákról", "Rispondi per me su biglietti e hotel",
            "航空券とホテルの質問に代わりに答える", "Билет пен қонақүй туралы менің орныма жауап беру", "항공권·호텔 질문에 대신 답하기", "Răspunde în locul meu despre bilete și hoteluri", "Odpovedať za mňa o lístkoch a hoteloch");
        public static readonly L10n AutoTravelHint = M("Standard class, nobody's morale drops", "Звичайний клас, мораль ні в кого не падає", "Обычный класс, мораль ни у кого не падает",
            "Classe standard, le moral de personne ne baisse", "Standardklasse, niemandes Moral sinkt", "Clase estándar, la moral de nadie baja", "Zwykła klasa, nikomu nie spada morale",
            "Classe padrão, a moral de ninguém cai", "普通舱位，没人士气下降", "Standardklass, ingens moral sjunker", "Standart sınıf, kimsenin morali düşmez",
            "Obična klasa, nikome ne pada moral", "Standaardklasse, niemands moraal daalt", "Normál osztály, senkinek sem romlik a morálja", "Classe standard, il morale di nessuno cala",
            "通常クラス、誰の士気も下がらない", "Қарапайым класс, ешкімнің моралі түспейді", "일반석, 누구의 사기도 떨어지지 않음", "Clasă standard, moralul nimănui nu scade", "Bežná trieda, nikomu neklesne morálka");
        public static readonly L10n QuietPR = M("No photoshoot, stream and social media offers", "Без пропозицій фотосесій, стрімів і соцмереж", "Без предложений фотосессий, стримов и соцсетей",
            "Pas d'offres de shooting, stream ou réseaux sociaux", "Keine Angebote für Fotoshootings, Streams und Social Media", "Sin ofertas de sesión de fotos, stream y redes", "Bez propozycji sesji, streamów i social mediów",
            "Sem ofertas de ensaio, stream e redes sociais", "不再询问拍摄、直播和社媒活动", "Inga erbjudanden om fotografering, stream och sociala medier", "Fotoğraf çekimi, yayın ve sosyal medya teklifi yok",
            "Bez ponuda za fotografiranje, streamove i društvene mreže", "Geen aanbiedingen voor fotoshoot, stream en social media", "Nincs fotózás-, stream- és közösségimédia-ajánlat", "Niente proposte di servizi foto, stream e social",
            "撮影・配信・SNSの提案なし", "Фотосессия, стрим және әлеуметтік желі ұсыныстарысыз", "화보·방송·SNS 제안 받지 않기", "Fără oferte de ședințe foto, stream și social media", "Bez ponúk fotenia, streamov a sociálnych sietí");
        public static readonly L10n QuietPRHint = M("They cost money; nobody will ask", "Вони коштують грошей; питати не будуть", "Они стоят денег; спрашивать не будут",
            "Elles coûtent de l'argent ; personne ne demandera", "Sie kosten Geld; es wird nicht mehr gefragt", "Cuestan dinero; nadie lo preguntará", "Kosztują pieniądze; nikt nie zapyta",
            "Custam dinheiro; ninguém vai perguntar", "这些活动要花钱；不会再询问", "De kostar pengar; ingen frågar längre", "Para tutarlar; artık sorulmaz",
            "Koštaju novac; nitko neće pitati", "Ze kosten geld; er wordt niet meer gevraagd", "Pénzbe kerülnek; senki nem kérdez", "Costano soldi; nessuno lo chiederà",
            "費用がかかる。今後は聞かれない", "Олар ақшаға түседі; енді сұрамайды", "비용이 들며, 더는 묻지 않음", "Costă bani; nimeni nu va mai întreba", "Stoja peniaze; nikto sa nebude pýtať");
        public static readonly L10n QuietEvents = M("No offers of week-long team events", "Без пропозицій тижневих заходів команди", "Без предложений недельных мероприятий команды",
            "Pas d'offres d'événements d'équipe d'une semaine", "Keine Angebote für einwöchige Team-Events", "Sin ofertas de eventos de equipo de una semana", "Bez propozycji tygodniowych wydarzeń drużyny",
            "Sem ofertas de eventos de equipe de uma semana", "不再询问为期一周的团队活动", "Inga erbjudanden om veckolånga lagevent", "Bir haftalık takım etkinliği teklifi yok",
            "Bez ponuda za tjedne timske događaje", "Geen aanbiedingen voor teamevenementen van een week", "Nincs egyhetes csapatesemény-ajánlat", "Niente proposte di eventi di squadra di una settimana",
            "1週間のチームイベントの提案なし", "Апталық команда іс-шараларының ұсыныстарысыз", "1주일 팀 행사 제안 받지 않기", "Fără oferte de evenimente de echipă de o săptămână", "Bez ponúk týždenných tímových podujatí");
        public static readonly L10n QuietEventsHint = M("A week without training that costs money; nobody will ask", "Тиждень без тренувань, ще й за гроші; питати не будуть", "Неделя без тренировок, да ещё за деньги; спрашивать не будут",
            "Une semaine sans entraînement, et payante ; personne ne demandera", "Eine Woche ohne Training, die Geld kostet; es wird nicht mehr gefragt", "Una semana sin entrenar que cuesta dinero; nadie lo preguntará", "Tydzień bez treningów, do tego płatny; nikt nie zapyta",
            "Uma semana sem treino que custa dinheiro; ninguém vai perguntar", "一周不训练还要花钱；不会再询问", "En vecka utan träning som kostar pengar; ingen frågar längre", "Para tutan antrenmansız bir hafta; artık sorulmaz",
            "Tjedan bez treninga koji košta novca; nitko neće pitati", "Een week zonder training die geld kost; er wordt niet meer gevraagd", "Egy hét edzés nélkül, ami pénzbe kerül; senki nem kérdez", "Una settimana senza allenamenti che costa soldi; nessuno lo chiederà",
            "練習なしの1週間で費用もかかる。今後は聞かれない", "Ақылы әрі жаттығусыз апта; енді сұрамайды", "훈련 없는 유료 1주일, 더는 묻지 않음", "O săptămână fără antrenamente care costă bani; nimeni nu va mai întreba", "Týždeň bez tréningu, ktorý stojí peniaze; nikto sa nebude pýtať");
        public static readonly L10n QuietVacation = M("No vacation requests from players", "Без прохань гравців про відпустку", "Без просьб игроков об отпуске",
            "Pas de demandes de congés des joueurs", "Keine Urlaubsanfragen von Spielern", "Sin peticiones de vacaciones de jugadores", "Bez próśb graczy o urlop",
            "Sem pedidos de férias dos jogadores", "不再收到选手的休假申请", "Inga semesterönskemål från spelare", "Oyunculardan izin talebi yok",
            "Bez zahtjeva igrača za odmor", "Geen vakantieverzoeken van spelers", "Nincs szabadságkérés a játékosoktól", "Niente richieste di ferie dei giocatori",
            "選手からの休暇申請なし", "Ойыншылардың демалыс сұраулары жоқ", "선수 휴가 요청 받지 않기", "Fără cereri de concediu de la jucători", "Bez žiadostí hráčov o dovolenku");
        public static readonly L10n QuietVacationHint = M("Refusing costs morale; this way nobody asks", "Відмова знижує мораль, а так ніхто не просить", "Отказ снижает мораль, а так никто не просит",
            "Refuser coûte du moral ; ainsi personne ne demande", "Ablehnen kostet Moral; so fragt niemand", "Negarse baja la moral; así nadie lo pide", "Odmowa obniża morale; tak nikt nie prosi",
            "Recusar reduz a moral; assim ninguém pede", "拒绝会降士气，这样就没人申请", "Att neka sänker moralen; så frågar ingen", "Reddetmek morali düşürür; böylece kimse istemez",
            "Odbijanje smanjuje moral; ovako nitko ne traži", "Weigeren kost moraal; zo vraagt niemand het", "Az elutasítás rontja a morált; így senki sem kér", "Rifiutare abbassa il morale; così nessuno lo chiede",
            "断ると士気が下がる。これなら誰も頼まない", "Бас тарту моральді түсіреді; осылай ешкім сұрамайды", "거절하면 사기가 떨어지니 아예 요청이 없음", "Refuzul scade moralul; așa nu cere nimeni", "Odmietnutie znižuje morálku; takto nikto nežiada");

        static readonly Dictionary<string, string[]> Names = new()
        {
            // All, Tournaments, Transfers, News, Sponsors, Finance, Staff, Other, "Category"
            ["en"] = new[] { "All mail", "Tournaments", "Transfers", "News", "Sponsors", "Finance", "Staff", "Other", "Category" },
            ["uk"] = new[] { "Уся пошта", "Турніри", "Трансфери", "Новини", "Спонсори", "Фінанси", "Штат", "Інше", "Категорія" },
            ["ru"] = new[] { "Вся почта", "Турниры", "Трансферы", "Новости", "Спонсоры", "Финансы", "Штат", "Другое", "Категория" },
            ["fr"] = new[] { "Tout le courrier", "Tournois", "Transferts", "Actus", "Sponsors", "Finances", "Staff", "Autres", "Catégorie" },
            ["de"] = new[] { "Alle Post", "Turniere", "Transfers", "News", "Sponsoren", "Finanzen", "Personal", "Sonstiges", "Kategorie" },
            ["es"] = new[] { "Todo el correo", "Torneos", "Fichajes", "Noticias", "Patrocinadores", "Finanzas", "Personal", "Otros", "Categoría" },
            ["pl"] = new[] { "Cała poczta", "Turnieje", "Transfery", "Newsy", "Sponsorzy", "Finanse", "Sztab", "Inne", "Kategoria" },
            ["pt"] = new[] { "Todo o correio", "Torneios", "Transferências", "Notícias", "Patrocinadores", "Finanças", "Equipe", "Outros", "Categoria" },
            ["zh"] = new[] { "全部邮件", "赛事", "转会", "新闻", "赞助", "财务", "员工", "其他", "分类" },
            ["sv"] = new[] { "All post", "Turneringar", "Övergångar", "Nyheter", "Sponsorer", "Ekonomi", "Personal", "Övrigt", "Kategori" },
            ["tr"] = new[] { "Tüm posta", "Turnuvalar", "Transferler", "Haberler", "Sponsorlar", "Finans", "Personel", "Diğer", "Kategori" },
            ["hr"] = new[] { "Sva pošta", "Turniri", "Transferi", "Vijesti", "Sponzori", "Financije", "Osoblje", "Ostalo", "Kategorija" },
            ["nl"] = new[] { "Alle post", "Toernooien", "Transfers", "Nieuws", "Sponsors", "Financiën", "Staf", "Overig", "Categorie" },
            ["hu"] = new[] { "Minden levél", "Tornák", "Átigazolások", "Hírek", "Szponzorok", "Pénzügy", "Stáb", "Egyéb", "Kategória" },
            ["it"] = new[] { "Tutta la posta", "Tornei", "Trasferimenti", "Notizie", "Sponsor", "Finanze", "Staff", "Altro", "Categoria" },
            ["ja"] = new[] { "すべて", "大会", "移籍", "ニュース", "スポンサー", "財務", "スタッフ", "その他", "カテゴリ" },
            ["kk"] = new[] { "Барлық пошта", "Турнирлер", "Трансферлер", "Жаңалықтар", "Демеушілер", "Қаржы", "Штат", "Басқа", "Санат" },
            ["ko"] = new[] { "전체 메일", "대회", "이적", "뉴스", "스폰서", "재정", "스태프", "기타", "카테고리" },
            ["ro"] = new[] { "Toată poșta", "Turnee", "Transferuri", "Știri", "Sponsori", "Finanțe", "Staff", "Altele", "Categorie" },
            ["sk"] = new[] { "Všetka pošta", "Turnaje", "Prestupy", "Správy", "Sponzori", "Financie", "Personál", "Ostatné", "Kategória" },
        };
        static string[] N => Names.TryGetValue(Hub.Lang, out var v) ? v : Names["en"];
        public static string Name(Cat c) => N[(int)c];
        public static string AllMail() => N[0];
        static readonly Dictionary<string, string> UnreadName = new()
        {
            ["en"] = "Unread", ["uk"] = "Непрочитані", ["ru"] = "Непрочитанные", ["fr"] = "Non lus", ["de"] = "Ungelesen", ["es"] = "No leídos",
            ["pl"] = "Nieprzeczytane", ["pt"] = "Não lidos", ["zh"] = "未读", ["sv"] = "Olästa", ["tr"] = "Okunmamış", ["hr"] = "Nepročitano", ["nl"] = "Ongelezen",
            ["hu"] = "Olvasatlan", ["it"] = "Da leggere", ["ja"] = "未読", ["kk"] = "Оқылмағандар", ["ko"] = "읽지 않음", ["ro"] = "Necitite", ["sk"] = "Neprečítané",
        };
        public static string Title(Cat c) => c == Cat.Unread ? (UnreadName.TryGetValue(Hub.Lang, out var v) ? v : "Unread") : c == Cat.All ? AllMail() : Name(c);
        public static string Category() => N[8];
    }
}
