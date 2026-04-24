
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.AI;
using UnityEngine.AI;
using UnityEditor;

public class EnemyController : MonoBehaviour
{
    CharacterState2 state;
    NavMeshAgent nav;
    public float attackradius = 10;
    Animator anim;
    bool canattack=true;
    public float attackcooldown = 2f;
    // Start is called before the first frame update
    void Start()
    {
        nav= GetComponent<NavMeshAgent>();  
        anim = GetComponentInChildren<Animator>();
        state = GetComponent<CharacterState2>();
    }

    // Update is called once per frame
    void Update()
    {
         float distance = Vector3.Distance(transform.position, Level2.Instance.player.position);
       anim.SetFloat("Speed",nav.velocity.magnitude);
        if(distance < attackradius)
        {
            nav.SetDestination(Level2.Instance.player.position);
            if(distance <= nav.stoppingDistance )
            {
                if(canattack )
                {
                    StartCoroutine(cooldown());
                    anim.SetTrigger("Attack");
                }
            }
            else
            {
                nav.isStopped = false;
            }

        }
       

    }
    IEnumerator cooldown()
    {
        canattack = false;
        yield return new WaitForSeconds(attackcooldown);
        canattack = true;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))

        {
            state.changeHealth(-other.GetComponentInParent<CharacterState2>().power);

        }
    }
    public void DamgePlayer()
    {
        Level2.Instance.player.GetComponent<CharacterState2>().changeHealth(-state.power);
    
    }
   

}

