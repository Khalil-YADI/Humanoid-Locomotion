using UnityEditor.Rendering; // À retirer pour le build
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Walker : MonoBehaviour
{
    [Header("Paramètres Généraux")]
    public float walkSpeed = 1f;

    [Header("Cibles (Positions)")]
    public Transform leftFootTarget;
    public Transform rightFootTarget;
    public Transform leftArmTarget;
    public Transform rightArmTarget;
    
    [Header("Bassin / Corps")]
    public Transform bodyTarget; 

    [Header("Bassin / Torse (Rotations)")]
    public Transform bodyRotationTarget; 
    public AnimationCurve bodyRotationCurve; // Twist (Y)
    public Vector3 rotationAxis = new Vector3(0, 1, 0);
    [Space]
    public AnimationCurve bodySwayCurve;     // Inclinaison latérale (Z)
    public Vector3 swayAxis = new Vector3(0, 0, 1);
    [Space]
    public AnimationCurve bodyPitchCurve;    // NOUVEAU : Inclinaison vers l'avant (X)
    public Vector3 pitchAxis = new Vector3(1, 0, 0);

    [Header("Cheville / Ankle (Rotation)")]
    public Transform LeftAnkleRotationTarget; 
    public Transform RightAnkleRotationTarget; 
    public AnimationCurve AnkleRotationCurve; 
    public Vector3 rotationAnkleAxis = new Vector3(1, 0, 0);

    [Header("Toes (Rotation)")]
    public Transform LeftToeRotationTarget; 
    public Transform RightToeRotationTarget; 
    public AnimationCurve ToeRotationCurve; 
    public Vector3 rotationToeAxis = new Vector3(1, 0, 0);

    [Header("Curves")]
    public AnimationCurve horizontalCurve;
    public AnimationCurve verticalCurve;
    public AnimationCurve horizontalArmCurve;
    public AnimationCurve verticalArmCurve;
    public AnimationCurve lateralArmCurve;
    public AnimationCurve bodyVerticalCurve; 
    public AnimationCurve bodyHorizontalCurve; 

    private Vector3 leftTargetOffset;
    private Vector3 rightTargetOffset;
    private Vector3 leftArmTargetOffset;
    private Vector3 rightArmTargetOffset;
 
    private Vector3 bodyTargetOffset; 
    private Quaternion bodyRotationInitialRotation; 
    private Quaternion LeftAnkleRotationInitialRotation; 
    private Quaternion RightAnkleRotationInitialRotation; 
    private Quaternion LeftToeRotationInitialRotation; 
    private Quaternion RightToeRotationInitialRotation;

    void Start()
    {
        leftTargetOffset = leftFootTarget.localPosition;
        rightTargetOffset = rightFootTarget.localPosition;
        leftArmTargetOffset = leftArmTarget.localPosition;
        rightArmTargetOffset = rightArmTarget.localPosition;
        
        if (bodyTarget != null) bodyTargetOffset = bodyTarget.localPosition;
        if (bodyRotationTarget != null) bodyRotationInitialRotation = bodyRotationTarget.localRotation;
        
        if (LeftAnkleRotationTarget != null) LeftAnkleRotationInitialRotation = LeftAnkleRotationTarget.localRotation;
        if (RightAnkleRotationTarget != null) RightAnkleRotationInitialRotation = RightAnkleRotationTarget.localRotation;

        if (LeftToeRotationTarget != null) LeftToeRotationInitialRotation = LeftToeRotationTarget.localRotation;
        if (RightToeRotationTarget != null) RightToeRotationInitialRotation = RightToeRotationTarget.localRotation;
    }

    void Update()
    {
        float t = Time.time * walkSpeed;

        // --- 1. Mouvement des pieds ---
        leftFootTarget.localPosition = leftTargetOffset +
            Vector3.forward * horizontalCurve.Evaluate(t) + 
            Vector3.up * verticalCurve.Evaluate(t + 0.5f);

        rightFootTarget.localPosition = rightTargetOffset +
            Vector3.forward * horizontalCurve.Evaluate(t - 1f) + 
            Vector3.up * verticalCurve.Evaluate(t - 0.5f);

        // --- 2. Mouvement des bras (En Diagonale) ---
        // Le bras gauche lit X et Y en même temps (t)
        leftArmTarget.localPosition = leftArmTargetOffset +
            Vector3.forward * horizontalArmCurve.Evaluate(t - 1) + 
            Vector3.up * verticalArmCurve.Evaluate(t - 1) + 
            Vector3.right * -lateralArmCurve.Evaluate(t - 1);

        // Le bras droit lit X et Y en même temps (t - 0.5f)
        rightArmTarget.localPosition = rightArmTargetOffset +
            Vector3.forward * horizontalArmCurve.Evaluate(t) + 
            Vector3.up * verticalArmCurve.Evaluate(t) +
            Vector3.right * lateralArmCurve.Evaluate(t);

        // --- 3. Mouvement vertical du bassin (Body) ---
        if (bodyTarget != null)
        {
            bodyTarget.transform.localPosition = bodyTargetOffset +
                this.transform.InverseTransformVector(bodyTarget.up) * bodyVerticalCurve.Evaluate(t) +
                this.transform.InverseTransformVector(bodyTarget.right) * bodyHorizontalCurve.Evaluate(t);
        }

        // --- 4. Rotations du torse/bassin (Twist + Sway + Pitch) ---
        if (bodyRotationTarget != null)
        {
            Quaternion twistRotation = Quaternion.AngleAxis(bodyRotationCurve.Evaluate(t), rotationAxis);
            Quaternion swayRotation = Quaternion.AngleAxis(bodySwayCurve.Evaluate(t), swayAxis);
            Quaternion pitchRotation = Quaternion.AngleAxis(bodyPitchCurve.Evaluate(t), pitchAxis); // NOUVEAU
            
            // On combine les 3 rotations
            bodyRotationTarget.localRotation = bodyRotationInitialRotation * twistRotation * swayRotation * pitchRotation;
        }

        // --- 5. Rotation de la cheville (Ankle) ---
        if (LeftAnkleRotationTarget != null && RightAnkleRotationTarget != null)
        {
            LeftAnkleRotationTarget.localRotation = LeftAnkleRotationInitialRotation * Quaternion.AngleAxis(AnkleRotationCurve.Evaluate(t), rotationAnkleAxis);
            RightAnkleRotationTarget.localRotation = RightAnkleRotationInitialRotation * Quaternion.AngleAxis(AnkleRotationCurve.Evaluate(t - 1f), rotationAnkleAxis);
        }

        // --- 6. Rotation des orteils (Toes) ---
        if (LeftToeRotationTarget != null && RightToeRotationTarget != null)
        {
            LeftToeRotationTarget.localRotation = LeftToeRotationInitialRotation * Quaternion.AngleAxis(ToeRotationCurve.Evaluate(t), rotationToeAxis);
            RightToeRotationTarget.localRotation = RightToeRotationInitialRotation * Quaternion.AngleAxis(ToeRotationCurve.Evaluate(t - 1f), rotationToeAxis);
        }
    }
}