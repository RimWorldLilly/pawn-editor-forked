using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace PawnEditor;

public class Listing_TreeThing : Listing_Thing<ThingDef>
{
    public sealed class ManualGroup
    {
        internal readonly TreeNode OpenState = new();

        public ManualGroup(string label, IEnumerable<ThingDef> things)
        {
            Label = label;
            Things = things.OrderBy(thing => thing.LabelCap.ToString()).ToList();
        }

        public string Label { get; }
        public List<ThingDef> Things { get; }
    }

    private List<ManualGroup> manualGroups = new();

    public bool SearchDefNames { get; set; }

    public Listing_TreeThing(List<ThingDef> items, Func<ThingDef, string> labelGetter, Func<ThingDef, string> descGetter = null,
        List<Filter<ThingDef>> filters = null)
        : base(items, labelGetter, descGetter, filters) { }

    public Listing_TreeThing(List<ThingDef> items, Func<ThingDef, string> labelGetter, Action<ThingDef, Rect> iconDrawer,
        Func<ThingDef, string> descGetter = null, List<Filter<ThingDef>> filters = null)
        : base(items, labelGetter, iconDrawer, descGetter, filters) { }


    public void ListCategoryChildren(
        TreeNode_ThingCategory node,
        int openMask,
        Rect visibleRect)
    {
        VisibleRect = visibleRect;
        ColumnWidth = Mathf.Max(1f, visibleRect.width - 16f);
        DoCategoryChildren(node, 0, openMask, false);
        DoManualGroups(openMask);
    }

    public void SetManualGroups(IEnumerable<ManualGroup> groups)
    {
        manualGroups = groups?.Where(group => !group.Things.NullOrEmpty()).ToList() ?? new();
    }

    public IReadOnlyList<ManualGroup> ManualGroups => manualGroups;

    public List<ThingDef> GetVisibleThingsForCategory(TreeNode_ThingCategory node)
    {
        return node?.catDef == null ? new() : GetVisibleThings(node.catDef.DescendantThingDefs);
    }

    public List<ThingDef> GetVisibleThingsForManualGroup(ManualGroup group)
    {
        return group == null ? new() : GetVisibleThings(group.Things);
    }

    private List<ThingDef> GetVisibleThings(IEnumerable<ThingDef> source)
    {
        return source
            .Where(thing => thing != null && Visible(thing))
            .Where(thing => !SearchFilter.filter.Active || MatchesSearch(thing))
            .Distinct()
            .ToList();
    }

    public void SetManualGroupsOpen(int openMask, bool open)
    {
        foreach (var group in manualGroups)
            group.OpenState.SetOpen(openMask, open);
    }

    private void DoCategoryChildren(
        TreeNode_ThingCategory node,
        int indentLevel,
        int openMask,
        bool subtreeMatchedSearch)
    {
        foreach (var childCategoryNode in node.ChildCategoryNodes)
            if (Visible(childCategoryNode) && !HideCategoryDueToSearch(childCategoryNode) && !HideCategoryDueToDisallowed(childCategoryNode))
                DoCategory(childCategoryNode, indentLevel, openMask, subtreeMatchedSearch);

        var i = 0;
        foreach (var sortedChildThingDef in node.catDef.SortedChildThingDefs)
            if (Visible(sortedChildThingDef) && !HideThingDueToSearch(sortedChildThingDef))
            {
                DoThing(sortedChildThingDef, indentLevel, i);
                i++;
            }


        bool HideCategoryDueToSearch(TreeNode_ThingCategory subCat) =>
            !(!SearchFilter.filter.Active | subtreeMatchedSearch) && !CategoryMatches(subCat) && !ThisOrDescendantsVisibleAndMatchesSearch(subCat);

        bool HideCategoryDueToDisallowed(TreeNode_ThingCategory subCat) => subCat.catDef == ThingCategoryDefOf.Corpses || subCat.catDef.defName == "Unfinished";

        bool HideThingDueToSearch(ThingDef tDef) => !(!SearchFilter.filter.Active | subtreeMatchedSearch) && !MatchesSearch(tDef);
    }

    private void DoCategory(
        TreeNode_ThingCategory node,
        int indentLevel,
        int openMask,
        bool subtreeMatchedSearch)
    {
        var textColor = new Color?();
        if (SearchFilter.filter.Active)
        {
            if (CategoryMatches(node))
                subtreeMatchedSearch = true;
            else
                textColor = Listing_TreeThingFilter.NoMatchColor;
        }

        if (CurrentRowVisibleOnScreen())
        {
            OpenCloseWidget(node, indentLevel, openMask);
            LabelLeft(node.LabelCap, node.catDef.description, indentLevel, textColor: textColor);

            // OpenCloseWidget only consumes the small arrow. Make the rest of the category row
            // behave the same way so users do not have to target that tiny control.
            var rowX = XAtIndentLevel(indentLevel) + OpenCloseWidgetSize;
            var rowRect = new Rect(rowX, curY, Mathf.Max(0f, ColumnWidth - rowX), lineHeight);
            if (rowRect.width > 0f && Widgets.ButtonInvisible(rowRect))
                node.SetOpen(openMask, !node.IsOpen(openMask));
        }

        EndLine();
        if (!IsOpen(node, openMask))
            return;
        DoCategoryChildren(node, indentLevel + 1, openMask, subtreeMatchedSearch);
    }

    private void DoManualGroups(int openMask)
    {
        foreach (var group in manualGroups)
        {
            var groupMatchesSearch = SearchFilter.filter.Active && SearchFilter.filter.Matches(group.Label);
            var visibleThings = group.Things
                .Where(Visible)
                .Where(thing => !SearchFilter.filter.Active || groupMatchesSearch || MatchesSearch(thing))
                .ToList();
            if (visibleThings.Count == 0)
                continue;

            var open = group.OpenState.IsOpen(openMask) || SearchFilter.filter.Active;
            if (CurrentRowVisibleOnScreen())
            {
                OpenCloseWidget(group.OpenState, 0, openMask);
                LabelLeft(group.Label, group.Label, 0);

                var rowRect = new Rect(OpenCloseWidgetSize, curY,
                    Mathf.Max(0f, ColumnWidth - OpenCloseWidgetSize), lineHeight);
                if (rowRect.width > 0f && Widgets.ButtonInvisible(rowRect))
                    group.OpenState.SetOpen(openMask, !open);
            }

            EndLine();
            if (!open)
                continue;

            for (var i = 0; i < visibleThings.Count; i++)
                DoThing(visibleThings[i], 1, i);
        }
    }

    public override bool IsOpen(TreeNode node, int openMask) =>
        base.IsOpen(node, openMask) ||
        (node is TreeNode_ThingCategory node1 && SearchFilter.filter.Active && ThisOrDescendantsVisibleAndMatchesSearch(node1)) ||
        (SearchFilter.filter.Active && manualGroups.Any(group => ReferenceEquals(group.OpenState, node)));

    private bool ThisOrDescendantsVisibleAndMatchesSearch(TreeNode_ThingCategory node)
    {
        if (Visible(node) && CategoryMatches(node))
            return true;
        foreach (var childThingDef in node.catDef.childThingDefs)
            if (ThingDefVisibleAndMatches(childThingDef))
                return true;

        foreach (var childCategory in node.catDef.childCategories)
            if (ThisOrDescendantsVisibleAndMatchesSearch(childCategory.treeNode))
                return true;

        return false;

        bool ThingDefVisibleAndMatches(ThingDef td) => Visible(td) && MatchesSearch(td);
    }

    protected override bool MatchesSearch(ThingDef thingDef)
    {
        if (thingDef == null)
            return false;

        // Keep vanilla's hidden-item check while optionally extending the query to the internal defName.
        return SearchFilter.filter.Matches(thingDef) ||
               (SearchDefNames && !Find.HiddenItemsManager.Hidden(thingDef) &&
                SearchFilter.filter.Matches(thingDef.defName));
    }

    private bool CategoryMatches(TreeNode_ThingCategory node) => SearchFilter.filter.Matches(node.catDef.label);

    private bool Visible(TreeNode_ThingCategory node) => node.catDef.DescendantThingDefs.Any(Visible);
}
