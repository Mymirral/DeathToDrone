using System.Collections.Generic;
using UnityEngine;


//四个轴的配置集合，方便保存为json格式读取
[System.Serializable]
public class AxisCalibrationWrapper
{
    public string controllerName;           //控制器名称
    public List<AxisCalibrationData> axes;  //配置好的轴列表
}
