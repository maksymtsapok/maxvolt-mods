"""One-off: add the 9 extra in-game languages (hr nl hu it ja kk ko ro sk) to the hub and Auto Sponsors.
usage: python -I add_langs.py <EM26Assistant dir>"""
import json, re, sys
from pathlib import Path

root = Path(sys.argv[1])
NEW = ["hr", "nl", "hu", "it", "ja", "kk", "ko", "ro", "sk"]


def q(s):
    return '"' + s.replace("\\", "\\\\").replace('"', '\\"') + '"'


# ---------------- hub: language mapping ----------------
hub = root / "MaxVolt" / "Hub" / "Hub.cs"
s = hub.read_text(encoding="utf8")
if '"hr"' not in s:
    s = s.replace('public static readonly string[] Languages = { "en", "uk", "ru", "fr", "de", "es", "pl", "pt", "zh", "sv", "tr" };',
                  'public static readonly string[] Languages = { "en", "uk", "ru", "fr", "de", "es", "pl", "pt", "zh", "sv", "tr", '
                  '"hr", "nl", "hu", "it", "ja", "kk", "ko", "ro", "sk" };')
    s = s.replace('            if (c.StartsWith("tr")) return "tr";\n',
                  '            if (c.StartsWith("tr")) return "tr";\n'
                  '            if (c.StartsWith("hr")) return "hr";\n'
                  '            if (c.StartsWith("nl")) return "nl";\n'
                  '            if (c.StartsWith("hu")) return "hu";\n'
                  '            if (c.StartsWith("it")) return "it";\n'
                  '            if (c.StartsWith("ja") || c.StartsWith("jp")) return "ja";\n'
                  '            if (c.StartsWith("kk") || c.StartsWith("kz")) return "kk";\n'
                  '            if (c.StartsWith("ko") || c.StartsWith("kr")) return "ko";\n'
                  '            if (c.StartsWith("ro")) return "ro";\n'
                  '            if (c.StartsWith("sk")) return "sk";\n')
    hub.write_text(s, encoding="utf8")

# ---------------- hub: panel text ----------------
HUB = {
    "hr": ["Uklj.", "Isklj.", "Mod je uključen", "Podrži autora", "Još nema MaxVolt modova. Pretplati se na njih u Steam Workshopu i ponovno pokreni igru.", "Učitavanje nije uspjelo", "Postavke"],
    "nl": ["Aan", "Uit", "Mod staat aan", "Steun de maker", "Nog geen MaxVolt-mods. Abonneer je erop in de Steam Workshop en start het spel opnieuw.", "Laden mislukt", "Instellingen"],
    "hu": ["Be", "Ki", "A mod be van kapcsolva", "Támogasd a készítőt", "Még nincs MaxVolt mod. Iratkozz fel rájuk a Steam Műhelyben, majd indítsd újra a játékot.", "Betöltés sikertelen", "Beállítások"],
    "it": ["On", "Off", "Mod attiva", "Sostieni l'autore", "Ancora nessuna mod MaxVolt. Iscriviti nel Workshop di Steam e riavvia il gioco.", "Caricamento non riuscito", "Impostazioni"],
    "ja": ["オン", "オフ", "MOD有効", "作者を支援", "MaxVoltのMODはまだありません。Steamワークショップで購読してゲームを再起動してください。", "読み込みに失敗しました", "設定"],
    "kk": ["Қосулы", "Өшірулі", "Мод қосулы", "Авторды қолдау", "MaxVolt модтары әзірге жоқ. Steam шеберханасында жазылып, ойынды қайта іске қосыңыз.", "Жүктеу сәтсіз аяқталды", "Баптаулар"],
    "ko": ["켜기", "끄기", "모드 켜짐", "제작자 후원", "아직 MaxVolt 모드가 없습니다. Steam 창작마당에서 구독한 뒤 게임을 다시 시작하세요.", "불러오기 실패", "설정"],
    "ro": ["Pornit", "Oprit", "Modul este pornit", "Susține autorul", "Încă nu ai moduri MaxVolt. Abonează-te la ele în Steam Workshop și repornește jocul.", "Încărcare eșuată", "Setări"],
    "sk": ["Zap.", "Vyp.", "Mód je zapnutý", "Podporiť autora", "Zatiaľ žiadne módy MaxVolt. Prihlás sa na ich odber v Steam Workshope a reštartuj hru.", "Načítanie zlyhalo", "Nastavenia"],
}
ht = root / "MaxVolt" / "Hub" / "HubText.cs"
s = ht.read_text(encoding="utf8")
if '["hr"]' not in s:
    lines = "".join(f'            ["{k}"] = new[] {{ {", ".join(q(x) for x in v)} }},\n' for k, v in HUB.items())
    anchor = s.index("        };\n\n        static string G(")
    s = s[:anchor] + lines + s[anchor:]
    ht.write_text(s, encoding="utf8")

# ---------------- Auto Sponsors: notifications ----------------
NOTE = {
    "hr": {"status": "Sponzori {0}/{1}: plaća {2}, čeka se {3}", "status2": "Najviša dostupna razina: {0} (ocjena {1})",
           "em": "Šansa za pristanak: {3}% ({1} {2})", "noem": "{0}: nema ga. Pristanak samo u {1}%",
           "offer": "Ponuda za {0} ({1}): zadaci za ${3}k, {4}%", "signed": "Ugovor potpisan: {0} ({1}, {2})",
           "refused": "Odbijeno: {0}. Idemo na sljedećeg", "claimed": "{0}: +{1}", "device": "oprema za bootcamp",
           "rotate": "{0}: zadaci gotovi. Uzimamo novog", "equipped": "Postavljeno: {0} ({1} → {2})", "nocareer": "Učitaj karijeru"},
    "nl": {"status": "Sponsors {0}/{1}: {2} betalen, {3} wachten", "status2": "Hoogste haalbare tier: {0} (rating {1})",
           "em": "Kans op een ja: {3}% ({1} {2})", "noem": "Geen {0}: maar {1}% zegt ja",
           "offer": "Aanbod aan {0} ({1}): quests voor ${3}k, {4}%", "signed": "{0} heeft getekend ({1}, {2})",
           "refused": "{0} zei nee. Op naar de volgende", "claimed": "{0}: +{1}", "device": "apparaat voor de bootcamp",
           "rotate": "{0} is uitgeput. Er komt een nieuwe", "equipped": "Geïnstalleerd: {0} ({1} → {2})", "nocareer": "Laad eerst een carrière"},
    "hu": {"status": "Szponzorok {0}/{1}: fizet {2}, válaszra vár {3}", "status2": "Elérhető legmagasabb szint: {0} (értékelés {1})",
           "em": "Igen esélye: {3}% ({1} {2})", "noem": "Nincs {0}: csak {1}% mond igent",
           "offer": "Ajánlat: {0} ({1}), ${3}k küldetésjutalom, {4}%", "signed": "Szerződés aláírva: {0} ({1}, {2})",
           "refused": "{0} nemet mondott. Jöhet a következő", "claimed": "{0}: +{1}", "device": "eszköz a bootcampbe",
           "rotate": "{0} kimerült. Jön egy új", "equipped": "Felszerelve: {0} ({1} → {2})", "nocareer": "Előbb tölts be egy karriert"},
    "it": {"status": "Sponsor {0}/{1}: {2} pagano, {3} in attesa", "status2": "Livello più alto raggiungibile: {0} (valutazione {1})",
           "em": "Probabilità di un sì: {3}% ({1} {2})", "noem": "Nessun {0}: solo il {1}% dice sì",
           "offer": "Offerta a {0} ({1}): missioni per ${3}k, {4}%", "signed": "{0} ha firmato ({1}, {2})",
           "refused": "{0} ha rifiutato. Avanti il prossimo", "claimed": "{0}: +{1}", "device": "dispositivo per il bootcamp",
           "rotate": "{0} non ha più nulla da dare. Ne firmiamo uno nuovo", "equipped": "Installato: {0} ({1} → {2})", "nocareer": "Carica una carriera"},
    "ja": {"status": "スポンサー {0}/{1}：支払い中 {2}、返答待ち {3}", "status2": "契約可能な最高ランク：{0}（評価 {1}）",
           "em": "承諾率：{3}%（{1} {2}）", "noem": "{0}がいないため承諾率は{1}%のみ",
           "offer": "{0}にオファー（{1}）：クエスト報酬 ${3}k、{4}%", "signed": "{0}と契約（{1}、{2}）",
           "refused": "{0}に断られた。次へ", "claimed": "{0}：+{1}", "device": "ブートキャンプ用機材",
           "rotate": "{0}のクエスト完了。新しいスポンサーと契約", "equipped": "装備：{0}（{1} → {2}）", "nocareer": "キャリアを読み込んでください"},
    "kk": {"status": "Демеушілер {0}/{1}: төлейтіні {2}, жауап күтілуде {3}", "status2": "Қолжетімді ең жоғары деңгей: {0} (рейтинг {1})",
           "em": "Келісу ықтималдығы: {3}% ({1} {2})", "noem": "{0} жоқ: тек {1}% келіседі",
           "offer": "Ұсыныс: {0} ({1}), тапсырмалар ${3}k, {4}%", "signed": "Келісімшарт жасалды: {0} ({1}, {2})",
           "refused": "{0} бас тартты. Келесісіне жазамыз", "claimed": "{0}: +{1}", "device": "буткемпке құрылғы",
           "rotate": "{0}: тапсырмалар бітті. Жаңасын аламыз", "equipped": "Орнатылды: {0} ({1} → {2})", "nocareer": "Мансапты жүктеңіз"},
    "ko": {"status": "스폰서 {0}/{1}: 지급 중 {2}, 답변 대기 {3}", "status2": "계약 가능한 최고 등급: {0} (평점 {1})",
           "em": "수락 확률: {3}% ({1} {2})", "noem": "{0} 없음: 수락 확률 {1}%뿐",
           "offer": "{0}에 제안 ({1}): 퀘스트 보상 ${3}k, {4}%", "signed": "{0} 계약 완료 ({1}, {2})",
           "refused": "{0} 거절. 다음 스폰서로", "claimed": "{0}: +{1}", "device": "부트캠프 장비",
           "rotate": "{0} 퀘스트 완료. 새 스폰서와 계약", "equipped": "장착: {0} ({1} → {2})", "nocareer": "커리어를 먼저 불러오세요"},
    "ro": {"status": "Sponsori {0}/{1}: plătesc {2}, în așteptare {3}", "status2": "Cel mai înalt nivel posibil: {0} (rating {1})",
           "em": "Șansa unui da: {3}% ({1} {2})", "noem": "Fără {0}: doar {1}% spun da",
           "offer": "Ofertă pentru {0} ({1}): misiuni de ${3}k, {4}%", "signed": "Contract semnat: {0} ({1}, {2})",
           "refused": "{0} a refuzat. Trecem la următorul", "claimed": "{0}: +{1}", "device": "dispozitiv pentru bootcamp",
           "rotate": "{0} s-a epuizat. Semnăm cu unul nou", "equipped": "Echipat: {0} ({1} → {2})", "nocareer": "Încarcă o carieră"},
    "sk": {"status": "Sponzori {0}/{1}: platí {2}, čaká {3}", "status2": "Najvyššia dostupná úroveň: {0} (hodnotenie {1})",
           "em": "Šanca na súhlas: {3}% ({1} {2})", "noem": "{0}: chýba. Súhlas len v {1}%",
           "offer": "Ponuka pre {0} ({1}): úlohy za ${3}k, {4}%", "signed": "Zmluva podpísaná: {0} ({1}, {2})",
           "refused": "Odmietnuté: {0}. Ideme ďalej", "claimed": "{0}: +{1}", "device": "zariadenie do bootcampu",
           "rotate": "{0}: úlohy hotové. Berieme nového", "equipped": "Nasadené: {0} ({1} → {2})", "nocareer": "Načítaj kariéru"},
}
loc = root / "AutoSponsors" / "Loc.cs"
s = loc.read_text(encoding="utf8")
if '["hr"] = new()' not in s:
    blocks = ""
    for k, d in NOTE.items():
        blocks += f'            ["{k}"] = new()\n            {{\n'
        for key, val in d.items():
            blocks += f'                ["{key}"] = {q(val)},\n'
        blocks += "            },\n"
    anchor = s.index("        };\n\n        static string _lang;")
    s = s[:anchor] + blocks + s[anchor:]
    loc.write_text(s, encoding="utf8")

# ---------------- Auto Sponsors: settings labels (6 L10n blocks, in file order) ----------------
LABELS = [
    {"hr": "Uzmi nižu razinu ako na najvišoj nema nikoga", "nl": "Lagere tier nemen als de hoogste leeg is", "hu": "Alacsonyabb szint, ha a legfelsőn nincs senki",
     "it": "Scendi di livello se il più alto è vuoto", "ja": "最上位に空きがなければ一つ下のランクを選ぶ", "kk": "Жоғарғы деңгейде ешкім болмаса, төменгісін алу",
     "ko": "최상위 등급이 비어 있으면 한 단계 아래로", "ro": "Coboară un nivel dacă cel mai înalt e gol", "sk": "Vziať nižšiu úroveň, ak na najvyššej nikto nie je"},
    {"hr": "Preuzimaj nagrade za zadatke", "nl": "Questbeloningen ophalen", "hu": "Küldetésjutalmak begyűjtése", "it": "Riscuoti le ricompense delle missioni",
     "ja": "クエスト報酬を受け取る", "kk": "Тапсырма сыйақыларын алу", "ko": "퀘스트 보상 받기", "ro": "Încasează recompensele misiunilor", "sk": "Vyberať odmeny za úlohy"},
    {"hr": "Postavljaj bolju opremu od sponzora", "nl": "Betere apparatuur van sponsors installeren", "hu": "Jobb szponzori eszközök felszerelése",
     "it": "Monta i dispositivi migliori degli sponsor", "ja": "スポンサーからのより良い機材を装備", "kk": "Демеушілердің жақсырақ құрылғыларын орнату",
     "ko": "스폰서의 더 좋은 장비 장착", "ro": "Echipează dispozitivele mai bune de la sponsori", "sk": "Nasadzovať lepšie zariadenia od sponzorov"},
    {"hr": "Igra ih samo stavlja u inventar", "nl": "Het spel legt ze alleen in de inventaris", "hu": "A játék csak a raktárba teszi őket",
     "it": "Il gioco li mette solo nell'inventario", "ja": "ゲームはインベントリに入れるだけ", "kk": "Ойын оларды тек қоймаға салады",
     "ko": "게임은 인벤토리에 넣기만 함", "ro": "Jocul doar le pune în inventar", "sk": "Hra ich len vloží do inventára"},
    {"hr": "Puni autopilot: mijenjaj iscrpljene sponzore", "nl": "Volledige autopilot: uitgeputte sponsors wisselen", "hu": "Teljes robotpilóta: a kimerült szponzorok cseréje",
     "it": "Pilota automatico: sostituisci gli sponsor esauriti", "ja": "完全自動：使い切ったスポンサーを入れ替える", "kk": "Толық автопилот: тапсырмасы біткен демеушілерді ауыстыру",
     "ko": "완전 자동: 다 쓴 스폰서 교체", "ro": "Pilot automat complet: schimbă sponsorii epuizați", "sk": "Úplný autopilot: vymieňať vyčerpaných sponzorov"},
    {"hr": "Novi zadaci, nove nagrade. Više novca nego što igra predviđa", "nl": "Nieuwe quests, nieuwe beloningen. Meer geld dan bedoeld",
     "hu": "Új küldetések, új jutalmak. Több pénz, mint amennyit a játék szán", "it": "Nuove missioni, nuove ricompense. Più soldi del previsto",
     "ja": "新しいクエストと報酬。本来より多くの資金", "kk": "Жаңа тапсырмалар, жаңа сыйақылар. Ойында көзделгеннен көп ақша",
     "ko": "새 퀘스트, 새 보상. 원래 의도보다 많은 돈", "ro": "Misiuni noi, recompense noi. Mai mulți bani decât e prevăzut",
     "sk": "Nové úlohy, nové odmeny. Viac peňazí, než hra počíta"},
]
pl = root / "AutoSponsors" / "Plugin.cs"
s = pl.read_text(encoding="utf8")
if '["hr"]' not in s:
    starts = [m.end() for m in re.finditer(r"new L10n\s*\{", s)]
    assert len(starts) == 6, len(starts)
    out, pos = [], 0
    for i, st in enumerate(starts):
        end = s.index("}", st)  # closing brace of this initializer
        add = "    " + " ".join(f'["{k}"] = {q(v)},' for k, v in LABELS[i].items()) + "\n            "
        out.append(s[pos:end] + add)
        pos = end
    out.append(s[pos:])
    pl.write_text("".join(out), encoding="utf8")

# ---------------- Auto Sponsors: manifest description ----------------
DESC = {
    "hr": "Sam potpisuje najbolje sponzore koje ekipa stvarno može dobiti, preuzima nagrade za zadatke i postavlja bolju opremu. Svaki dan.",
    "nl": "Tekent elke speldag de beste sponsors die het team echt kan krijgen, haalt questbeloningen op en installeert betere apparatuur.",
    "hu": "Minden játéknapon leszerződik a legjobb elérhető szponzorokkal, begyűjti a jutalmakat és felszereli a jobb eszközöket.",
    "it": "Ogni giorno firma i migliori sponsor alla portata della squadra, riscuote le ricompense e monta i dispositivi migliori.",
    "ja": "チームが実際に獲得できる最良のスポンサーと毎日自動で契約し、クエスト報酬を受け取り、より良い機材を装備します。",
    "kk": "Күн сайын команда шынымен ала алатын ең жақсы демеушілермен келісімшарт жасайды, сыйақыларды алады және жақсырақ құрылғыларды орнатады.",
    "ko": "팀이 실제로 얻을 수 있는 최고의 스폰서와 매일 자동으로 계약하고, 퀘스트 보상을 받고, 더 좋은 장비를 장착합니다.",
    "ro": "În fiecare zi semnează cu cei mai buni sponsori la care echipa are acces, încasează recompensele și echipează dispozitive mai bune.",
    "sk": "Každý deň podpíše najlepších sponzorov, akých tím reálne môže získať, vyberie odmeny za úlohy a nasadí lepšie zariadenia.",
}
mf = root / "AutoSponsors" / "maxvolt.json"
m = json.loads(mf.read_text(encoding="utf8"))
for k in NEW:
    m["name"][k] = "Auto Sponsors"
    m["description"][k] = DESC[k]
mf.write_text(json.dumps(m, ensure_ascii=False, indent=2) + "\n", encoding="utf8")
print("done")
