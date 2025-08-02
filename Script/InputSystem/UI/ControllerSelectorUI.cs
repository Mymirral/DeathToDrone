using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;


/// <summary>
/// 用来选择控制器的组件
/// </summary>
public class ControllerSelectorUI : MonoBehaviour
{
    //UI
    public TMP_Dropdown deviceDropdown; //下拉
    public Button refreshButton;    //刷新按钮
    public TMP_Text selectedDeviceText; //选择的控制器名称

    private List<InputDevice> gamepadDevices = new List<InputDevice>();


    public event EventHandler OnSelectChange;
    private InputDevice _selectedDevice;
    public InputDevice SelectedDevice
    {
        get => _selectedDevice;
        private set
        {
            _selectedDevice = value;
            OnSelectChange?.Invoke(this, EventArgs.Empty);
        }
    }

    void Start()
    {
        //添加按钮事件
        refreshButton.onClick.AddListener(RefreshDeviceList);
        deviceDropdown.onValueChanged.AddListener(OnDeviceSelected);

        //刷新列表
        RefreshDeviceList();
    }

    public void RefreshDeviceList()
    {
        //将可用设备转为列表
        gamepadDevices = InputSystem.devices
            .Where(d => d is Gamepad || d is Joystick) // 支持多种设备
            .ToList();

        //添加到下拉框
        deviceDropdown.ClearOptions();
        deviceDropdown.AddOptions(gamepadDevices.Select(d => d.displayName).ToList());

        if (gamepadDevices.Count > 0)
        {
            deviceDropdown.value = 0;
            OnDeviceSelected(0);
        }
        else
        {
            selectedDeviceText.text = "No Devices";
        }
    }

    //选择下标为 index 的控制器
    void OnDeviceSelected(int index)
    {
        if (index < 0 || index >= gamepadDevices.Count) return;

        SelectedDevice = gamepadDevices[index];
        selectedDeviceText.text = $"{SelectedDevice.displayName}";
        Debug.Log($"选择控制器：{SelectedDevice.name}");
    }

    public void ShowUsedDevice()
    {
        deviceDropdown.value = deviceDropdown.options.FindIndex(device => device.text == FPVInputSystem.Instance.AxisConfigs.controllerName);
    }
}
