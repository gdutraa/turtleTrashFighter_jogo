using UnityEngine;

public class Gear : Coletavel
{
    protected override void OnCollected()
    {
        if (GameControler.instance != null)
              GameControler.instance.qttMetal += score;
    }
}
