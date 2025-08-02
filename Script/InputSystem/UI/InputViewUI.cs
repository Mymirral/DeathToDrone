using UnityEngine;
using UnityEngine.UI;


public enum InputAxis
{
    AIL,
    ELE,
    THR,
    RUD
}
public class InputViewUI : MonoBehaviour
{
    public RectTransform stick;

    public InputAxis Xinput;
    public InputAxis Yinput;

    Vector2 boundary;

    private void Start()
    {
        var background = GetComponent<RectTransform>();

        // 初始化摇杆位置
        if (stick != null)
        {
            stick.anchoredPosition = Vector2.zero; // 将摇杆置于中心
        }

        // 计算区域
        Vector2 backSize = background.sizeDelta;
        Vector2 stickSize = stick.sizeDelta;
        boundary = new Vector2(
            (backSize.x - stickSize.x) / 2,
            (backSize.y - stickSize.y) / 2
        );
    }

    private void Update()
    {
        //输入是-1 ~ 1
        //摇杆所在位置就是 就是输入作为比例+
        var stickPos = new Vector2(boundary.x * SetInput(Xinput), boundary.y * SetInput(Yinput));
        stick.anchoredPosition = stickPos;
    }

    float SetInput(InputAxis axis)
    {
        switch (axis)
        {
            case InputAxis.AIL: return DroneInput.AIL;
            case InputAxis.ELE: return DroneInput.ELE;
            case InputAxis.THR: return DroneInput.THR;
            case InputAxis.RUD: return DroneInput.RUD;
            default:
                return 0f;
        }
    }
}
