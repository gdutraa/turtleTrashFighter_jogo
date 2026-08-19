using UnityEngine;

public class Apple : Coletavel
{
    protected override void OnCollected()
    {
        if (GameControler.instance != null)
            GameControler.instance.qttApple += score;
    }
}
