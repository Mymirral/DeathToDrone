

/// <summary>
/// 单个轴的校准数据
/// </summary>
[System.Serializable]
public class AxisCalibrationData
{
    public string controlName;  // 这个轴对应 => RUD, AIL, THR, ELE
    public string axisName;     // 这个轴的名称
    public float min, max, center;  // 最小值、最大值和中心值
    public bool inverted;       // 是否反转该轴的输入
}
