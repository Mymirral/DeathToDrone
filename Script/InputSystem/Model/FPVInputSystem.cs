using UnityEngine;
using UnityEngine.InputSystem;

public class FPVInputSystem : MonoBehaviour
{
    public static FPVInputSystem Instance;

    public ControllerSelectorUI selectorUI;
    public CalibrationUI calibrationUI;

    public AxisManager AxisConfigs;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        AxisConfigs = new AxisManager();
    }

    private void Start()
    {
        InputSystem.onDeviceChange += OnDeviceChange;
        InputSystem.Update();
    }

    //有设备插拔的时候
    void OnDeviceChange(InputDevice device, InputDeviceChange change)
    {

        switch (change)
        {
            case InputDeviceChange.Added:
                Debug.Log(device.displayName + "已连接！");
                //重新加载配置文件,如果是原来保存的配置，直接应用
                AxisConfigs.isLoaded = AxisConfigs.LoadConfig() && AxisConfigs.LoadAxesDic();
                // 刷新设备列表，同时也会刷新该设备的可用轴
                selectorUI.RefreshDeviceList();


                //更新UI中选择的配置
                selectorUI.ShowUsedDevice();
                calibrationUI.ShowUsedConfig();

                break;

            case InputDeviceChange.Removed:

                //如果断开的设备是目前配置使用的设备
                if (device.displayName == AxisConfigs.controllerName) 
                {
                    //配置加载状态 => 否
                    AxisConfigs.isLoaded = false;
                }

                //如果设置里面UI中选择的就是断开的设备
                if(calibrationUI.selector.SelectedDevice == device)
                {
                    calibrationUI.ClearSettingConfig();
                }
                Debug.Log(device.displayName + "断开了！");
                break;
        }

    }
}
