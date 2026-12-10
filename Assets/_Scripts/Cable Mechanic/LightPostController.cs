using UnityEngine;

public class LightPostController : MonoBehaviour
{
    [SerializeField] LightPost lightPost;
    [SerializeField] GameObject glowObject;

    public bool activeOnWake = false;

    private void Start() 
    {
        if (!activeOnWake) DeactivateLight();
    }

    public void ActivateLight()
    {
        if (lightPost) lightPost.enabled = true;
        if (glowObject) glowObject.SetActive(true);
    }

    public void DeactivateLight()
    {
        if (lightPost) lightPost.enabled = false;
        if (glowObject) glowObject.SetActive(false);
    }
}
