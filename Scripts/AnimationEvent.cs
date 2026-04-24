
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationEvent : MonoBehaviour
{
    public PlayerController2 controller1;
    public void PlayerAttack()
    {
        Debug.Log("good");
        controller1.DoAttack();
        Level2.Instance.playsound(Level2.Instance.LevelSound[3], Level2.Instance.player.position);
    }
    public void PlayerDamge()
    {

       
        transform.GetComponentInParent<EnemyController>().DamgePlayer();
    }

    public void MovePlayer()
    {
        Level2.Instance.playsound(Level2.Instance.LevelSound[0], Level2.Instance.player.position);
    }
}
