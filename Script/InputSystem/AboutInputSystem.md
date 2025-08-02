
# 输入系统

## 数据-数据层
### AxisCalibrationData 

* AxisCalibrationData 是四个轴的数据
	- `controlName`    这个轴对应 => RUD, AIL, THR, ELE
	- `axisName`       这个轴的名称
	- `min, max center` 最小值、最大值和中心值
	- `inverted`       是否反转


### CalibrationWrapper
* CalibrationWrapper  方便储存为JSON的数据结构
	- `List<AxisCalibrationData>` 包含四个轴的 AxisCalibrationData
	- `controllerName` 控制器的名称

## 模型-中间层

### FPVInputSystem

* 单例模式，提供对输入系统的访问
* 连接UI和数据层

### AxisManager

* 操作的管理器
* 当前的控制器
* 当前控制器中可用的轴
* 当前控制器中的保存的轴

### DroneInput

* 静态类，提供四个输入的API
* 通过 AxisManager 获取当前控制器的轴数据
* 输出四个轴的值

## UI



## 说明：
