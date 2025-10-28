using UnityEngine;

public class FryingPanController : MonoBehaviour
{
    public HingeJoint2D hinge;

    public float raiseForce = 100f;

    public KeyCode activationKey = KeyCode.Space;

    JointMotor2D _motor;

    //HACK
    [SerializeField] GridParticleSpawner _fryParticleSpawner;
    void Start()
    {
        if (hinge == null)
            hinge = GetComponent<HingeJoint2D>();

        _motor = hinge.motor;
        hinge.useMotor = true;
    }

    void Update()
    {
        bool keyPressed = false;

        if (Application.isMobilePlatform)
        {
            keyPressed = Input.touchCount != 1;
        }
        else
        {
            keyPressed = Input.GetKey(activationKey);
        }

        if (keyPressed)
        {
            _motor.motorSpeed = raiseForce;
            _fryParticleSpawner.ClearAll();
        }
        else
        {
            _motor.motorSpeed = -raiseForce;
        }

        // Обновляем настройки мотора в компоненте
        hinge.motor = _motor;
    }
}
