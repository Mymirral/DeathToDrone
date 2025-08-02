using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class SwitchActiveState : MonoBehaviour
{
    public GameObject[] targetUI; // 目标UI对象
    private void Start()
    {
        GetComponent<Button>().onClick.AddListener(Switch);
    }

    void Switch()
    {
        foreach(var obj in targetUI)
        {
            obj.SetActive(!obj.activeSelf);
        }
        
    }
}
