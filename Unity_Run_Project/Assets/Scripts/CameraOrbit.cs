using UnityEngine;

public class AutoCameraOrbit : MonoBehaviour
{
    [Header("Cible")]
    public Transform target; 

    [Header("Paramètres de l'orbite")]
    public float radius = 4f; // La distance (le rayon du cercle)
    public float rotationSpeed = 45f; // Vitesse de rotation en degrés par seconde
    public float heightY = 1f; // La hauteur fixe par rapport au sol (ou point 0)

    private float currentAngle = 0f;

    // On utilise LateUpdate pour être sûr que le personnage a fini de bouger
    void LateUpdate()
    {
        if (target == null) return;

        // 1. On augmente l'angle en continu
        currentAngle += rotationSpeed * Time.deltaTime;

        // 2. On convertit l'angle en radians (requis par Mathf.Cos et Sin)
        float radians = currentAngle * Mathf.Deg2Rad;

        // 3. Calcul de la position sur le cercle (Plan XZ)
        float x = target.position.x + Mathf.Cos(radians) * radius;
        float z = target.position.z + Mathf.Sin(radians) * radius;

        // 4. On applique la position avec le Y bloqué à la hauteur voulue (1)
        transform.position = new Vector3(x, heightY, z);

        // 5. On force la caméra à regarder le centre du personnage
        // On met le Y de la cible à "heightY" pour que la caméra regarde tout droit, parallèlement au sol
        Vector3 lookTarget = new Vector3(target.position.x, heightY, target.position.z);
        transform.LookAt(lookTarget);
    }
}