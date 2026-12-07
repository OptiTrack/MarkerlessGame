using UnityEngine;
using UnityEngine.Events;

public class PhysicalButton : MonoBehaviour, IHitResponder
{
    public UnityEvent physicalButtonPressed;
    [SerializeField] private float globalCooldown = 1.0f;

    private float cooldownUntil = 0f;

    public bool IsInteractable { get; private set; } = true;

    public void SetInteractable(bool interactable)
    {
        IsInteractable = interactable;
    }


    private void OnEnable()
    {
        GameEventBus.Subscribe<ButtonHit>(OnButtonHit);
    }

    private void OnDisable()
    {
        GameEventBus.Unsubscribe<ButtonHit>(OnButtonHit);
    }


    public void OnPress()
    {
        if (Time.time < cooldownUntil)
        {
            Debug.Log($"{gameObject.name} is on cooldown!");
            return;
        }

        Debug.Log($"{gameObject.name}: Button Pressed!");

        // Notify every physical button that a button was pressed
        GameEventBus.Raise(new ButtonHit
        {
            buttonName = gameObject.name,
            cooldownDuration = globalCooldown

        });

        physicalButtonPressed.Invoke();
    }

    private void OnButtonHit(ButtonHit context)
    {
        cooldownUntil = Time.time + context.cooldownDuration;

        Debug.Log(
            $"{gameObject.name}: Cooldown started by {context.buttonName}"
        );
    }

    public void HandleHit(HitContext context)
    {
        if (!IsInteractable)
            return;
        OnPress();
    }
}
