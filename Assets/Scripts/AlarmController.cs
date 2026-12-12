using UnityEngine;
using TMPro;

// Chef d'orchestre du TP Alarme (version sans teleportation).
// - Machine a etats : Idle -> Alarm -> Resolved
// - Une seule horloge : t = Time.time - alarmStartTime, calcule UNE fois par frame dans Update(),
//   et la meme enveloppe e(t) pilote la lumiere, l'emission, la vibration et la sirene.
// - Les entrees hors etat sont ignorees (2e appui sur le rouge, vert avant l'alarme...).
public class AlarmController : MonoBehaviour
{
    public enum State { Idle, Alarm, Resolved }

    [Header("Etat (lecture seule)")]
    [SerializeField] State state = State.Idle;

    [Header("Lumiere")]
    public Light alarmLight;
    public float maxLightIntensity = 5f;
    public Renderer lampRenderer;      // le gyrophare (materiau avec Emission cochee)
    [ColorUsage(false, true)] public Color emissionColor = new Color(4f, 0f, 0f);

    [Header("Vibration (les deux manettes)")]
    [Range(0f, 1f)] public float maxHapticAmplitude = 0.8f;   // jamais 100 % en continu

    [Header("Sirene")]
    public AudioClip sirenClip;        // AlarmSiren.wav
    [Range(0f, 1f)] public float maxVolume = 0.7f;

    [Header("Horloge unique")]
    [Min(0.34f)] public float period = 1f;                    // >= 0.34 s : au plus 3 flashs/s
    [Range(0.1f, 0.9f)] public float dutyCycle = 0.5f;
    [Range(-0.3f, 0.3f)] public float hapticOffset = 0f;      // partie 04 : seuil de perception

    [Header("Guidance (optionnel)")]
    public TMP_Text[] guidanceTexts;

    float alarmStartTime;
    Material lampMat;
    AudioSource siren;
    static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

    void Start()
    {
        if (lampRenderer != null)
        {
            lampMat = lampRenderer.material;
            lampMat.EnableKeyword("_EMISSION");
        }

        // Sirene creee automatiquement (son 2D : toujours audible)
        siren = gameObject.AddComponent<AudioSource>();
        siren.clip = sirenClip;
        siren.loop = true;
        siren.playOnAwake = false;
        siren.spatialBlend = 0f;
        if (sirenClip == null) Debug.LogWarning("[Alarm] Siren Clip vide : pas de sirene");

        ApplyEnvelope(0f, 0f);
        SetGuidance("Appuyez sur le BOUTON ROUGE\npour lancer l'alerte");
    }

    void Update()
    {
        if (state != State.Alarm) return;

        // B (manette droite) arrete aussi l'alarme
        if (OVRInput.GetDown(OVRInput.Button.Two, OVRInput.Controller.RTouch))
        {
            Acknowledge();
            return;
        }

        // UNE seule horloge pour tous les sens
        float t = Time.time - alarmStartTime;
        ApplyEnvelope(Envelope(t), Envelope(t - hapticOffset));
    }

    // e(t) : onde carree (page 17 du TP)
    float Envelope(float t)
    {
        if (t < 0f) return 0f;
        float phase = (t % period) / period;
        return phase < dutyCycle ? 1f : 0f;
    }

    void ApplyEnvelope(float eLight, float eHaptic)
    {
        if (alarmLight != null) alarmLight.intensity = eLight * maxLightIntensity;
        if (lampMat != null) lampMat.SetColor(EmissionId, emissionColor * eLight);
        if (siren != null) siren.volume = eLight * maxVolume;
        OVRInput.SetControllerVibration(1f, eHaptic * maxHapticAmplitude, OVRInput.Controller.LTouch);
        OVRInput.SetControllerVibration(1f, eHaptic * maxHapticAmplitude, OVRInput.Controller.RTouch);
    }

    // ---------- Boutons ----------

    // RedButton > On Pressed
    public void OnRedButtonPressed()
    {
        if (state == State.Alarm)          // pendant l'alarme : ignore. Apres l'arret : on peut relancer.
        {
            Debug.Log($"[Alarm] Bouton rouge ignore (etat = {state})");
            return;
        }
        state = State.Alarm;
        alarmStartTime = Time.time;
        siren.Play();
        ApplyEnvelope(Envelope(0f), Envelope(-hapticOffset));   // tout demarre dans la meme frame
        SetGuidance("ALARME !\nAllez au BOUTON VERT\npour arrêter l'alarme");
        Debug.Log("[Alarm] Demarree");
    }

    // GreenButton > On Pressed (et touche B)
    public void Acknowledge()
    {
        if (state != State.Alarm)
        {
            Debug.Log($"[Alarm] Bouton vert ignore (etat = {state})");
            return;
        }
        state = State.Resolved;
        siren.Stop();
        ApplyEnvelope(0f, 0f);                     // tout s'arrete dans la meme frame
        SetGuidance("Alarme arrêtée\nAppuyez sur le BOUTON ROUGE\npour relancer");
        Debug.Log("[Alarm] Arretee");
    }

    void SetGuidance(string msg)
    {
        if (guidanceTexts == null) return;
        foreach (var txt in guidanceTexts)
            if (txt != null) txt.text = msg;
    }

    void OnDisable()
    {
        OVRInput.SetControllerVibration(0f, 0f, OVRInput.Controller.LTouch);
        OVRInput.SetControllerVibration(0f, 0f, OVRInput.Controller.RTouch);
        if (siren != null) siren.Stop();
    }
}