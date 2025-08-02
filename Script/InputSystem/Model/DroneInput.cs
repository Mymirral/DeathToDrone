using Mono.Cecil;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

//静态类，用于获取输入
public static class DroneInput
{
    //  index 0:AIL
    //  index 1:ELE
    //  index 2:THR
    //  index 3:RUD
    public static float GetAxis(int index)
    {
        //从配置文件中你直接获取

        var Configs = FPVInputSystem.Instance.AxisConfigs;

        if(!Configs.isLoaded) return 0f;

        var config = Configs.axisConfig[index];

        if (config.controlName == null)
        {
            Debug.LogWarning($"{index}轴还没有配置，请先校准控制器");
            return 0f;
        }

        if (!Configs.availableAxes.TryGetValue(config.axisName, out var ctrl))
        {
            Debug.LogWarning($"Axis '{config.axisName}' 在可用轴中不存在");
            return 0f;
        }
        if (ctrl is not AxisControl axis)
            return 0f;

        float val = axis.ReadValue();

        // 应用校准与反转
        // 归一化
        // 1. 映射到 0 - 1 区间， 则中心为0.5
        // 2. x2 - 1 ,区间变成 -1 ~ 1， 中心为0

        val = Mathf.InverseLerp(config.min, config.max, val) * 2f - 1f;
        if (config.inverted) val *= -1f;

        return val;
    }

    public static float AIL => GetAxis(0);
    public static float ELE => GetAxis(1);
    public static float THR => GetAxis(2);
    public static float RUD => GetAxis(3);
 
}
