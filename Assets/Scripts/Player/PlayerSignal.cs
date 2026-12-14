using UnityEngine;

public enum EmissionType
{
    None,
    Torch,
    Radio
}

public class PlayerSignal : MonoBehaviour
{
    [SerializeField] private Torch torch;
    [SerializeField] private Radio radio;

    public Vector3 Position => transform.position;

    public EmissionType Current
    {
        get
        {
            if (radio != null && radio.IsOn)
            {
                return EmissionType.Radio;
            }

            if (torch != null && torch.IsOn)
            {
                return EmissionType.Torch;
            }

            return EmissionType.None;
        }
    }
}
