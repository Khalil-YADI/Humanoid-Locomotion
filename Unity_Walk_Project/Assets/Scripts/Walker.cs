using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Walker : MonoBehaviour
{
    [Header("General Parameters")]
    public float walkSpeed = 1f;

    [Header("Target Positions")]
    public Transform leftFootTarget;
    public Transform rightFootTarget;
    public Transform leftArmTarget;
    public Transform rightArmTarget;
    
    [Header("Pelvis / Body")]
    public Transform bodyTarget; 

    [Header("Pelvis / Torso Rotations")]
    public Transform bodyRotationTarget; 
    public AnimationCurve bodyRotationCurve; // Twist (Y Rotation)
    public Vector3 rotationAxis = new Vector3(0, 1, 0);
    [Space]
    public AnimationCurve bodySwayCurve;     // Sway (Z Rotation)
    public Vector3 swayAxis = new Vector3(0, 0, 1);

    [Header("Ankle Rotations")]
    public Transform LeftAnkleRotationTarget; 
    public Transform RightAnkleRotationTarget; 
    public AnimationCurve AnkleRotationCurve; 
    public Vector3 rotationAnkleAxis = new Vector3(1, 0, 0);

    [Header("Toe Rotations")]
    public Transform LeftToeRotationTarget; 
    public Transform RightToeRotationTarget; 
    public AnimationCurve ToeRotationCurve; 
    public Vector3 rotationToeAxis = new Vector3(1, 0, 0);

    [Header("Animation Curves")]
    public AnimationCurve horizontalCurve;
    public AnimationCurve verticalCurve;
    public AnimationCurve horizontalArmCurve;
    public AnimationCurve verticalArmCurve;
    public AnimationCurve bodyVerticalCurve; 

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
        // Store initial local positions
        leftTargetOffset = leftFootTarget.localPosition;
        rightTargetOffset = rightFootTarget.localPosition;
        leftArmTargetOffset = leftArmTarget.localPosition;
        rightArmTargetOffset = rightArmTarget.localPosition;
        
        if (bodyTarget != null) bodyTargetOffset = bodyTarget.localPosition;
        if (bodyRotationTarget != null) bodyRotationInitialRotation = bodyRotationTarget.localRotation;
        
        // Store initial local rotations
        if (LeftAnkleRotationTarget != null) LeftAnkleRotationInitialRotation = LeftAnkleRotationTarget.localRotation;
        if (RightAnkleRotationTarget != null) RightAnkleRotationInitialRotation = RightAnkleRotationTarget.localRotation;

        if (LeftToeRotationTarget != null) LeftToeRotationInitialRotation = LeftToeRotationTarget.localRotation;
        if (RightToeRotationTarget != null) RightToeRotationInitialRotation = RightToeRotationTarget.localRotation;
    }

    void Update()
    {
        float t = Time.time * walkSpeed;

        // --- 1. Foot Movement ---
        leftFootTarget.transform.localPosition = leftTargetOffset +
            this.transform.InverseTransformVector(leftFootTarget.forward) * horizontalCurve.Evaluate(t) + 
            this.transform.InverseTransformVector(leftFootTarget.up) * verticalCurve.Evaluate(t + 0.5f);

        rightFootTarget.transform.localPosition = rightTargetOffset +
            this.transform.InverseTransformVector(rightFootTarget.forward) * horizontalCurve.Evaluate(t - 1f) + 
            this.transform.InverseTransformVector(rightFootTarget.up) * verticalCurve.Evaluate(t - 0.5f);

        // --- 2. Arm Movement ---
        leftArmTarget.transform.localPosition = leftArmTargetOffset +
            this.transform.InverseTransformVector(leftArmTarget.forward) * horizontalArmCurve.Evaluate(t - 1f) + 
            this.transform.InverseTransformVector(leftArmTarget.up) * verticalArmCurve.Evaluate(t + 0.5f);

        rightArmTarget.transform.localPosition = rightArmTargetOffset +
            this.transform.InverseTransformVector(rightArmTarget.forward) * horizontalArmCurve.Evaluate(t) + 
            this.transform.InverseTransformVector(rightArmTarget.up) * verticalArmCurve.Evaluate(t - 0.5f);

        // --- 3. Vertical Body Movement ---
        if (bodyTarget != null)
        {
            bodyTarget.transform.localPosition = bodyTargetOffset +
                this.transform.InverseTransformVector(bodyTarget.up) * bodyVerticalCurve.Evaluate(t);
        }

        // --- 4. Torso/Pelvis Rotations (Twist + Sway) ---
        if (bodyRotationTarget != null)
        {
            // Calculate Left/Right Pivot (Y-Axis)
            Quaternion twistRotation = Quaternion.AngleAxis(bodyRotationCurve.Evaluate(t), rotationAxis);
            
            // Calculate Lateral Inclination (Z-Axis)
            Quaternion swayRotation = Quaternion.AngleAxis(bodySwayCurve.Evaluate(t), swayAxis);
            
            // Combine initial rotation with dynamic twist and sway
            bodyRotationTarget.localRotation = bodyRotationInitialRotation * twistRotation * swayRotation;
        }

        // --- 5. Ankle Rotations ---
        if (LeftAnkleRotationTarget != null && RightAnkleRotationTarget != null)
        {
            LeftAnkleRotationTarget.localRotation = LeftAnkleRotationInitialRotation * Quaternion.AngleAxis(AnkleRotationCurve.Evaluate(t), rotationAnkleAxis);
            RightAnkleRotationTarget.localRotation = RightAnkleRotationInitialRotation * Quaternion.AngleAxis(AnkleRotationCurve.Evaluate(t - 1f), rotationAnkleAxis);
        }

        // --- 6. Toe Rotations ---
        if (LeftToeRotationTarget != null && RightToeRotationTarget != null)
        {
            LeftToeRotationTarget.localRotation = LeftToeRotationInitialRotation * Quaternion.AngleAxis(ToeRotationCurve.Evaluate(t), rotationToeAxis);
            RightToeRotationTarget.localRotation = RightToeRotationInitialRotation * Quaternion.AngleAxis(ToeRotationCurve.Evaluate(t - 1f), rotationToeAxis);
        }
    }
}