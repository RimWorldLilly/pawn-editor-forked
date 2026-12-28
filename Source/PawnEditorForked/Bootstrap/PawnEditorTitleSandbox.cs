using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace PawnEditor;

/// <summary>
/// Opens a standalone pawn-editing session from the title screen.
/// It creates only the managers required by the pawn generator and editor; it does not generate a planet, tiles, settlements, or a map.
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

    /// <summary>Whether the standalone title-screen editor can be opened from Mod Options.</summary>
    public static bool CanOpenFromTitleScreen =>
        !active && Current.ProgramState == ProgramState.Entry && Current.Game == null;

    /// <summary>Opens the standalone pawn editor from the Mod Options button.</summary>
    public static void OpenFromTitleScreen() => Open();

    private static void Open()
    {
        if (active || Current.ProgramState != ProgramState.Entry || Current.Game != null)
            return;

        active = true;
        LongEventHandler.QueueLongEvent(() =>
        {
            InitializeStandaloneSession();

            LongEventHandler.ExecuteWhenFinished(() =>
            {
                var initData = Find.GameInitData;
                var initialPawn = initData?.startingAndOptionalPawns.FirstOrDefault();
                if (Current.Game == null || initData == null || Current.Game.World == null ||
                    initData.playerFaction == null || initialPawn == null)
                {
                    Log.Error("[Pawn Editor] The standalone pawn editor could not initialize its default pawn.");
                    active = false;
                    if (Current.Game != null)
                        GenScene.GoToMainMenu();
                    return;
                }

                try
                {
                    PawnEditor.BeginStandaloneSession(initialPawn);
                    Find.WindowStack.Add(new Dialog_PawnEditor_TitleSandbox());
                }
                catch (Exception exception)
                {
                    HandleInitializationError(exception);
                }
            });
        }, "PawnEditor.TitleSandbox.Initializing", true, HandleInitializationError, true, false, null);
    }

    /// <summary>
    /// Builds the smallest RimWorld context needed by PawnGenerator and the existing pre-game editor.
    /// A World container is required for WorldPawns/FactionManager, but it deliberately has no
    /// WorldGrid: no planet, tiles, settlements, storyteller, scenario, or map are generated.
    /// </summary>
    private static void InitializeStandaloneSession()
    {
        Current.ProgramState = ProgramState.Entry;
        Game.ClearCaches();
        Current.Game = new Game();
        Current.Game.InitData = new GameInitData
        {
            startedFromEntry = true
        };

        StartingThingsManager.ResetForStandalone();

        var world = new World();
        Current.CreatingWorld = world;
        try
        {
            world.ConstructComponents();
            Current.Game.World = world;
        }
        finally
        {
            Current.CreatingWorld = null;
        }

        if (world.grid != null)
            throw new InvalidOperationException("The standalone pawn editor unexpectedly created a world grid.");

        // Generate only the player faction. The player-faction path does not create a settlement
        // or use a PlanetLayer. Generate its default ideology after registering it with the manager.
        var playerFaction = FactionGenerator.NewGeneratedFaction(
            null,
            new FactionGeneratorParms(FactionDefOf.PlayerColony));
        if (playerFaction == null)
            throw new InvalidOperationException("RimWorld did not create the temporary player faction.");

        Find.GameInitData.playerFaction = playerFaction;
        Find.FactionManager.Add(playerFaction);

        if (playerFaction.ideos != null && playerFaction.ideos.PrimaryIdeo == null)
        {
            var ideologyParms = default(IdeoGenerationParms);
            ideologyParms.forFaction = FactionDefOf.PlayerColony;
            playerFaction.ideos.ChooseOrGenerateIdeo(ideologyParms);
        }

        // Start with one ordinary colonist. The regular pre-game UI can add, duplicate,
        // randomize, save, and load further pawns without starting a colony.
        var pawn = PawnGenerator.GeneratePawn(new PawnGenerationRequest(
            PawnKindDefOf.Colonist,
            playerFaction,
            PawnGenerationContext.PlayerStarter,
            forceGenerateNewPawn: true));

        if (pawn == null)
            throw new InvalidOperationException("RimWorld could not generate the default colonist.");

        var initData = Find.GameInitData;
        initData.startingAndOptionalPawns.Add(pawn);
        initData.startingPossessions[pawn] = new List<ThingDefCount>();
        initData.startingPawnCount = 1;
    }

    private static void HandleInitializationError(Exception exception)
    {
        Log.Error($"[Pawn Editor] Failed to initialize the standalone pawn editor: {exception}");
        PawnEditor.EndStandaloneSession();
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

/// <summary>An independent editor window that never processes or changes a scenario.</summary>
internal sealed class Dialog_PawnEditor_TitleSandbox : Dialog_PawnEditor
{
    public Dialog_PawnEditor_TitleSandbox()
    {
        closeOnClickedOutside = false;
    }

    protected override bool Pregame => true;

    public override void DoWindowContents(Rect inRect)
    {
        PawnEditor.DoUI(inRect, () => Close(), () => Close());
    }

    public override void PostClose()
    {
        base.PostClose();
        PawnEditor.EndStandaloneSession();
        PawnEditorTitleSandbox.NotifyEditorClosed();
    }
}
