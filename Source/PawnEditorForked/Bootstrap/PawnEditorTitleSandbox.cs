using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace PawnEditor;

/// <summary>
/// Opens the existing pre-game pawn editor in a temporary, mapless game world from the title screen.
/// The temporary world is discarded when the editor closes; pawns can still be saved as blueprints.
/// </summary>
public static class PawnEditorTitleSandbox
{
    private static bool active;

    /// <summary>
    /// Draws an extra option after the normal title-screen options. The NewColony label uniquely
    /// identifies MainMenuDrawer's primary option list; the web-links list does not contain it.
    /// </summary>
    public static void DrawMainMenuButton(Rect rect, List<ListableOption> optList, ref float __result)
    {
        if (Current.ProgramState != ProgramState.Entry || Current.Game != null || optList.NullOrEmpty())
            return;

        var isMainMenu = false;
        foreach (var option in optList)
        {
            if (option?.label == "NewColony".Translate().ToString())
            {
                isMainMenu = true;
                break;
            }
        }

        if (!isMainMenu)
            return;

        var buttonRect = new Rect(rect.x, rect.y + __result, rect.width, 45f);
        if (Widgets.ButtonText(buttonRect, "PawnEditor.TitleSandbox.Open".Translate()))
            Open();

        __result += 52f;
    }

    /// <summary>Whether the temporary title-screen editor can be opened from Mod Options.</summary>
    public static bool CanOpenFromTitleScreen =>
        !active && Current.ProgramState == ProgramState.Entry && Current.Game == null;

    /// <summary>Opens the temporary pawn-editing world from the Mod Options button.</summary>
    public static void OpenFromTitleScreen() => Open();

    private static void Open()
    {
        if (active || Current.ProgramState != ProgramState.Entry || Current.Game != null)
            return;

        active = true;
        LongEventHandler.QueueLongEvent(() =>
        {
            // Reuse RimWorld's own quick-test setup: it creates GameInitData, a scenario, a storyteller,
            // and a generated World (including factions and ideologies), but does not generate a map.
            Root_Play.SetupForQuickTestPlay();

            LongEventHandler.ExecuteWhenFinished(() =>
            {
                if (Current.Game == null || Find.GameInitData == null || Find.World == null || Faction.OfPlayer == null)
                {
                    Log.Error("[Pawn Editor] The title-screen sandbox did not initialize a usable game world.");
                    active = false;
                    if (Current.Game != null)
                        GenScene.GoToMainMenu();
                    return;
                }

                Find.GameInitData.startedFromEntry = true;
                Find.WindowStack.Add(new Dialog_PawnEditor_TitleSandbox());
            });
        }, "GeneratingWorld", true, HandleInitializationError, true, false, null);
    }

    private static void HandleInitializationError(Exception exception)
    {
        Log.Error($"[Pawn Editor] Failed to initialize the title-screen sandbox: {exception}");
        active = false;
        if (Current.Game != null)
            GenScene.GoToMainMenu();
    }

    internal static void NotifyEditorClosed()
    {
        if (!active)
            return;

        active = false;

        // Use the game's normal teardown path so world pawns, faction/world caches, and the temporary
        // Game instance are released together. No map or save game is ever created by this editor.
        if (Current.Game != null)
            GenScene.GoToMainMenu();
    }
}

/// <summary>A pre-game editor window whose Back/Return buttons both discard the temporary world.</summary>
internal sealed class Dialog_PawnEditor_TitleSandbox : Dialog_PawnEditor_Pregame
{
    public Dialog_PawnEditor_TitleSandbox() : base(null) { }

    public override void DoWindowContents(Rect inRect)
    {
        PawnEditor.DoUI(inRect, () => Close(), () => Close());
    }

    public override void PostClose()
    {
        base.PostClose();
        PawnEditorTitleSandbox.NotifyEditorClosed();
    }
}
