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
    internal static partial class Window
    {
        // ---------- EDIT TAB ----------
        static List<DataPlayer> FilteredPlayers()
        {
            var res = new List<DataPlayer>();
            var myTeam = GlobalValues.DataTeam;
            if (myTeam == null) return res;

            if (_editFilter == EditFilter.MyTeam)
            {
                res = Forge.TeamPlayers(myTeam);
            }
            else if (_editFilter == EditFilter.Academy)
            {
                var ac = myTeam.GetAcademyTeam();
                if (ac != null) res = Forge.TeamPlayers(ac);
            }
            else if (_editFilter == EditFilter.FreeAgents)
            {
                foreach (var p in Forge.AllPlayers())
                    if (p != null && (string.IsNullOrEmpty(p.TeamId) || p.TeamId == "0")) res.Add(p);
            }
            else if (_editFilter == EditFilter.Search)
            {
                var q = (_editSearch ?? "").Trim();
                if (q.Length > 0)
                {
                    foreach (var p in Forge.AllPlayers())
                    {
                        if (p == null) continue;
                        if ((p.Nick ?? "").Contains(q, StringComparison.OrdinalIgnoreCase) ||
                            (p.Name ?? "").Contains(q, StringComparison.OrdinalIgnoreCase) ||
                            (p.Surname ?? "").Contains(q, StringComparison.OrdinalIgnoreCase))
                            res.Add(p);
                        if (res.Count >= 50) break;
                    }
                }
            }
            return res;
        }

        static void SelectPlayerForEdit(DataPlayer p)
        {
            _editTarget = p;
            if (p != null)
            {
                _editCard = Card.FromPlayer(p);
                var reg = Registry.Players(Forge.Slot).FirstOrDefault(x => x.player?.Id == p.Id);
                if (reg.player != null && !string.IsNullOrEmpty(reg.photoUrl)) _editCard.PhotoUrl = reg.photoUrl;
                _editPlace = Place.Keep;   // editing never moves a player unless the user picks a place
                _editPhoto.Reset();
            }
            else _editCard = null;
        }

        static void RenderEdit()
        {
            // Category filter row
            var catRow = RowRaw("EditCats", 44);
            var cats = new List<(EditFilter f, string name)> { (EditFilter.MyTeam, Loc.Get(Loc.MyTeam)) };
            if (Forge.HasAcademy) cats.Add((EditFilter.Academy, Loc.Get(Loc.Academy)));
            cats.Add((EditFilter.FreeAgents, Loc.Get(Loc.FreeAgent)));
            cats.Add((EditFilter.Search, Loc.Get(Loc.Search)));

            for (int i = 0; i < cats.Count; i++)
            {
                var (f, label) = cats[i];
                var b = Ui.Button(catRow.transform, label, f == _editFilter ? Ui.Accent : Ui.CardHover, 16, () =>
                {
                    _editFilter = f;
                    var list = FilteredPlayers();
                    SelectPlayerForEdit(list.Count > 0 ? list[0] : null);
                    Render();
                });
                if (f == _editFilter) b.label.color = new Color(0.07f, 0.09f, 0.12f, 1f);
                float x0 = i / (float)cats.Count;
                float x1 = (i + 1) / (float)cats.Count;
                Ui.Place(b.go, new Vector2(x0, 0.05f), new Vector2(x1, 0.95f), new Vector2(i == 0 ? 4 : 2, 0), new Vector2(i == cats.Count - 1 ? -4 : -2, 0));
            }

            var players = FilteredPlayers();
            if (_editTarget == null && players.Count > 0) SelectPlayerForEdit(players[0]);

            // Search row if search filter active
            if (_editFilter == EditFilter.Search)
            {
                var srow = RowRaw("SearchRow", 46);
                var sinp = Input(srow.transform, Loc.Get(Loc.SearchNick), _editSearch, v =>
                {
                    if (v == _editSearch) return;
                    _editSearch = v;
                    var plist = FilteredPlayers();
                    SelectPlayerForEdit(plist.Count > 0 ? plist[0] : null);
                    Render();
                }, onEnd: true);   // search on Enter / leaving the field: re-rendering on every key dropped the focus
                Ui.Place(sinp.gameObject, new Vector2(0.02f, 0.1f), new Vector2(0.98f, 0.9f), Vector2.zero, Vector2.zero);
            }

            if (players.Count == 0)
            {
                var empty = RowRaw("Empty", 70);
                var t = Ui.Rect("T", empty.transform); Ui.Place(t, Vector2.zero, Vector2.one, new Vector2(16, 0), new Vector2(-16, 0));
                Ui.Text(t.transform, Loc.Get(Loc.NoPlayersFound), 18, TextAlignmentOptions.Center, Ui.Muted).enableWordWrapping = true;
                return;
            }

            // Player selector cycler
            int idx = Math.Max(0, players.FindIndex(p => p.Id == _editTarget?.Id));
            var selRow = Row(Loc.ChoosePlayer);
            string curName = _editTarget != null ? $"{_editTarget.Nick} ({_editTarget.Name} {_editTarget.Surname})" : "—";
            Cycler(selRow, curName,
                () => { int n = (idx - 1 + players.Count) % players.Count; SelectPlayerForEdit(players[n]); Render(); },
                () => { int n = (idx + 1) % players.Count; SelectPlayerForEdit(players[n]); Render(); },
                0.30f, 1f);

            if (_editTarget == null || _editCard == null) return;
            var c = _editCard;

            // Summary bar of selected player
            var sumRow = RowRaw("Summ", 56);
            sumRow.GetComponent<Image>().color = Ui.CardHover;
            var st = Ui.Rect("T", sumRow.transform); Ui.Place(st, Vector2.zero, Vector2.one, new Vector2(16, 0), new Vector2(-16, 0));
            string roleStr = c.MainRole == 1 ? "AWPer" : (c.SecondRole == 1 ? "Rifler · Support" : c.SecondRole == 2 ? "Rifler · Lurker" : "Rifler");
            string sumText = $"<size=20><color=#D9A33A>{Esc(c.Nick)}</color>  ({Esc(c.Name)} {Esc(c.Surname)})</size>   ·   {CountryLabel(c.Country)}   ·   {roleStr}{(c.Igl ? " · IGL" : "")}   ·   <color=#D9A33A>Ø {c.Overall():0.0}</color>";
            Ui.Text(st.transform, sumText, 17, TextAlignmentOptions.Left, Color.white).enableWordWrapping = true;

            FormFields(c, _editPhoto, _editTarget.IsCustomPhoto ? Loc.Get(Loc.PhotoReady) : Loc.Get(Loc.NoPhoto));

            if (Forge.IsFree(_editTarget)) PlaceRow(() => _editPlace, v => _editPlace = v, withKeep: true);
            else _editPlace = Place.Keep;
            var go = RowRaw("Go", 54);
            var save = Ui.Button(go.transform, Loc.Get(Loc.SaveBtn), Ui.Accent, 20, OnSaveEdit);
            save.label.color = new Color(0.07f, 0.09f, 0.12f, 1f);
            Ui.Place(save.go, new Vector2(0.10f, 0.05f), new Vector2(0.58f, 0.95f), Vector2.zero, Vector2.zero);
            var share = Ui.Button(go.transform, Loc.Get(Loc.CopyCode), Ui.CardHover, 18, () =>
            {
                GUIUtility.systemCopyBuffer = c.Share();
                Module.Toast(Loc.Get(Loc.Copied));
            });
            Ui.Place(share.go, new Vector2(0.62f, 0.05f), new Vector2(0.90f, 0.95f), Vector2.zero, Vector2.zero);
        }

        static void OnSaveEdit()
        {
            if (_busy || _editTarget == null || _editCard == null) return;
            var c = _editCard;
            if (string.IsNullOrWhiteSpace(c.Nick)) { Module.Toast(Loc.Get(Loc.NeedNick)); return; }
            if (_editPhoto.Busy) { Module.Toast(Loc.Get(Loc.Wait)); return; }
            var twin = Forge.FindTwin(c);
            if (twin != null && twin.Id != _editTarget.Id) { Module.Toast(string.Format(Loc.Get(Loc.Twin), c.Nick)); return; }
            try
            {
                Forge.ApplyEdit(_editTarget, c, _editPhoto.Photo, _editPlace);
                Module.Toast(string.Format(Loc.Get(Loc.Saved), _editTarget.Nick));
                _editPhoto.Reset();
                Render();
            }
            catch (Exception e) { Forge.L.LogError(e); Module.Toast(e.GetBaseException().Message); }
        }
    }
}
