using UnityEngine;

public class HungerManager : MonoBehaviour
{

    private float ticker = 0;

    private const float tickTime = 3f;

    public int hungerLevel = 0;
    [SerializeField] private const int hungerIncrement = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        ticker += Time.deltaTime * Time.timeScale;

        if (ticker > tickTime)
        {
            ticker = 0;
            IncreaseHunger(hungerIncrement);
        }
    }

    private void IncreaseHunger(int amount)
    {
        hungerLevel += amount;
    }

    public void DecreaseHunger(int amount)
    {
        hungerLevel -= amount;
    }
}
