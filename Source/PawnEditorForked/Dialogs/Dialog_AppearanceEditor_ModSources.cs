using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace PawnEditor;

public partial class Dialog_AppearanceEditor
{
    private const float ModSourceColumnWidth = 210f;
    private const float ModSourceColumnGap = 8f;
    private const float ModSourceRowHeight = 28f;

    private Vector2 modSourceScrollPosition;
    private string modSourceSearch = "";

    /// <summary>
    /// Shows the mods which contribute options to the currently selected style picker.
    /// Selecting one reuses the editor's existing source filter, so the grid and randomizer stay in sync.
    /// </summary>
    private void DrawModSourceColumn(Rect rect, IStylePicker picker)
    {
        var sources = picker.ModSources();

        Widgets.DrawMenuSection(rect);
        rect = rect.ContractedBy(5f);

        var header = rect.TakeTopPart(Text.LineHeight + 4f);
        using (new TextBlock(GameFont.Small))
            Widgets.Label(header, "PawnEditor.AppearanceMods".Translate(sources.Count));

        rect.yMin += 4f;
        var searchRect = rect.TakeTopPart(26f);
        GUI.DrawTexture(searchRect.TakeLeftPart(24f).ContractedBy(4f), TexButton.Search);
        var oldSearch = modSourceSearch;
        modSourceSearch = Widgets.TextField(searchRect, modSourceSearch);
        if (!string.Equals(oldSearch, modSourceSearch, StringComparison.Ordinal))
            modSourceScrollPosition = Vector2.zero;

        rect.yMin += 4f;
        var shownSources = sources
            .Where(source => source.Mod.Name.IndexOf(modSourceSearch, StringComparison.OrdinalIgnoreCase) >= 0)
            .ToList();

        var allCount = sources.Sum(source => source.Count);
        DrawModSourceRow(rect.TakeTopPart(ModSourceRowHeight),
            "PawnEditor.All".Translate().CapitalizeFirst(), allCount, sourceFilter == null,
            () => SelectSourceFilter(null));
        rect.yMin += 2f;

        if (shownSources.Count == 0)
        {
            using (new TextBlock(GameFont.Tiny))
            using (new TextBlock(TextAnchor.MiddleCenter))
                Widgets.Label(rect, "PawnEditor.NoMatchingMods".Translate());
            return;
        }

        var viewRect = new Rect(0f, 0f, Mathf.Max(0f, rect.width - 16f), shownSources.Count * ModSourceRowHeight);
        Widgets.BeginScrollView(rect, ref modSourceScrollPosition, viewRect);
        try
        {
            for (var i = 0; i < shownSources.Count; i++)
            {
                var source = shownSources[i];
                var row = new Rect(0f, i * ModSourceRowHeight, viewRect.width, ModSourceRowHeight);
                DrawModSourceRow(row, source.Mod.Name, source.Count, sourceFilter == source.Mod,
                    () => SelectSourceFilter(source.Mod));
            }
        }
        finally
        {
            Widgets.EndScrollView();
        }
    }

    private static void DrawModSourceRow(Rect row, string label, int count, bool selected, Action onSelected)
    {
        if (selected)
            Widgets.DrawHighlightSelected(row);
        else
            Widgets.DrawHighlightIfMouseover(row);

        var labelRect = new Rect(row.x + 4f, row.y + 1f, Mathf.Max(0f, row.width - 44f), row.height - 2f);
        var countRect = new Rect(row.xMax - 38f, row.y + 1f, 34f, row.height - 2f);
        using (new TextBlock(GameFont.Tiny))
        {
            Widgets.Label(labelRect, label);
            var oldColor = GUI.color;
            GUI.color = ColoredText.SubtleGrayColor;
            using (new TextBlock(TextAnchor.MiddleRight))
                Widgets.Label(countRect, count.ToString());
            GUI.color = oldColor;
        }

        if (Widgets.ButtonInvisible(row))
            onSelected();
    }
}
