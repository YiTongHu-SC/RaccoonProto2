using Raccoon.Core;
using UnityEditor;
using UnityEngine;

namespace Raccoon.Editor
{
    [CustomEditor(typeof(PlaceVFX))]
    public class PlaceVfxEditor : UnityEditor.Editor
    {
        private PlaceVFX _placeVFX;

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            _placeVFX = (PlaceVFX)target;
            if (!_placeVFX.IsLoop)
            {
                // Ensure the label and the value are on the same line
                EditorGUILayout.BeginHorizontal();

                // A label that says "b" (change b to B if you want it uppercase like default) and restricts its length.
                EditorGUILayout.LabelField("LifeTime", GUILayout.MaxWidth(100));
                // You can change 50 to any other value

                // Show and save the value of b
                _placeVFX.LifeTime = EditorGUILayout.FloatField(_placeVFX.LifeTime);
                // If you would like to restrict the length of the int field, replace the above line with this one:
                // script.b = EditorGUILayout.IntField(script.b, GUILayout.MaxWidth(50)); // (or any other value other than 50)

                EditorGUILayout.EndHorizontal();
            }
        }
    }
}