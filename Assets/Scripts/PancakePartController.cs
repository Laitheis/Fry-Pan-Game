using System.Collections.Generic;
using UnityEngine;


public class PancakePartController : MonoBehaviour
{
    public const int FLIPS_TO_MAX_FRY = 30;
    public List<SpriteRenderer> FryRs => _fryRs;

    public SpriteRenderer BaseRenderer { get => _baseR; set => _baseR = value; }

    [SerializeField] SpriteRenderer _baseR;
    [SerializeField] Transform _frySpritesContainer;

    [SerializeField] Color _cleanColor;
    [SerializeField] Color _fryColor;

    [SerializeField] Color _cleanStainColor;
    [SerializeField] Color _fryStainColor;


    List<SpriteRenderer> _fryRs = new();

    float _collisionFryMult = 0.07f;
    float _fryState = 0;
    void Awake()
    {
        for (int i = 0; i < _frySpritesContainer.childCount; i++)
        {
            _fryRs.Add(_frySpritesContainer.GetChild(i).GetComponent<SpriteRenderer>());
        }
    }
    private void Update()
    {
        ApplyFryState();
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        _fryState += Time.deltaTime * _collisionFryMult;
    }
    public void SetFryState(float value)
    {
        _fryState = value;
    }
    void ApplyFryState()
    {
        _fryState = Mathf.Clamp01(_fryState);

        float maxFryState = ((float)FlipCounterText.instance.Count) / FLIPS_TO_MAX_FRY;
        if (_fryState > maxFryState)
        {
            _fryState = maxFryState;
        }

        BaseRenderer.color = Color.Lerp(_cleanColor, _fryColor, _fryState);
        foreach (var item in _fryRs)
        {
            item.color = Color.Lerp(_cleanStainColor, _fryStainColor, _fryState); 
        }
        
    }
}
