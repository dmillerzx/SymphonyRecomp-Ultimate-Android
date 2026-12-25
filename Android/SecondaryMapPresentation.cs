using System;
using Android.App;
using Android.Content;
using Android.Hardware.Display;
using Android.OS;
using Android.Views;

namespace RecompOne.SoTN.Android
{
    /// <summary>
    /// Manages an optional secondary-display Presentation showing the live
    /// Castlevania: Symphony of the Night companion panel (Map, Equipment, Relics)
    /// on dual-screen Android devices. Adapted from pettersdark/SymphonyRecomp-DUAL.
    /// </summary>
    public sealed class SecondaryMapManager : Java.Lang.Object, DisplayManager.IDisplayListener
    {
        private readonly Activity _activity;
        private readonly Handler _handler = new(Looper.MainLooper!);
        private DisplayManager? _dm;
        private Presentation? _presentation;
        private bool _started;

        public string Status { get; private set; } = "No second display";

        public SecondaryMapManager(Activity activity)
        {
            _activity = activity;
        }

        public void Start()
        {
            if (_started) return;
            _started = true;
            _dm = _activity.GetSystemService(Context.DisplayService) as DisplayManager;
            _dm?.RegisterDisplayListener(this, _handler);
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
                    Status = "Off";
                    return;
                }

                var secondary = FindSecondaryDisplay();
                if (secondary == null)
                {
                    DismissPresentation();
                    Status = "No compatible second display";
                    return;
                }

                if (_presentation != null && _presentation.Display?.DisplayId == secondary.DisplayId && _presentation.IsShowing)
                {
                    return;
                }

                DismissPresentation();
                try
                {
                    var p = new Presentation(_activity, secondary, global::Android.Resource.Style.ThemeMaterialNoActionBarFullscreen);
                    _presentation = p;
                    // Keep lower-screen touches from stealing gamepad/focus from the primary display.
                    p.Window?.AddFlags(WindowManagerFlags.NotFocusable);
                    p.SetContentView(new CompanionPanel(p.Context));
                    p.Show();
                    Status = $"Connected: {secondary.Name}";
                    Console.WriteLine($"[Companion] Presentation shown on display {secondary.DisplayId} ({secondary.Name}).");
                }
                catch (Exception ex)
                {
                    DismissPresentation();
                    Status = "Android cannot use this display";
                    Console.Error.WriteLine($"[Companion] Failed to show presentation: {ex.Message}");
                }
            });
        }

        private Display? FindSecondaryDisplay()
        {
            if (_dm == null) return null;
            int defaultId = Display.DefaultDisplay;
            var displays = _dm.GetDisplays(DisplayManager.DisplayCategoryPresentation);
            if (displays != null)
            {
                foreach (var d in displays)
                {
                    if (d != null && d.DisplayId != defaultId && d.IsValid)
                        return d;
                }
            }
            var all = _dm.GetDisplays();
            if (all != null)
            {
                foreach (var d in all)
                {
                    if (d != null && d.DisplayId != defaultId && d.IsValid)
                        return d;
                }
            }
            return null;
        }

        private void DismissPresentation()
        {
            var old = _presentation;
            _presentation = null;
            if (old == null) return;
            try { CompanionEquipment.CancelPending(); } catch { }
            try { old.Dismiss(); } catch { }
            try { old.Dispose(); } catch { }
        }

        public void OnDisplayAdded(int displayId) => Refresh();
        public void OnDisplayChanged(int displayId) => Refresh();
        public void OnDisplayRemoved(int displayId) => Refresh();

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Stop();
                _handler.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
