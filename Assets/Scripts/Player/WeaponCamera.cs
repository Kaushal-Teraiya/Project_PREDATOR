using Unity.Mathematics;
using UnityEngine;

public class WeaponCamera : MonoBehaviour
{
    void LateUpdate()
    {
        if (Camera.main == null) return; // no camera tagged MainCamera
        transform.rotation = Quaternion.Euler(Camera.main.transform.eulerAngles.x , transform.eulerAngles.y , 0f);
    }
}
