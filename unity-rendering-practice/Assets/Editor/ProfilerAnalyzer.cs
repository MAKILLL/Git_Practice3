using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditorInternal;
using UnityEditor.Profiling;
using UnityEngine;

public static class ProfilerAnalyzer
{
    public static void AnalyzeAfter()
    {
        string rawPath = @"D:\L5\test_after.raw";
        Debug.Log("Loading AFTER profile from: " + rawPath);
        ProfilerDriver.LoadProfile(rawPath, false);

        int first = ProfilerDriver.firstFrameIndex;
        int last = ProfilerDriver.lastFrameIndex;
        Debug.Log($"Frames range AFTER: {first} .. {last} (count: {last - first + 1})");

        // Save as .data
        string dataPath = @"D:\L5_submit\После.data";
        ProfilerDriver.SaveProfile(dataPath);
        Debug.Log("Saved AFTER profile to: " + dataPath);
        File.Copy(dataPath, @"C:\Users\-\Desktop\Лотов МА Практика 5\После.data", true);
        File.Copy(rawPath, @"D:\L5_submit\После.raw", true);
        File.Copy(rawPath, @"C:\Users\-\Desktop\Лотов МА Практика 5\После.raw", true);

        // Analyze frames 61 to 70 (index first + 60 to first + 69)
        int startFrame = first + 60; // 61st frame
        for (int i = 0; i < 10; i++)
        {
            int frameIdx = startFrame + i;
            using (var frameData = ProfilerDriver.GetHierarchyFrameDataView(frameIdx, 0, HierarchyFrameDataView.ViewModes.Default, HierarchyFrameDataView.columnTotalTime, false))
            {
                if (frameData != null && frameData.valid)
                {
                    float frameTimeMs = frameData.frameTimeMs;
                    float frameFps = frameData.frameFps;
                    Debug.Log($"METRIC_FRAME_AFTER {61 + i} (ID {frameIdx}): CPU={frameTimeMs:F2} ms, FPS={frameFps:F1}");
                    
                    if (i == 0)
                    {
                        int rootId = frameData.GetRootItemID();
                        DumpMarkers(frameData, rootId, 0);
                    }
                }
                else
                {
                    Debug.Log($"Frame {frameIdx}: data invalid");
                }
            }
        }
    }

    private static void DumpMarkers(HierarchyFrameDataView frameData, int id, int depth)
    {
        if (depth > 6) return;
        string name = frameData.GetItemName(id);
        float timeMs = frameData.GetItemColumnDataAsFloat(id, HierarchyFrameDataView.columnTotalTime);
        if (name.Contains("Camera.Render") || name.Contains("PlayerLoop") || name.Contains("WaitFor") || name.Contains("Render"))
        {
            Debug.Log($"MARKER_TIMELINE_AFTER [Depth {depth}] {name}: totalTime={timeMs:F3} ms");
        }
        var children = new List<int>();
        frameData.GetItemChildren(id, children);
        foreach (var c in children)
        {
            DumpMarkers(frameData, c, depth + 1);
        }
    }
}
