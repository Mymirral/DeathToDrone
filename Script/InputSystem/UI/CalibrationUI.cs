using System.Collections.Generic;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine;
using System.Linq;
using System.Collections;
using TMPro;
using System;

/// <summary>
/// 控制器校准，配置保存
/// </summary>
public class CalibrationUI : MonoBehaviour
{
    // UI
    public ControllerSelectorUI selector;  // 选择的控制器
    public List<TMP_Dropdown> axisDropdowns; // 每个通道的下拉
    public List<Slider> inputPreviews;   // 滑块
    public List<Toggle> invertToggles;   // 反转

    // UI页面的配置
    List<AxisCalibrationData> axisConfigs = new();

    // 关键 ： 可用轴名称 => 这个轴的数据
    Dictionary<string, InputControl> availableAxes;

    void Start()
    {
        availableAxes = FPVInputSystem.Instance.AxisConfigs.availableAxes;
        selector = FPVInputSystem.Instance.selectorUI;

        selector.OnSelectChange += RefreshAvailableAxes;
    }

    void Update()
    {
        // 更新预览滑块值
        for (int i = 0; i < axisConfigs.Count; i++)
        {
            var axis = axisConfigs[i];
            if (availableAxes.TryGetValue(axis.axisName, out var control) && control is AxisControl ac)
            {
                float val = ac.ReadValue();
                if (axis.inverted) val *= -1;
                inputPreviews[i].value = val;
            }
        }
    }

    //刷新控制器中可用的轴
    public void RefreshAvailableAxes(object sender, EventArgs e)
    {
        var device = selector.SelectedDevice;
        //选择的控制器
        if (device == null) return;

        //清除原来的数据
        availableAxes.Clear();
        axisConfigs.Clear();

        //控制器每个轴添加到字典中
        foreach (var ctrl in device.allControls)
        {
            if (ctrl is AxisControl axis && ctrl is not ButtonControl)
            {
                availableAxes[ctrl.name] = ctrl;    //名字对应控制器
            }
        }

        foreach (var dropdown in axisDropdowns)
        {
            dropdown.ClearOptions();
            dropdown.AddOptions(availableAxes.Keys.ToList());
        }

        // 初始生成对应结构
        string[] names = {  "AIL", "ELE", "THR", "RUD" };

        for (int i = 0; i < 4; i++)
        {
            axisConfigs.Add(new AxisCalibrationData
            {
                controlName = names[i],
                axisName = axisDropdowns[i].options[0].text,
                min = -1,
                max = 1,
                center = 0,
                inverted = false
            });

            int index = i; // lambda闭包
            axisDropdowns[i].onValueChanged.AddListener(idx =>
            {
                axisConfigs[index].axisName = axisDropdowns[index].options[idx].text;
            });

            invertToggles[i].onValueChanged.AddListener(state =>
            {
                axisConfigs[index].inverted = state;
            });

            inputPreviews[i].onValueChanged.AddListener(idx =>
            {
                inputPreviews[index].value = (availableAxes[axisConfigs[index].axisName] as AxisControl).ReadValue();
                inputPreviews[index].maxValue = axisConfigs[index].max;
                inputPreviews[index].minValue = axisConfigs[index].min;
            });
        }
    }

    //将目前配置的轴显示到预览的UI上
    public void ShowUsedConfig()
    {
        //已经配置的Config
        //不可以这样写，会导致引用传递
        //List<AxisCalibrationData> config  = FPVInputSystem.Instance.AxisConfigs.axisConfig;

        axisConfigs.Clear();

        if (!FPVInputSystem.Instance.AxisConfigs.isLoaded) return;

        axisConfigs = FPVInputSystem.Instance.AxisConfigs.CloneConfig();

        for (int i = 0; i < 4; i++)
        {
            //下拉框
            axisDropdowns[i].value = axisDropdowns[i].options.FindIndex(option => option.text == axisConfigs[i].axisName);

            //滑条
            inputPreviews[i].maxValue = axisConfigs[i].max;
            inputPreviews[i].minValue = axisConfigs[i].min;
            inputPreviews[i].value = (availableAxes[axisConfigs[i].axisName] as AxisControl).ReadValue();

            //反转按钮
            invertToggles[i].isOn = axisConfigs[i].inverted;
        }
    }

    //启动校准协程
    public void StartCalibration(int index)
    {
        StartCoroutine(CalibrateRoutine(index));
    }

    //协程，进行校准操作
    private IEnumerator CalibrateRoutine(int index)
    {
        Debug.Log($"开始校准 {axisConfigs[index].controlName}，请操作...");
        float min = float.MaxValue, max = float.MinValue, total = 0f;
        int count = 0;

        var ctrlname = axisConfigs[index].axisName;
        var control = availableAxes[ctrlname] as AxisControl;

        for (float t = 0; t < 2f; t += Time.deltaTime)
        {
            float val = control.ReadValue();
            min = Mathf.Min(min, val);
            max = Mathf.Max(max, val);

            inputPreviews[index].maxValue = max;
            inputPreviews[index].minValue = min;

            total += val;
            count++;
            yield return null;
        }

        axisConfigs[index].min = min;
        axisConfigs[index].max = max;
        axisConfigs[index].center = total / count;

        

        Debug.Log($"完成：min={min:F2}, max={max:F2}, center={axisConfigs[index].center:F2}");
    }

    //保存校准配置文件
    public void SaveCalibration()
    {
        string json = JsonUtility.ToJson(new AxisCalibrationWrapper { controllerName = selector.SelectedDevice.displayName, axes = axisConfigs }, true);
        System.IO.File.WriteAllText(Application.persistentDataPath + "/controller_config.json", json);
        Debug.Log("已保存配置：" + Application.persistentDataPath);
    }

    //应用设置好的配置文件
    public void ApplyCalibration()
    {
        SaveCalibration();
        FPVInputSystem.Instance.AxisConfigs.LoadConfig();
    }

    public void ClearSettingConfig()
    {
        axisConfigs.Clear();
    }
}
