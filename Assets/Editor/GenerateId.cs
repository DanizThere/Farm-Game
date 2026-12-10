using System;
using UnityEditor;
using UnityEngine;

public class GenerateId : MonoBehaviour
{
    [MenuItem("Tools/Generate/Id")]
    private static void GenerateIds()
    {
        var guid = Guid.NewGuid().ToString();
        EditorGUIUtility.systemCopyBuffer = guid;
        Debug.Log($"{guid} was clipboarded");
    }
}
