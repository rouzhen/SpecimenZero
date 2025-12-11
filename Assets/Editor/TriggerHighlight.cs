using UnityEngine;
using UnityEditor;

[InitializeOnLoad]
public class TriggerHighlight
{
    static TriggerHighlight()
    {
        SceneView.duringSceneGui += HighlightTriggers;
    }

    private static void HighlightTriggers(SceneView sceneView)
    {
        Handles.color = Color.red;

        foreach (var col in GameObject.FindObjectsOfType<Collider2D>())
        {
            if (col.isTrigger)
            {
                var bounds = col.bounds;
                Handles.DrawWireCube(bounds.center, bounds.size);
            }
        }
    }
}
