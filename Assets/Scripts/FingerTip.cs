using UnityEngine;

// A placer sur la petite sphere au bout de chaque manette.
// La manette (gauche/droite) est detectee automatiquement d'apres le parent :
// sous LeftHandAnchor = manette gauche, sous RightHandAnchor = manette droite.
[RequireComponent(typeof(Rigidbody))]
public class FingerTip : MonoBehaviour
{
    [HideInInspector] public OVRInput.Controller controller;

    void Awake()
    {
        string parentName = transform.parent != null ? transform.parent.name : "";
        controller = parentName.Contains("Left") ? OVRInput.Controller.LTouch : OVRInput.Controller.RTouch;

        Rigidbody rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
    }
}