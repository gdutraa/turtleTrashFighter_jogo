using UnityEngine;

public class Bottle : Coletavel
{
    protected override void OnCollected()
    {
        if (GameControler.instance != null)
            GameControler.instance.qttGlass += score;
    }
}
