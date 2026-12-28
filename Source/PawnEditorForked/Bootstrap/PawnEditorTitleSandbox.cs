using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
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

    private const float MainMenuColumnWidth = 230f;
    private const float MainMenuButtonHeight = 30f;
    private const float MainMenuOptionSpacing = 5f;
    private const float MainMenuExtraHeight = 80f;
    private static Vector2 mainMenuScrollPosition;

    /// <summary>
    /// Makes the title-menu controls larger while keeping their right and bottom edges in place.
    /// The left column is widened separately in DrawMainMenuOptions.
    /// </summary>
    public static void ExpandMainMenuControls(ref Rect rect)
    {
        if (Current.ProgramState != ProgramState.Entry || Current.Game != null)
            return;

        const float extraWidth = 60f;
        rect.x -= extraWidth;
        rect.width += extraWidth;

        // Grow upward so the control area does not collide with the expansion strip at the bottom.
        var extraHeight = Mathf.Min(MainMenuExtraHeight, Mathf.Max(0f, rect.y - 20f));
        rect.y -= extraHeight;
        rect.height += extraHeight;
    }

    /// <summary>
    /// Replaces the title menu's plain option stack with a wider, shorter-button scroll view.
    /// The built-in option list is preserved so buttons added by other mods are included too.
    /// </summary>
    public static bool DrawMainMenuOptions(Rect rect, List<ListableOption> optList, ref float __result)
    {
        if (Current.ProgramState != ProgramState.Entry || Current.Game != null || optList.NullOrEmpty() ||
            !optList.Any(option => option?.label == "NewColony".Translate().ToString()))
            return true;

        var editorLabel = "PawnEditor.TitleSandbox.Open".Translate().ToString();
        if (!optList.Any(option => option?.label == editorLabel))
            optList.Add(new ListableOption(editorLabel, Open));

        rect.width = MainMenuColumnWidth;
        UpdateWebLinksColumn();

        // Leave room for the scrollbar so button labels use the same width while scrolling.
        var buttonWidth = Mathf.Max(100f, rect.width - 20f);
        var contentHeight = 0f;
        foreach (var option in optList)
        {
            var labelHeight = Text.CalcHeight(option.label, buttonWidth);
            contentHeight += Mathf.Max(MainMenuButtonHeight, labelHeight) + MainMenuOptionSpacing;
        }

        if (optList.Count > 0)
            contentHeight -= MainMenuOptionSpacing;

        var viewRect = new Rect(0f, 0f, buttonWidth, Mathf.Max(rect.height, contentHeight));
        Widgets.BeginScrollView(rect, ref mainMenuScrollPosition, viewRect, true);

        var y = 0f;
        foreach (var option in optList)
        {
            var previousMinHeight = option.minHeight;
            option.minHeight = MainMenuButtonHeight;
            var optionHeight = option.DrawOption(new Vector2(0f, y), buttonWidth);
            option.minHeight = previousMinHeight;
            y += optionHeight + MainMenuOptionSpacing;
        }

        Widgets.EndScrollView();
        __result = contentHeight;
        return false;
    }

    private static void UpdateWebLinksColumn()
    {
        // MainMenuDrawer creates the web-links column immediately before calling
        // OptionListingUtility. Move it with the widened main-button column.
        var webRectField = AccessTools.Field(typeof(MainMenuDrawer), "webRect");
        if (webRectField == null)
            return;

        var webRect = (Rect)webRectField.GetValue(null);
        webRect.x = MainMenuColumnWidth + 17f;
        webRectField.SetValue(null, webRect);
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
    /// A World container and an empty WorldGrid are required by core and modded world components.
    /// The grid contains no PlanetLayers or tiles, so no planet, settlements, or map are generated.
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
        Current.Game.Scenario = CreateStandaloneScenario();

        // Pawn_GuestTracker.SetupRecruitable reads Find.Storyteller.def while generating
        // a pawn. A bare Game creates an empty Storyteller whose def is null, so initialize
        // the same storyteller context used by vanilla quick-test games before generation.
        Current.Game.storyteller = new Storyteller(StorytellerDefOf.Cassandra, DifficultyDefOf.Rough);

        StartingThingsManager.ResetForStandalone();

        var world = new World
        {
            // World.ConstructComponents creates WorldReachability, which immediately enumerates
            // Find.WorldGrid.PlanetLayers. An empty grid container is enough for this lookup and
            // avoids running any world-generation steps or creating a single planet layer or tile.
            grid = new WorldGrid()
        };
        Current.Game.World = world;
        Current.CreatingWorld = world;
        try
        {
            world.ConstructComponents();
        }
        finally
        {
            Current.CreatingWorld = null;
        }

        if (world.grid == null || world.grid.PlanetLayers.Count != 0)
            throw new InvalidOperationException("The standalone pawn editor requires an empty, ungenerated world grid.");

        // Some mod patches (notably VEF) dereference the PlanetLayer even when generating the
        // player faction. Supply a detached, non-surface sentinel layer so those patches can safely
        // inspect its definition. It is never registered in WorldGrid and contains no generated tiles.
        var factionLayerDef = new PlanetLayerDef
        {
            defName = "PawnEditor_StandaloneFactionLayer"
        };
        var factionGenerationLayer = new PlanetLayer(
            int.MinValue,
            factionLayerDef,
            0f,
            Vector3.zero,
            Vector3.zero,
            0f,
            0,
            0f,
            0f,
            0f);
        var playerFaction = FactionGenerator.NewGeneratedFaction(
            factionGenerationLayer,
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

        // Use RimWorld's normal starting-pawn request and post-generation setup.
        // Set the count before generation because modded pawn-generation hooks may inspect it.
        var initData = Find.GameInitData;
        initData.startingPawnKind = PawnKindDefOf.Colonist;
        initData.startingPawnCount = 1;

        var pawn = StartingPawnUtility.NewGeneratedStartingPawn();
        if (pawn == null)
            throw new InvalidOperationException("RimWorld could not generate the default colonist.");

        initData.startingAndOptionalPawns.Add(pawn);
        if (!initData.startingPossessions.ContainsKey(pawn))
            initData.startingPossessions[pawn] = new List<ThingDefCount>();
    }

    /// <summary>
    /// Supplies the minimal base scenario structure expected by vanilla and modded pawn-generation hooks.
    /// The standard player-faction and surface-layer parts are retained, but all gameplay/scenario parts
    /// are removed so this editor does not apply scenario restrictions or generate a world.
    /// </summary>
    private static Scenario CreateStandaloneScenario()
    {
        var sourceScenario = ScenarioDefOf.Crashlanded?.scenario;
        if (sourceScenario == null)
            throw new InvalidOperationException("RimWorld's Crashlanded scenario is unavailable.");

        var scenario = sourceScenario.CopyForEditing();
        var partsField = AccessTools.Field(typeof(Scenario), "parts");
        var parts = partsField?.GetValue(scenario) as List<ScenPart>;
        if (parts == null)
            throw new InvalidOperationException("Could not create the standalone scenario part list.");

        parts.Clear();
        return scenario;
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
