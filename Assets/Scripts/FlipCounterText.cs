using TMPro;
using UnityEngine;

public class FlipCounterText : MonoBehaviour
{
    public static FlipCounterText instance;
    [SerializeField] TMP_Text _text;
    [SerializeField] PancakeFlipChecker _flipChecker;
    [SerializeField] PrefabSpawner2D _pancakeSpawner;
    int _count = 0;

    public int Count { get => _count; set => _count = value; }
    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        _flipChecker.onLandingPan.AddListener((flips) => Count += flips);
        _pancakeSpawner.onSpawn.AddListener(
            (go) =>
            {
                _flipChecker = go.transform.Find("PancakePart2").GetComponent<PancakeFlipChecker>();
                _flipChecker.onLandingPan.RemoveAllListeners();
                _flipChecker.onLandingPan.AddListener((flips) => Count += flips);
                Count = 0;
            }
        );
    }
    private void Update()
    {
        _text.text = Count.ToString();
    }
}