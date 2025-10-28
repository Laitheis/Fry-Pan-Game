using UnityEngine;
using UnityEngine.Events;

public class PancakeFlipChecker : MonoBehaviour
{
    public UnityEvent<int> onLandingPan;

    public Rigidbody2D pancakeRigidbody;
    public float flipThreshold = 150f;

    bool _inFlight;
    float _accumulatedRotation;
    float _previousAngle;

    const string PAN_COLLIDER_TAG = "Pan";

    void Start()
    {
        if (pancakeRigidbody == null)
            pancakeRigidbody = GetComponent<Rigidbody2D>();
        _previousAngle = transform.eulerAngles.z;
    }

    void Update()
    {
        if (_inFlight)
        {
            float currentAngle = transform.eulerAngles.z;
            float deltaAngle = Mathf.DeltaAngle(_previousAngle, currentAngle);
            if (Mathf.Abs(deltaAngle) < 100f)
                _accumulatedRotation += Mathf.Abs(deltaAngle);
            _previousAngle = currentAngle;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
            if (collision.gameObject.CompareTag(PAN_COLLIDER_TAG))
                  StartFlightRotationTracking();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(PAN_COLLIDER_TAG) && _inFlight)
        {
            int flipCount = EvaluateFlips();
            StopFlightRotationTracking();
            onLandingPan.Invoke(flipCount);
        }
    }

    void StartFlightRotationTracking()
    {
        _inFlight = true;
        _accumulatedRotation = 0f;
        _previousAngle = transform.eulerAngles.z;
    }

    int EvaluateFlips()
    {
        int fullFlips = Mathf.FloorToInt(_accumulatedRotation / 180f);
        float remainder = _accumulatedRotation % 180f;
        if (remainder >= flipThreshold)
            fullFlips += 1;
        Debug.Log($"Совершено {fullFlips} переворотов");
        return fullFlips;
    }

    void StopFlightRotationTracking()
    {
        _inFlight = false;
        _accumulatedRotation = 0f;
    }
}
