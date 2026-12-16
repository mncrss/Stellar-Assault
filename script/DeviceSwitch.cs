using UnityEngine;

public class DeviceSwitch : MonoBehaviour
{
    public GameObject pcGroup;
    public GameObject phoneGroup;

    void OnEnable()
    {
        bool phone = Application.isMobilePlatform
            || SystemInfo.deviceType == DeviceType.Handheld
            || Screen.width < Screen.height;

        pcGroup.SetActive(!phone);
        phoneGroup.SetActive(phone);
    }
}