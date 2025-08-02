using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.iOS;

/// <summary>
/// 控制器配置，包含配置的轴与可用轴的字典
/// </summary>
public class AxisManager
{
    public bool isLoaded = false;                           // 是否已加载配置
    public string controllerName;                           // 控制器名称
    public List<AxisCalibrationData> axisConfig;            // 轴配置列表
    public Dictionary<string, InputControl> availableAxes;  // 可用轴字典

    private InputDevice selectedDevice;

    // 构造函数，初始化轴配置和可用轴字典
    public AxisManager()
    {
        axisConfig = new List<AxisCalibrationData>()
        {
            new AxisCalibrationData(),  // AIL
            new AxisCalibrationData(),  // ELE
            new AxisCalibrationData(),  // THR
            new AxisCalibrationData()   // RUD
        };

        availableAxes = new Dictionary<string, InputControl>();

        //加载的配置，同时必须保证能够获取到配置上控制器可用轴
        isLoaded = LoadConfig() && LoadAxesDic();
    }

    public List<AxisCalibrationData> CloneConfig()
    {
        var clone = new List<AxisCalibrationData>();
        foreach (var item in axisConfig)
        {
            clone.Add(new AxisCalibrationData
            {
                controlName = item.controlName,
                axisName = item.axisName,
                center = item.center,
                max = item.max,
                min = item.min,
                inverted = item.inverted
            });
        }
        return clone;
    }


    public bool LoadConfig()
    {
        // 检查配置文件是否存在
        string path = Application.persistentDataPath + "/controller_config.json";
        if (!System.IO.File.Exists(path))
        {
            Debug.LogWarning("配置文件不存在，跳过加载");
            return false;
        }

        // 读取配置文件内容
        string json = System.IO.File.ReadAllText(path);

        // 反序列化 JSON 数据
        var wrapper = JsonUtility.FromJson<AxisCalibrationWrapper>(json);

        // 检查反序列化结果是否有效
        if (wrapper == null || wrapper.axes == null)
        {
            Debug.LogWarning("配置文件格式错误");
            return false;
        }

        controllerName = wrapper.controllerName;
        selectedDevice = InputSystem.devices.FirstOrDefault(d => d.displayName == controllerName);

        //  更新ConfigAsset配置列表
        for (int i = 0; i < wrapper.axes.Count && i < axisConfig.Count; i++)
        {
            var loaded = wrapper.axes[i];
            var config = axisConfig[i];

            config.controlName = loaded.controlName;
            config.axisName = loaded.axisName;
            config.min = loaded.min;
            config.max = loaded.max;
            config.center = loaded.center;
            config.inverted = loaded.inverted;
        }

        Debug.Log("已加载配置文件");

        return true;
    }

    public bool LoadAxesDic()
    {
        var device = selectedDevice;
        //选择的控制器
        if (device == null) return false;

        //清除原有轴
        availableAxes.Clear();

        //控制器每个轴添加到字典中
        foreach (var ctrl in device.allControls)
        {
            if (ctrl is AxisControl axis && ctrl is not ButtonControl)
            {
                availableAxes[ctrl.name] = ctrl;    //名字对应控制器
            }
        }

        return true;
    }
}
