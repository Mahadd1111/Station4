using UnityEngine;

public class PlayerSignal : MonoBehaviour
{
    [SerializeField] private Radio radio;

    public bool IsEmitting => radio != null && radio.IsOn;

    public Vector3 Position => transform.position;
}
