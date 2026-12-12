using System.Collections;
using UnityEngine;
using UnityEngine.Events;

// Bouton rouge du pupitre, fait a la main.
// Le collider de cet objet est un trigger : quand un FingerTip (bout de manette) entre dedans,
// on donne un retour visuel + une petite vibration, puis on declenche onPressed.
// La logique "est-ce que l'appui est accepte ?" sera geree par AlarmController (machine a etats).
[RequireComponent(typeof(Collider))]
public class RedButton : MonoBehaviour
{
    [Header("Visuel")]
    public Transform cap;                 // la partie rouge qui s'enfonce
    public Renderer capRenderer;          // son renderer, pour changer la couleur
    public float pressDepth = 0.015f;     // enfoncement en metres
    public Color idleColor = Color.red;
    public Color pressedColor = new Color(1f, 0.7f, 0.7f);

    [Header("Retour haptique du clic")]
    [Range(0f, 1f)] public float clickAmplitude = 0.5f;
    public float clickDuration = 0.08f;

    [Header("Anti-rebond")]
    public float cooldown = 0.5f;         // evite plusieurs appuis en un seul geste

    [Header("Evenement")]
    public UnityEvent onPressed;

    Vector3 capRestPos;
    float lastPressTime = -10f;

    void Awake()
    {
        GetComponent<Collider>().isTrigger = true;
        if (cap != null) capRestPos = cap.localPosition;
        if (capRenderer != null) capRenderer.material.color = idleColor;
    }

    void OnTriggerEnter(Collider other)
    {
        FingerTip tip = other.GetComponent<FingerTip>();
        if (tip == null) return;                                  // ce n'est pas une manette
        if (Time.time - lastPressTime < cooldown) return;         // anti-rebond
        lastPressTime = Time.time;

        StartCoroutine(Feedback(tip.controller));
        onPressed.Invoke();
    }

    IEnumerator Feedback(OVRInput.Controller controller)
    {
        // Enfoncement + couleur
        if (cap != null) cap.localPosition = capRestPos + Vector3.down * pressDepth;
        if (capRenderer != null) capRenderer.material.color = pressedColor;

        // Petit "clic" haptique sur la manette qui a appuye
        OVRInput.SetControllerVibration(1f, clickAmplitude, controller);
        yield return new WaitForSeconds(clickDuration);
        OVRInput.SetControllerVibration(0f, 0f, controller);

        yield return new WaitForSeconds(0.12f);

        // Retour a l'etat normal
        if (cap != null) cap.localPosition = capRestPos;
        if (capRenderer != null) capRenderer.material.color = idleColor;
    }
}