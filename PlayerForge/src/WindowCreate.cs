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
        // ---------- CREATE TAB ----------
        static void RenderCreate()
        {
            FormFields(_draft, _createPhoto, Loc.Get(Loc.NoPhoto));

            PlaceRow(() => _place, v => _place = v);
            var go = RowRaw("Go");
            var create = Ui.Button(go.transform, Loc.Get(Loc.CreateBtn), Ui.On, 20, OnCreate);
            Ui.Place(create.go, new Vector2(0.25f, 0.05f), new Vector2(0.75f, 0.95f), Vector2.zero, Vector2.zero);
        }

        static void OnCreate()
        {
            if (_busy) return;
            var c = _draft;
            if (string.IsNullOrWhiteSpace(c.Nick)) { Module.Toast(Loc.Get(Loc.NeedNick)); return; }
            if (_createPhoto.Busy) { Module.Toast(Loc.Get(Loc.Wait)); return; }
            var twin = Forge.FindTwin(c);
            if (twin != null) { Module.Toast(string.Format(Loc.Get(Loc.Twin), c.Nick)); return; }
            try
            {
                Forge.Create(c, _place, _createPhoto.Photo);
                Module.Toast(string.Format(Loc.Get(Loc.Created), c.Nick));
                _draft = NewDraft(); _createPhoto.Reset();
                _tab = Tab.Mine; Render();
            }
            catch (Exception e) { Forge.L.LogError(e); Module.Toast(e.GetBaseException().Message); }
        }
    }
}
