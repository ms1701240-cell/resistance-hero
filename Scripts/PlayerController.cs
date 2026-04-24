using SimpleInputNamespace;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using UnityStandardAssets.CrossPlatformInput;
using UI_InputSystem.Base;

public class PlayerController2 : MonoBehaviour
{
    public static PlayerController2 instance2;
    CharacterState2 state;
    CharacterController controller;
    Transform cam;
    Animator anim;
    public float speed;
    float gravity = 10;
    float verticalvelocity = 5;
    public float jump = 8;



    // Start is called before the first frame update
    void Start()
    {
        controller = GetComponent<CharacterController>();
        cam = Camera.main.transform;
        anim = GetComponentInChildren<Animator>();
        state = GetComponent<CharacterState2>();
    }

    // Update is called once per frame
    void Update()
    {

        float horizontal = SimpleInput.GetAxis("Horizontal");
        float vertical = SimpleInput.GetAxis("Vertical");
        bool isSprint = SimpleInput.GetButton("SP");
        float sprint = isSprint ? 2f : 1f;

        bool jumpPressed = SimpleInput.GetButtonDown("Jump");  // مرة واحدة عند الضغط
        bool attackPressed = SimpleInput.GetButton("Attack");

        if (attackPressed)
        {
            anim.SetTrigger("Attack");
        }

        // الحركة الأفقية
        Vector3 moveDirection = new Vector3(horizontal, 0, vertical);

        // الانيميشن حسب الحركة
        if (moveDirection.magnitude > 0.1f)
        {
            float angle = Mathf.Atan2(moveDirection.x, moveDirection.z) * Mathf.Rad2Deg + cam.eulerAngles.y;
            transform.rotation = Quaternion.Euler(0, angle, 0);
            anim.SetFloat("Speed", moveDirection.magnitude);
        }
        else
        {
            anim.SetFloat("Speed", 0);
        }

        // تحويل الحركة حسب الكاميرا
        moveDirection = cam.TransformDirection(moveDirection);

        // تحديث vertical velocity (قفز وسقوط)
        if (controller.isGrounded)
        {
            if (jumpPressed)
                verticalvelocity = jump;   // هنا هتستخدم المتغير اللي فوق (8)
            else
                verticalvelocity = -1f; // عشان يفضل لاصق في الأرض
        }
        else
        {
            verticalvelocity -= gravity * Time.deltaTime;
        }

        // إضافة السرعة والسبرينت والارتفاع
        moveDirection = new Vector3(moveDirection.x * speed * sprint, verticalvelocity, moveDirection.z * speed * sprint);

        // تحريك الشخصية
        controller.Move(moveDirection * Time.deltaTime);
    }














    // Vector3 moveDirection = new Vector3(horizontal, 0, vertical);
    //Vector3 j = new Vector3(joystick.Horizontal * speed, 0, joystick.Vertical * speed);

    //if (moveDirection.magnitude > 0.1f)
    //{
    // float angle = Mathf.Atan2(moveDirection.x, moveDirection.z) * Mathf.Rad2Deg + cam.eulerAngles.y;
    // transform.rotation = Quaternion.Euler(0, angle, 0);
    // anim.SetFloat("Speed", moveDirection.magnitude);


    // moveDirection= new Vector3(moveDirection.x * speed*sprint, verticalvelocity, moveDirection.z * speed*sprint);
    // controller.Move(moveDirection* Time.deltaTime);
    //}
    //else
    //{
    //   anim.SetFloat("Speed", 0); // لو واقف السرعة = 0
    // moveDirection = cam.TransformDirection(moveDirection);
    //}

    // moveDirection = cam.TransformDirection(moveDirection);

    // moveDirection = new Vector3(moveDirection.x * speed * sprint, verticalvelocity, moveDirection.z * speed * sprint);
    //controller.Move(moveDirection * Time.deltaTime);

    //if (moveDirection.magnitude < 0.1f)
    // {
    //    anim.SetFloat("Speed", 0);
    // }




    // if (controller.isGrounded)
    // {
    //if (jumpPressed)
    // {
    //   verticalvelocity = jump;
    //  }
    //  else
    //  {

    // }

    // }
    // else 
    ///  verticalvelocity -= gravity*Time.deltaTime;




    // if (moveDirection.magnitude > 0.1f)
    //{
    // float angle = Mathf.Atan2(moveDirection.x, moveDirection.z) * Mathf.Rad2Deg + cam.eulerAngles.y;
    //  transform.rotation= Quaternion.Euler(0,angle,0);
    //   anim.SetFloat("Speed", moveDirection.magnitude);


    // moveDirection= new Vector3(moveDirection.x * speed*sprint, verticalvelocity, moveDirection.z * speed*sprint);
    // controller.Move(moveDirection* Time.deltaTime);
    //}
    // else
    // {
    //     anim.SetFloat("Speed", 0); // لو واقف السرعة = 0
    //    moveDirection = cam.TransformDirection(moveDirection);
    //}




    //if (j.magnitude > 0.1)
    //{
    //float angle = Mathf.Atan2(j.x, j.z) * Mathf.Rad2Deg + cam.eulerAngles.y;
    //transform.rotation= Quaternion.Euler(0,angle,0);
    //anim.SetFloat("Speed",j.magnitude);
    //j = cam.TransformDirection(j);

    //j = new Vector3(j.x*speed,verticalvelocity,j.z*speed);
    //controller.Move(j*Time.deltaTime);

    //}

    // عشان تلتصق بالأرض




    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Enemy"))
        {
            // لو العدو عنده CharacterState
            var enemyState = other.GetComponent<CharacterState2>();
            if (enemyState != null)
            {
                enemyState.changeHealth(-state.power);
            }
        }
        if (other.CompareTag("Health"))
        {
            Debug.Log("h");
            CharacterState2 playerstate2 = GetComponent<CharacterState2>();
            if (playerstate2.currenthealth < playerstate2.maxhealth)
            {
             Level2.Instance.playsound(Level2.Instance.LevelSound[2], Level2.Instance.player.position);
             GetComponent<CharacterState2>().changeHealth(20);
             Instantiate(Level2.Instance.particles[1], other.transform.position, other.transform.rotation);
             Destroy(other.gameObject);
            }
          
        }
        else if (other.CompareTag("Item"))
        {
            Level2.Instance.itemlevel++;
            Level2.Instance.playsound(Level2.Instance.LevelSound[1], Level2.Instance.player.position);
            Level2.Instance.MainCanvas.Find("PanelStatus").Find("Text Item").GetComponent<TextMeshProUGUI>().text = String.Format("{0:0.##}", Level2.Instance.itemlevel);
            Instantiate(Level2.Instance.particles[0], other.transform.position, other.transform.rotation);
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Star"))
        {
            Level2.Instance.star++;
            Level2.Instance.playsound(Level2.Instance.LevelSound[1], Level2.Instance.player.position);
            Level2.Instance.MainCanvas.Find("PanelStatus").Find("TMP2").GetComponent<TextMeshProUGUI>().text = String.Format("{0:0.##}", Level2.Instance.star);
            Instantiate(Level2.Instance.particles[0], other.transform.position, other.transform.rotation);
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("item"))
        {
            Level2.Instance.Jewel++;
            Level2.Instance.playsound(Level2.Instance.LevelSound[1], Level2.Instance.player.position);
            Level2.Instance.MainCanvas.Find("PanelStatus").Find("TI").GetComponent<TextMeshProUGUI>().text = String.Format("{0:0.##}", Level2.Instance.Jewel);
            Instantiate(Level2.Instance.particles[0],other.transform.position,other.transform.rotation);
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("energy"))
        {
            state.power += 5;
            Level2.Instance.playsound(Level2.Instance.LevelSound[7], Level2.Instance.player.position);
            Level2.Instance.MainCanvas.Find("PanelStatus").Find("power1").GetComponent<TextMeshProUGUI>().text = String.Format("{0:0.##}",Level2.Instance.powern);
            Instantiate(Level2.Instance.particles[3], other.transform.position, other.transform.rotation);
            Destroy(other.gameObject);
            transform.Find("T").gameObject.SetActive(false);
            transform.Find("T1").gameObject.SetActive(false);
           
        }

    }


    public void DoAttack()
    {
        transform.Find("collider").GetComponent<BoxCollider>().enabled=true;
        StartCoroutine(HideCollider());
    }
    IEnumerator HideCollider()
    {
        yield return new WaitForSeconds(0.5f);
        transform.Find("collider").GetComponent<BoxCollider>().enabled=false;
    }
    
}
