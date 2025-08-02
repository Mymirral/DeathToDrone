using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 统一替换项目中所有字体 -- TMP
/// </summary>
public class FontReplacer : EditorWindow
{
    TMP_FontAsset newFont;

    [MenuItem("Tools/替换字体")]
    public static void ShowWindow()
    {
        //生成窗口
        GetWindow<FontReplacer>("替换字体工具");
    }

    void OnGUI()
    {
        //绘制GUI，
        GUILayout.Label("替换当前场景内所有 Text 字体", EditorStyles.boldLabel);

        //绘制拖入的东西
        newFont = (TMP_FontAsset)EditorGUILayout.ObjectField("目标字体", newFont, typeof(TMP_FontAsset), false);

        //绘制按钮
        if (GUILayout.Button("开始替换"))
        {
            ReplaceFontsInScene();
        }
    }

    /// <summary>
    /// 替换当前场景内所有 Text 字体
    /// </summary>
    void ReplaceFontsInScene()
    {
        if (newFont == null)
        {
            Debug.LogError("你还没指定字体！");
            return;
        }

        int count = 0;
        TMP_Text[] texts = FindObjectsOfType<TMP_Text>(true); // true 代表包含未激活对象
        foreach (var t in texts)
        {
            Undo.RecordObject(t, "Replace Font");
            t.font = newFont;
            EditorUtility.SetDirty(t);  //通知Editor 组件被更改
            count++;
        }

        Debug.Log($"替换完成，共更新了 {count} 个 Text。");
    }
}
