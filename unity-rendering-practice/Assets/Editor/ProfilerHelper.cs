using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class ProfilerHelper
{
    public static void InspectProfilerAPI()
    {
        Debug.Log("Inspecting Profiler APIs:");
        var assembly = typeof(EditorWindow).Assembly;
        var profilerWindowType = assembly.GetType("UnityEditor.ProfilerWindow");
        if (profilerWindowType != null)
        {
            Debug.Log("ProfilerWindow found: " + profilerWindowType.FullName);
            foreach (var m in profilerWindowType.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static))
            {
                if (m.Name.Contains("Load") || m.Name.Contains("Frame") || m.Name.Contains("Record") || m.Name.Contains("Save"))
                    Debug.Log("ProfilerWindow method: " + m.Name);
            }
        }
        var profilerDriverType = assembly.GetType("UnityEditorInternal.ProfilerDriver");
        if (profilerDriverType != null)
        {
            Debug.Log("ProfilerDriver found: " + profilerDriverType.FullName);
            foreach (var m in profilerDriverType.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static))
            {
                if (m.Name.Contains("Load") || m.Name.Contains("Frame") || m.Name.Contains("Profile") || m.Name.Contains("Save"))
                    Debug.Log("ProfilerDriver method: " + m.Name);
            }
        }
    }
}
