using GameTest;
using UnityEditor;
using UnityEngine;

namespace Raccoon.Editor
{
    [CustomEditor(typeof(TestSave))]
    public class TestSaveEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            // 先绘制默认的组件属性
            base.OnInspectorGUI();

            // 获取目标组件实例
            TestSave myComponent = (TestSave)target;

            // 添加一个按钮
            if (GUILayout.Button("Save"))
            {
                // 在这里编写按钮点击时要执行的操作
                Debug.Log($"save data: {myComponent.SaveContent}");
                myComponent.Save();
            }
        }
    }
}