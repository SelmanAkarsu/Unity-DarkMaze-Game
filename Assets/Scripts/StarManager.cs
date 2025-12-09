using UnityEngine;

public class StarManager : MonoBehaviour
{
    public static StarManager instance;

    public int starCount = 0;

    public GameObject stars0;
    public GameObject stars1;
    public GameObject stars2;
    public GameObject stars3;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    public void StarCollected()
    {
        starCount++;

        if (starCount > 3)
            starCount = 3;

        UpdateStarUI();
    }

    private void UpdateStarUI()
    {
        stars0.SetActive(false);
        stars1.SetActive(false);
        stars2.SetActive(false);
        stars3.SetActive(false);

        switch (starCount)
        {
            case 0: stars0.SetActive(true); break;
            case 1: stars1.SetActive(true); break;
            case 2: stars2.SetActive(true); break;
            case 3: stars3.SetActive(true); break;
        }
    }
}
