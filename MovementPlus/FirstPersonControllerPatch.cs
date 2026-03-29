using HarmonyLib;
using UnityEngine;

namespace MovementPlus
{
    [HarmonyPatch(typeof(FirstPersonController), "Update")]
    public static class FirstPersonControllerUpdatePatch
    {
        private static float sprintMultiplier = 1.8f;
        private static float originalSpeed = -1f;

        private static float baseFOV = 0f;
        private static float sprintFOVAdd = 30f;
        private static float fovSmoothSpeed = 15f;
        private static float currentFOV = 0f;
        private static bool fovInitialized = false;

        [HarmonyPostfix]
        static void Postfix(FirstPersonController __instance, ref float ____speed, Vector3 ____directionWanted, bool ____isGrounded, Rigidbody ____rb)
        {
            if (originalSpeed < 0)
            {
                originalSpeed = ____speed;
            }

            bool wantsSprint = Input.GetKey(KeyCode.LeftShift) && ____isGrounded && ____directionWanted.magnitude > 0.1f;
            ____speed = wantsSprint ? originalSpeed * sprintMultiplier : originalSpeed;

            if (!fovInitialized)
            {
                if (GameManager.instance != null && GameManager.instance._playerCamera != null)
                {
                    Camera cam = GameManager.instance._playerCamera.GetComponent<Camera>();
                    if (cam != null)
                    {
                        baseFOV = cam.fieldOfView;
                        currentFOV = baseFOV;
                        fovInitialized = true;
                    }
                }
            }

            if (fovInitialized && ____rb != null)
            {
                Vector3 horVel = ____rb.linearVelocity;
                horVel.y = 0f;
                float factor = Mathf.Clamp01(horVel.magnitude / 20f);
                float targetFOV = baseFOV + (factor * sprintFOVAdd);
                currentFOV = Mathf.Lerp(currentFOV, targetFOV, fovSmoothSpeed * Time.deltaTime);

                Camera cam = GameManager.instance._playerCamera.GetComponent<Camera>();
                if (cam != null) cam.fieldOfView = currentFOV;
            }
        }
    }

    [HarmonyPatch(typeof(FirstPersonController), "MoveCharacterRigid")]
    public static class FirstPersonControllerMovePatch
    {
        [HarmonyPrefix]
        static void Prefix(Rigidbody ____rb, Vector3 ____directionWanted, bool ____isGrounded, float ____airSpeed)
        {
            if (!____isGrounded && ____directionWanted.magnitude > 0.1f)
            {
                ____rb.AddForce(____directionWanted.normalized * ____airSpeed * 0.5f, ForceMode.Acceleration);
            }
        }
    }
}