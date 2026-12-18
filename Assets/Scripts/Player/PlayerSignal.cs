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
    [SerializeField] private CharacterController controller;
    [SerializeField] private float movingThreshold = 0.15f;

    public Vector3 Position => transform.position;

    public bool IsMoving
    {
        get
        {
            if (controller == null)
            {
                return false;
            }

            Vector3 flat = controller.velocity;
            flat.y = 0f;

            return flat.sqrMagnitude > movingThreshold * movingThreshold;
        }
    }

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
