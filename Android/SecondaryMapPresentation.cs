using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using Android.App;
using Android.Content;
using Android.Graphics;
using Android.Hardware.Display;
using Android.OS;
using Android.Views;
using Android.Widget;
using RecompOne.Runtime.Memory;
using Sotn;
using WidgetButton = global::Android.Widget.Button;

namespace RecompOne.SoTN.Android
{
    /// <summary>
    /// Manages an optional secondary-display Presentation showing the live
    /// Castlevania: Symphony of the Night companion panel (Map, Equipment, Relics)
    /// on dual-screen Android devices.
    /// </summary>
    public sealed class SecondaryMapManager : Java.Lang.Object, DisplayManager.IDisplayListener
    {
        private readonly Activity _activity;
        private DisplayManager? _dm;
        private SecondaryMapPresentation? _presentation;
        private bool _started;

        public SecondaryMapManager(Activity activity)
        {
            _activity = activity;
        }

        public void Start()
        {
            if (_started) return;
            _started = true;
            _dm = _activity.GetSystemService(Context.DisplayService) as DisplayManager;
            _dm?.RegisterDisplayListener(this, new Handler(Looper.MainLooper!));
            Refresh();
        }

        public void Stop()
        {
            _started = false;
            DismissPresentation();
            if (_dm != null)
            {
                try { _dm.UnregisterDisplayListener(this); } catch { }
                _dm = null;
            }
        }

        public void Refresh()
        {
            _activity.RunOnUiThread(() =>
            {
                if (!_started || !AndroidSettings.DualScreenMap)
                {
                    DismissPresentation();
                    return;
                }

                var secondary = FindSecondaryDisplay();
                if (secondary == null)
                {
                    DismissPresentation();
                    return;
                }

                if (_presentation != null && _presentation.Display?.DisplayId == secondary.DisplayId && _presentation.IsShowing)
                {
                    return;
                }

                DismissPresentation();
                try
                {
                    _presentation = new SecondaryMapPresentation(_activity, secondary);
                    _presentation.Show();
                    Console.WriteLine($"[Android] SecondaryMapPresentation shown on display {secondary.DisplayId} ({secondary.Name}).");
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"[Android] Failed to show SecondaryMapPresentation: {ex.Message}");
                    _presentation = null;
                }
            });
        }

        private Display? FindSecondaryDisplay()
        {
            if (_dm == null) return null;
            var displays = _dm.GetDisplays(DisplayManager.DisplayCategoryPresentation);
            if (displays != null)
            {
                foreach (var d in displays)
                {
                    if (d != null && d.DisplayId != Display.DefaultDisplay && d.IsValid)
                        return d;
                }
            }
            var all = _dm.GetDisplays();
            if (all != null)
            {
                foreach (var d in all)
                {
                    if (d != null && d.DisplayId != Display.DefaultDisplay && d.IsValid)
                        return d;
                }
            }
            return null;
        }

        private void DismissPresentation()
        {
            if (_presentation != null)
            {
                try { _presentation.Dismiss(); } catch { }
                _presentation = null;
            }
        }

        public void OnDisplayAdded(int displayId) => Refresh();
        public void OnDisplayChanged(int displayId) => Refresh();
        public void OnDisplayRemoved(int displayId) => Refresh();
    }

    internal sealed class SecondaryMapPresentation : Presentation
    {
        private enum Tab { Map = 0, Equipment = 1, Relics = 2 }

        private Tab _activeTab = Tab.Map;
        private CastleMapView? _mapView;
        private ScrollView? _infoScroll;
        private TextView? _infoText;
        private TextView? _titleView;
        private TextView? _coordsView;
        private WidgetButton? _tabMapBtn;
        private WidgetButton? _tabEquipBtn;
        private WidgetButton? _tabRelicsBtn;
        private Handler? _handler;
        private Java.Lang.Runnable? _tick;

        public SecondaryMapPresentation(Context outerContext, Display display)
            : base(outerContext, display)
        {
        }

        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            var root = new LinearLayout(Context!) { Orientation = Orientation.Vertical };
            root.SetBackgroundColor(MenuSheet.Ink);

            // Header
            var header = new LinearLayout(Context!) { Orientation = Orientation.Horizontal };
            header.SetGravity(GravityFlags.CenterVertical);
            header.SetPadding(24, 14, 24, 10);

            _titleView = new TextView(Context!)
            {
                Text = "DRACULA'S CASTLE",
                TextSize = 15f,
                LetterSpacing = 0.14f
            };
            _titleView.SetTextColor(MenuSheet.Gold);
            _titleView.SetTypeface(Typeface.Serif, TypefaceStyle.Bold);
            header.AddView(_titleView, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1f));

            _coordsView = new TextView(Context!)
            {
                Text = "WAITING FOR GAME",
                TextSize = 12f
            };
            _coordsView.SetTextColor(MenuSheet.Mist);
            header.AddView(_coordsView);
            root.AddView(header, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent));

            // Tab bar (MAP | EQUIPMENT | RELICS)
            var tabs = new LinearLayout(Context!) { Orientation = Orientation.Horizontal };
            tabs.SetPadding(16, 4, 16, 8);
            _tabMapBtn = MakeTabButton(AndroidStrings.T("Map"), () => SelectTab(Tab.Map));
            _tabEquipBtn = MakeTabButton(AndroidStrings.T("Equipment"), () => SelectTab(Tab.Equipment));
            _tabRelicsBtn = MakeTabButton(AndroidStrings.T("Relics"), () => SelectTab(Tab.Relics));
            tabs.AddView(_tabMapBtn, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1f));
            tabs.AddView(_tabEquipBtn, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1f));
            tabs.AddView(_tabRelicsBtn, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1f));
            root.AddView(tabs, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent));

            var rule = new View(Context!);
            rule.SetBackgroundColor(MenuSheet.GoldDim);
            root.AddView(rule, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, 2));

            // Content host
            var body = new FrameLayout(Context!);
            _mapView = new CastleMapView(Context!);
            body.AddView(_mapView, new FrameLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.MatchParent));

            _infoScroll = new ScrollView(Context!) { Visibility = ViewStates.Gone };
            _infoText = new TextView(Context!) { TextSize = 14f };
            _infoText.SetTextColor(MenuSheet.Parchment);
            _infoText.SetPadding(28, 20, 28, 20);
            _infoScroll.AddView(_infoText);
            body.AddView(_infoScroll, new FrameLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.MatchParent));

            root.AddView(body, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, 0, 1f));
            SetContentView(root);
            UpdateTabStyles();

            _handler = new Handler(Looper.MainLooper!);
            _tick = new Java.Lang.Runnable(() =>
            {
                if (!IsShowing) return;
                RefreshAll();
                _handler?.PostDelayed(_tick!, 120);
            });
            _handler.Post(_tick);
        }

        private WidgetButton MakeTabButton(string label, Action onClick)
        {
            var b = new WidgetButton(Context!) { Text = label.ToUpperInvariant(), TextSize = 12f };
            b.SetAllCaps(true);
            b.Click += (_, _) => onClick();
            return b;
        }

        private void SelectTab(Tab tab)
        {
            _activeTab = tab;
            if (_mapView != null) _mapView.Visibility = tab == Tab.Map ? ViewStates.Visible : ViewStates.Gone;
            if (_infoScroll != null) _infoScroll.Visibility = tab != Tab.Map ? ViewStates.Visible : ViewStates.Gone;
            UpdateTabStyles();
            RefreshAll();
        }

        private void UpdateTabStyles()
        {
            StyleTab(_tabMapBtn, _activeTab == Tab.Map);
            StyleTab(_tabEquipBtn, _activeTab == Tab.Equipment);
            StyleTab(_tabRelicsBtn, _activeTab == Tab.Relics);
        }

        private static void StyleTab(WidgetButton? b, bool active)
        {
            if (b == null) return;
            b.SetBackgroundColor(active ? MenuSheet.Slate : MenuSheet.Ink);
            b.SetTextColor(active ? MenuSheet.Gold : MenuSheet.Mist);
        }

        private void RefreshAll()
        {
            _mapView?.PollAndInvalidate(_titleView, _coordsView);
            if (_activeTab == Tab.Equipment && _infoText != null)
            {
                _infoText.Text = BuildEquipmentText();
            }
            else if (_activeTab == Tab.Relics && _infoText != null)
            {
                _infoText.Text = BuildRelicsText();
            }
        }

        private static string FormatEnum<T>(int id) where T : struct, Enum =>
            Enum.IsDefined(typeof(T), id)
                ? Regex.Replace(((T)Enum.ToObject(typeof(T), id)).ToString(), "(?<=[a-z0-9])(?=[A-Z])", " ")
                : $"#{id}";

        private static string BuildEquipmentText()
        {
            try
            {
                if (RecompOne.Runtime.Runtime.Mem == null || !Game.InGame || Game.IsLoading)
                    return "Waiting for gameplay...";
                if (Game.Character != PlayableCharacter.Alucard || Game.InPrologue())
                    return "Equipment is available when playing as Alucard.";

                string[] slots = ["Right Hand", "Left Hand", "Head", "Armor", "Cloak", "Accessory 1", "Accessory 2"];
                var lines = new List<string>
                {
                    $"Lv {Player.Level}  |  HP {Player.Hp}/{Player.HpMax}  |  MP {Player.Mp}/{Player.MpMax}  |  Gold {Player.Gold}",
                    ""
                };
                for (int i = 0; i < slots.Length; i++)
                {
                    int id = (int)Inventory.GetWornEquipment(i);
                    string name = i < 2 ? FormatEnum<HandItem>(id) : FormatEnum<BodyItem>(id);
                    lines.Add($"{slots[i]}:  {name}");
                }
                return string.Join("\n", lines);
            }
            catch
            {
                return "Waiting for gameplay...";
            }
        }

        private static string BuildRelicsText()
        {
            try
            {
                if (RecompOne.Runtime.Runtime.Mem == null || !Game.InGame || Game.IsLoading)
                    return "Waiting for gameplay...";
                if (Game.Character != PlayableCharacter.Alucard || Game.InPrologue())
                    return "Relics are available when playing as Alucard.";

                var lines = new List<string>();
                for (int id = 0; id < Inventory.RelicCount; id++)
                {
                    if (id is 23 or 24) continue;
                    byte val = Inventory.GetRelic(id);
                    if ((val & 1) == 0) continue;
                    bool on = Inventory.IsRelicActive(id);
                    lines.Add($"{(on ? "[ON] " : "[OFF]")} {FormatEnum<Relic>(id)}");
                }
                return lines.Count > 0 ? string.Join("\n", lines) : "No relics collected yet.";
            }
            catch
            {
                return "Waiting for gameplay...";
            }
        }

        protected override void OnStop()
        {
            if (_handler != null && _tick != null)
            {
                _handler.RemoveCallbacks(_tick);
            }
            base.OnStop();
        }
    }

    internal sealed class CastleMapView : View
    {
        private const uint ZoneAddr = 0x800974A0;
        private const uint CastleXAddr = 0x800730B0;
        private const uint CastleYAddr = 0x800730B4;
        private const uint RoomXAddr = 0x800973F0;
        private const uint RoomYAddr = 0x800973F4;
        private const uint TeleportFlagAddr = 0x80073404;
        private const uint PlayStateAddr = 0x80073060;
        private const uint MapModeAddr = 0x8003C9A4;
        private const uint Teleport2Addr = 0x80097C98;
        private const int PackedLen = 0x800;

        private readonly byte[] _packed = new byte[PackedLen];
        private readonly Paint _visitedPaint = new Paint(PaintFlags.AntiAlias) { Color = Color.ParseColor("#2050E0") };
        private readonly Paint _currentPaint = new Paint(PaintFlags.AntiAlias) { Color = Color.ParseColor("#FF30E0") };
        private readonly Paint _currentStroke = new Paint(PaintFlags.AntiAlias);
        private readonly Paint _bmpPaint = new Paint(PaintFlags.FilterBitmap);
        private readonly Rect _srcRect = new Rect();
        private readonly RectF _dstRect = new RectF();

        private Bitmap? _bmp1;
        private Bitmap? _bmp2;
        private int _curCastle = 1;
        private bool _curValid;
        private int _curX;
        private int _curY;
        private int _visitedCount;

        public CastleMapView(Context context) : base(context)
        {
            _currentStroke.SetStyle(Paint.Style.Stroke);
            _currentStroke.Color = MenuSheet.Gold;
            _currentStroke.StrokeWidth = 2.5f;
            _bmp1 = LoadEmbeddedBitmap("Castle1");
            _bmp2 = LoadEmbeddedBitmap("Castle2");
        }

        private static Bitmap? LoadEmbeddedBitmap(string name)
        {
            try
            {
                var asm = Assembly.GetExecutingAssembly();
                string suffix = ".map." + name + ".png";
                foreach (var res in asm.GetManifestResourceNames())
                {
                    if (!res.EndsWith(suffix, StringComparison.OrdinalIgnoreCase)) continue;
                    using var st = asm.GetManifestResourceStream(res);
                    if (st == null) return null;
                    return BitmapFactory.DecodeStream(st);
                }
            }
            catch { }
            return null;
        }

        private static bool IsVisited(byte[] packed, int castleIdx, int x, int y)
        {
            if (castleIdx < 0 || castleIdx > 1 || (uint)x >= 64 || (uint)y >= 64) return false;
            int index = castleIdx * 0x400 + y * 16 + (x >> 2);
            return (packed[index] & (1 << ((3 - (x & 3)) * 2))) != 0;
        }

        public void PollAndInvalidate(TextView? titleView, TextView? coordsView)
        {
            try
            {
                var m = RecompOne.Runtime.Runtime.Mem;
                if (m == null || !Game.InGame || Game.IsLoading)
                {
                    Array.Clear(_packed);
                    _curValid = false;
                    _visitedCount = 0;
                    if (titleView != null) titleView.Text = "DRACULA'S CASTLE";
                    if (coordsView != null) coordsView.Text = "WAITING FOR GAME";
                    Invalidate();
                    return;
                }

                _curValid = false;
                int zone = m.ReadU8(ZoneAddr);
                int castleX = m.ReadU8(CastleXAddr) + (m.ReadU16(RoomXAddr) / 256);
                int castleY = m.ReadU8(CastleYAddr) + (m.ReadU16(RoomYAddr) / 256);
                _curCastle = (zone & 0x20) == 0x20 ? 2 : 1;

                if (titleView != null)
                    titleView.Text = _curCastle == 2 ? "INVERTED CASTLE" : "DRACULA'S CASTLE";

                // Read the live packed CastleMap directly from PS1 RAM so New Game,
                // Game Over, and Load Save reset immediately with zero stale state.
                bool inPrologue = Game.InPrologue();
                if (inPrologue)
                {
                    Array.Clear(_packed);
                    _visitedCount = 0;
                }
                else
                {
                    int cIdx = _curCastle == 2 ? 1 : 0;
                    int count = 0;
                    for (int i = 0; i < PackedLen; i++)
                        _packed[i] = m.ReadU8(Map.CastleMapAddr + (uint)i);
                    for (int y = 0; y < 64; y++)
                        for (int x = 0; x < 64; x++)
                            if (IsVisited(_packed, cIdx, x, y)) count++;
                    _visitedCount = count;
                }

                bool validZone = !inPrologue
                                 && !(zone == 0x41 && (castleY > 41 || castleX < 2))
                                 && zone != 0x1F && zone != 0x38
                                 && m.ReadU8(TeleportFlagAddr) != 0x12;

                if (validZone)
                {
                    if (_curCastle == 2) castleY -= 7;
                    if (m.ReadU8(PlayStateAddr) == 3 &&
                        m.ReadU8(MapModeAddr) == 1 &&
                        m.ReadU8(Teleport2Addr) == 0 &&
                        castleX >= 0 && castleX < 64 && castleY >= 0 && castleY < 64)
                    {
                        _curValid = true;
                        _curX = castleX;
                        _curY = castleY;
                    }
                }

                if (coordsView != null)
                {
                    coordsView.Text = inPrologue
                        ? "PROLOGUE"
                        : (_curValid ? $"Lv {Player.Level} · X:{_curX} Y:{_curY} ({_visitedCount} rooms)" : $"Lv {Player.Level} ({_visitedCount} rooms)");
                }
                Invalidate();
            }
            catch
            {
            }
        }

        protected override void OnDraw(Canvas canvas)
        {
            base.OnDraw(canvas);
            canvas.DrawColor(MenuSheet.Ink);

            float w = Width;
            float h = Height;
            if (w <= 0 || h <= 0) return;

            const float baseW = 320f;
            const float baseH = 255f;
            float s = MathF.Min(w / baseW, h / baseH);
            float drawW = baseW * s;
            float drawH = baseH * s;
            float ox = (w - drawW) * 0.5f;
            float oy = (h - drawH) * 0.5f;
            float cell = 5f * s;

            int cIdx = _curCastle == 2 ? 1 : 0;
            for (int y = 0; y < 64; y++)
            {
                int cy = y * 5 - 15;
                if (cy < 0) continue;
                for (int x = 0; x < 64; x++)
                {
                    if (!IsVisited(_packed, cIdx, x, y)) continue;
                    float px = ox + x * 5f * s;
                    float py = oy + cy * s;
                    canvas.DrawRect(px, py, px + cell, py + cell, _visitedPaint);
                }
            }

            var bmp = _curCastle == 2 ? _bmp2 : _bmp1;
            if (bmp != null && !bmp.IsRecycled)
            {
                _srcRect.Set(0, 0, bmp.Width, bmp.Height);
                _dstRect.Set(ox, oy, ox + drawW, oy + drawH);
                canvas.DrawBitmap(bmp, _srcRect, _dstRect, _bmpPaint);
            }

            if (_curValid)
            {
                int cy = _curY * 5 - 15;
                if (cy >= 0)
                {
                    float px = ox + _curX * 5f * s;
                    float py = oy + cy * s;
                    canvas.DrawRect(px, py, px + cell, py + cell, _currentPaint);
                    canvas.DrawRect(px, py, px + cell, py + cell, _currentStroke);
                }
            }
        }
    }
}
