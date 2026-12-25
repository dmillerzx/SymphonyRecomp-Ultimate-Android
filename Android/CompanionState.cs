using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Threading;
using Recompiled;
using RecompOne.Runtime.Events;
using Sotn;
using GameState = Sotn.GameState;

namespace RecompOne.SoTN.Android;

// Published once, then never mutated. All PS1 memory reads happen on the game thread.
// Adapted from pettersdark/SymphonyRecomp-DUAL with SOTN Ultimate v1.5 memory offsets
// and immediate state-transition cache invalidation on Game Over / New Game / Save Load.
internal sealed record CompanionSnapshot(
    bool Playing,
    bool Alucard,
    int Castle,
    byte[] Exploration,
    int X,
    int Y,
    string Status,
    string InventoryText,
    long Revision,
    CompanionItem[]? Items = null,
    int[]? Equipment = null,
    CompanionRelic[]? Relics = null,
    bool MenuOpen = false,
    int MenuStep = 0);

internal sealed record CompanionItem(bool Hand, int Id, string Name, int BagCount, int WornCount, EquipKind Kind);
internal sealed record CompanionRelic(int Id, string Name, bool Active);

internal static class CompanionState
{
    private static CompanionSnapshot _latest = Empty(0);
    private static long _lastCapture, _revision;
    private static bool _registered;
    private static bool _loggedError;
    private static bool _awaitingFreshPlay = true;

    public static CompanionSnapshot Latest => Volatile.Read(ref _latest);

    private static CompanionSnapshot Empty(long revision) => new(
        false,
        false,
        0,
        new byte[CastleExploration.PackedLength],
        -1,
        -1,
        "Waiting for gameplay…",
        "Inventory is available when playing as Alucard.",
        revision);

    public static void Register()
    {
        if (_registered) return;
        _registered = true;
        RecompOne.Runtime.Runtime.OnBeforePresentFrame += Capture;
        Event.AddListener<PlayerLoadedEvent>(_ => InvalidateNow());
        Event.AddListener<SaveLoadedEvent>(_ => InvalidateNow());
    }

    public static void Reset()
    {
        _awaitingFreshPlay = true;
        Volatile.Write(ref _lastCapture, 0);
        Volatile.Write(ref _latest, Empty(Interlocked.Increment(ref _revision)));
    }

    public static void InvalidateNow()
    {
        Volatile.Write(ref _lastCapture, 0);
    }

    private static bool IsCastleStage(int stage) => (Stage)stage switch
    {
        Stage.Prologue => false,
        Stage.AlchemyLaboratoryDemo => false,
        Stage.ClockTowerDemo => false,
        Stage.LongLibraryDemo => false,
        Stage.ReverseClockTowerDemo => false,
        Stage.IwaLoad => false,
        Stage.IgaLoad => false,
        Stage.HagiLoad => false,
        Stage.TitleScreen => false,
        Stage.EuWarning => false,
        Stage.Ending => false,
        Stage.MemoryCard => false,
        _ => true,
    };

    public static void Capture()
    {
        try
        {
            var m = RecompOne.Runtime.Runtime.Mem;
            if (m == null)
            {
                PublishEmptyIfNeeded(resetFreshPlay: true);
                return;
            }

            var gameState = Game.State;
            bool inDemo = m.ReadU8(Game.DemoModeAddr) != 0;
            bool leavingPlay = gameState is GameState.Init or GameState.Title or GameState.GameOver
                or GameState.PrologueEnd or GameState.MainMenu or GameState.Ending or GameState.Boot;

            if (leavingPlay || inDemo)
            {
                // Immediately invalidate stale room progress on Game Over, Title, Main Menu,
                // Ending, or attract-mode demo without waiting for the 5 Hz capture throttle.
                PublishEmptyIfNeeded(resetFreshPlay: true);
                return;
            }

            if (gameState != GameState.Play || Game.IsLoading)
            {
                PublishEmptyIfNeeded(resetFreshPlay: false);
                return;
            }

            // After Game Over or Main Menu -> New Game (including Skip Prologue), wait until
            // PlayStep.Default (3) so InitStatsAndGear has finished clearing g_CastleMap in RAM.
            var playStep = Stages.Step;
            if (_awaitingFreshPlay)
            {
                if (playStep != PlayStep.Default)
                {
                    PublishEmptyIfNeeded(resetFreshPlay: false);
                    return;
                }
                _awaitingFreshPlay = false;
                Volatile.Write(ref _lastCapture, 0);
            }

            long now = Stopwatch.GetTimestamp();
            long last = Volatile.Read(ref _lastCapture);
            if (last != 0 && now - last < Stopwatch.Frequency / 5) return;
            Volatile.Write(ref _lastCapture, now);

            long revision = Interlocked.Increment(ref _revision);
            int stage = m.ReadU8(Game.StageIdAddr);
            bool castleStage = IsCastleStage(stage);

            // During the opening Richter battle the character flag can still be zero.
            // His equipment/relic memory is not an Alucard inventory yet.
            bool alucard = castleStage && Game.Character == PlayableCharacter.Alucard;
            var packed = new byte[CastleExploration.PackedLength];
            if (castleStage)
            {
                for (int i = 0; i < packed.Length; i++)
                    packed[i] = m.ReadU8(Map.CastleMapAddr + (uint)i);
            }

            int x = m.ReadU8(Game.MapCursorAddr) + m.ReadU16(Game.PlayerScreenPosAddr) / 256;
            int y = m.ReadU8(Game.MapCursorAddr + 4) + m.ReadU16(Game.PlayerScreenPosAddr + 4) / 256;
            int castle = (stage & 0x20) != 0 ? 1 : 0;

            // Never display a position outside a discovered cell (transitions / prologue / Shaft).
            if (!castleStage || stage == (int)Stage.ShaftDracula || playStep != PlayStep.Default ||
                !CastleExploration.IsVisited(packed, castle, x, y))
            {
                x = y = -1;
            }

            string status = $"{(castle == 0 ? "Normal castle" : "Inverted castle")} · Level {Player.Level} · HP {Player.Hp}/{Player.HpMax}";
            if (!castleStage)
                status = stage == (int)Stage.Prologue
                    ? "Prologue · the castle map appears when the adventure begins"
                    : "Waiting for gameplay…";

            CompanionItem[] items = [];
            int[] equipment = [];
            string inventory = alucard
                ? ReadInventory(out items, out equipment)
                : "Richter · Alucard inventory is unavailable in the prologue.";

            var relics = new List<CompanionRelic>();
            if (alucard)
            {
                // SOTN Ultimate v1.5 exposes all 31 relics (0..30), including JP familiars and God Speed Shoes.
                for (int id = 0; id < Inventory.RelicCount; id++)
                {
                    if ((Inventory.GetRelic(id) & 1) != 0)
                        relics.Add(new(id, Name<Relic>(id), Inventory.IsRelicActive(id)));
                }
            }

            Volatile.Write(ref _latest, new(
                true,
                alucard,
                castle,
                packed,
                x,
                y,
                status,
                inventory,
                revision,
                items,
                equipment,
                relics.ToArray(),
                Game.MenuOpen,
                (int)m.ReadU32(CompanionEquipment.MenuStepAddress)));
        }
        catch (Exception ex)
        {
            Volatile.Write(ref _latest, Empty(Interlocked.Increment(ref _revision)));
            if (!_loggedError) Console.Error.WriteLine($"[Companion] Snapshot failed: {ex}");
            _loggedError = true;
        }
    }

    private static void PublishEmptyIfNeeded(bool resetFreshPlay)
    {
        if (resetFreshPlay)
            _awaitingFreshPlay = true;

        if (Volatile.Read(ref _latest).Playing)
        {
            CompanionEquipment.CancelPending();
            Volatile.Write(ref _lastCapture, 0);
            Volatile.Write(ref _latest, Empty(Interlocked.Increment(ref _revision)));
        }
    }

    internal static string Name<T>(int id) where T : struct, Enum =>
        Enum.IsDefined(typeof(T), id)
            ? Regex.Replace(((T)Enum.ToObject(typeof(T), id)).ToString(), "(?<=[a-z0-9])(?=[A-Z])", " ")
            : $"Item {id}";

    private static string ReadInventory(out CompanionItem[] entries, out int[] equipped)
    {
        var lines = new List<string> { "CURRENT EQUIPMENT" };
        var items = new List<CompanionItem>();
        string[] labels = ["Right hand", "Left hand", "Head", "Armor", "Cloak", "Accessory 1", "Accessory 2"];
        equipped = new int[7];
        for (int slot = 0; slot < equipped.Length; slot++)
        {
            int id = equipped[slot] = (int)Inventory.GetWornEquipment(slot);
            lines.Add($"{labels[slot]}: {(slot < 2 ? Name<HandItem>(id) : Name<BodyItem>(id))}");
        }
        lines.Add("\nITEMS · in inventory / equipped");
        for (int id = 1; id < Inventory.HandItemCount; id++)
        {
            int n = Inventory.GetHandCount(id);
            int worn = (equipped[0] == id ? 1 : 0) + (equipped[1] == id ? 1 : 0);
            if (n + worn > 0)
            {
                lines.Add($"{Name<HandItem>(id)}   {n} / {worn}");
                items.Add(new(true, id, Name<HandItem>(id), n, worn, EquipKind.Hand));
            }
        }
        for (int id = 0; id < Inventory.BodyItemCount; id++)
        {
            if (id == Inventory.ArmorNone || id == Inventory.HeadNone || id == Inventory.CapeNone || id == Inventory.AccessoryNone)
                continue;
            int n = Inventory.GetBodyCount(id), worn = 0;
            for (int slot = 2; slot < 7; slot++)
                if (equipped[slot] == id) worn++;
            if (n + worn > 0)
            {
                lines.Add($"{Name<BodyItem>(id)}   {n} / {worn}");
                items.Add(new(false, id, Name<BodyItem>(id), n, worn, Inventory.KindOf(id)));
            }
        }
        lines.Add("\nRELICS");
        for (int id = 0; id < Inventory.RelicCount; id++)
            if (Inventory.HasRelic(id)) lines.Add($"{Name<Relic>(id)}{(Inventory.IsRelicActive(id) ? " · ON" : "")}");
        lines.Add("\nLEARNED SPELLS");
        for (int id = 0; id < Inventory.SpellCount; id++)
            if (Inventory.HasSpell((Spell)id)) lines.Add(Name<Spell>(id));
        entries = items.ToArray();
        lines.Add("\nSelect a slot or item to prepare equipment in the original menu.");
        return string.Join("\n", lines);
    }
}
