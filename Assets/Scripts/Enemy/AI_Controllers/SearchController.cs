using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Plain C# class owned by EnemyBrain that manages the search phase: collects SearchPoints near the investigation centre, picks a random subset and steps through them.
/// Also stops an enemy from re-claiming a point that was released a moment ago.
/// </summary>
public class SearchController
{
    private readonly EnemyBrain brain;

    private readonly List<SearchPoint> availableSearchPoints = new List<SearchPoint>();
    private readonly List<SearchPoint> selectedSearchPoints = new List<SearchPoint>();

    private int currentSearchIndex;
    private SearchPoint lastReleasedPoint;
    private float lastReleaseTime;

    public int CurrentSearchIndex => currentSearchIndex;

    public bool IsSearchComplete => currentSearchIndex >= selectedSearchPoints.Count;

    public SearchController(EnemyBrain brain)
    {
        this.brain = brain;
    }

    /// <summary>
    /// Builds the list of points to search. Finds SearchPoints in the investigation radius, shuffles them and keeps a share of them (SearchPointFactorPercent, clamped to 2-8 and to the number available), then calls GenerateSlots on each.
    /// After a chase (brain.PostChase) it drops points behind the InvestigationForward direction. Resets the index to 0.
    /// </summary>
    public void InitializeSearch()
    {
        CollectNearbySearchPoints();
        ShuffleSearchPoints();

        var pickNsearchPoints = availableSearchPoints.Count * brain.SearchPointFactorPercent;
        int roundUp = (int)Mathf.Ceil((float)pickNsearchPoints);
        int finalNsearchPoints = Mathf.Clamp(roundUp, 2, 8);
        finalNsearchPoints = (int)MathF.Min(finalNsearchPoints, availableSearchPoints.Count);

        for (int i = 0; i < finalNsearchPoints; i++)
        {
            selectedSearchPoints.Add(availableSearchPoints[i]);
        }

        foreach (var searchPoint in selectedSearchPoints)
        {
            searchPoint.GenerateSlots();
        }

        if (brain.PostChase)
        {
            for (int i = selectedSearchPoints.Count - 1; i >= 0; i--)
            {
                Vector3 toPoint = selectedSearchPoints[i].transform.position - brain.CurrentInvestigationCenter;
                toPoint.y = 0f;

                if (Vector3.Dot(brain.InvestigationForward.normalized, toPoint.normalized) <= 0f)
                {
                    selectedSearchPoints.RemoveAt(i);
                }
            }
        }

        currentSearchIndex = 0;
    }

    /// <summary>
    /// Clears both lists, then uses Physics.OverlapSphere on the brain's SearchPointLayer around CurrentInvestigationCenter to gather SearchPoint components.
    /// </summary>
    private void CollectNearbySearchPoints()
    {
        selectedSearchPoints.Clear();
        availableSearchPoints.Clear();

        Collider[] points = Physics.OverlapSphere(
            brain.CurrentInvestigationCenter,
            brain.CurrentInvestigationRadius,
            brain.SearchPointLayer);

        foreach (var point in points)
        {
            if (point != null)
            {
                var searchPoint = point.gameObject.GetComponent<SearchPoint>();

                if (searchPoint == null)
                {
                    // Debug.Log("null search point");
                    continue;
                }

                availableSearchPoints.Add(searchPoint);
            }
        }
    }

    /// <summary>
    /// Returns the selected point at the current index, or null when the search is finished.
    /// </summary>
    public SearchPoint GetCurrentSearchPoint()
    {
        if (currentSearchIndex >= 0 && currentSearchIndex < selectedSearchPoints.Count)
            return selectedSearchPoints[currentSearchIndex];

        return null;
    }

    public void IncrementSearchIndex()
    {
        currentSearchIndex++;
    }

    private void ShuffleSearchPoints()
    {
        for (int currentIndex = availableSearchPoints.Count - 1; currentIndex > 0; currentIndex--)
        {
            int randomIndex = UnityEngine.Random.Range(0, currentIndex + 1);
            var temp = availableSearchPoints[currentIndex];
            availableSearchPoints[currentIndex] = availableSearchPoints[randomIndex];
            availableSearchPoints[randomIndex] = temp;
        }
    }

    /// <summary>
    /// Remembers which point was just released and when, so CanClaim can block immediate re-claiming of it.
    /// </summary>
    public void NotifySearchPointReleased(SearchPoint point)
    {
        lastReleasedPoint = point;
        lastReleaseTime = Time.time;
    }

    /// <summary>
    /// Returns false if the point is the last released one and less than 0.3 seconds have passed; otherwise true.
    /// </summary>
    public bool CanClaim(SearchPoint point)
    {
        if (point == lastReleasedPoint && Time.time - lastReleaseTime < 0.3f)
            return false;

        return true;
    }
}