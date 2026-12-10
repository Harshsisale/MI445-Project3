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
        lightPost.enabled = true;
        glowObject.SetActive(true);
    }

    public void DeactivateLight()
    {
        lightPost.enabled = false;
        glowObject.SetActive(false);
    }
}
