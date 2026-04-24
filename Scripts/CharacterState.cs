using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class CharacterState2 : MonoBehaviour
{
    public float maxhealth = 100;
    public float power = 10;
    public int killerscore = 50;
   public  int kill = 100;
 
    public float currenthealth { get; private set; }
   
    // Start is called before the first frame update
    void Start()
    {
        currenthealth=maxhealth;
        
      
    }
    public void changeHealth(float value)
    {
        currenthealth= Mathf.Clamp(currenthealth + value, 0, maxhealth);
        Debug.Log("Current health" + currenthealth + "/" + maxhealth);
        if (transform.CompareTag("Enemy"))
        {
            transform.Find("Canvas").GetChild(1).GetComponent<Image>().fillAmount = currenthealth/maxhealth;
           
        }
        if (transform.CompareTag("EnemyB"))
        {
            transform.Find("Canvas").GetChild(1).GetComponent<Image>().fillAmount=currenthealth/maxhealth;
        }
        else if (transform.CompareTag("Player"))
        {
            Level2.Instance.MainCanvas.Find("PanelStatus").Find("PnlHealth").GetComponent<Image>().fillAmount = currenthealth / maxhealth;
            Level2.Instance.MainCanvas.Find("PanelStatus").Find("TextM").GetComponent<TextMeshProUGUI>().text = string.Format("{0:0.##}%", (currenthealth / maxhealth) * 100);
        }
        if (currenthealth <= 0)
        {
            Die();
            
           
        }
        
    }




    void Die()
    {
        if (transform.CompareTag("Player"))
        {
            Level2.Instance.animator.SetTrigger("Die");
            Level2.Instance.MainCanvas.Find("PanelStatus").Find("GAMEOVER").gameObject.SetActive(true);
            Level2.Instance.playsound(Level2.Instance.LevelSound[6], Level2.Instance.player.position);
        }
        else if (transform.CompareTag("Enemy"))
        {
            Level2.Instance.score += killerscore;
            Level2.Instance.MainCanvas.Find("PanelStatus").Find("Text Score").GetComponent<TextMeshProUGUI>().text = string.Format("{0:0.##}", Level2.Instance.score);
            Destroy(gameObject);
            Instantiate(Level2.Instance.particles[2], transform.position,transform.rotation);
            Level2.Instance.playsound(Level2.Instance.LevelSound[5], Level2.Instance.player.position);
        }
        else if (transform.CompareTag("EnemyB"))
        {
            Level2.Instance.score += kill;
            Level2.Instance.MainCanvas.Find("PanelStatus").Find("Text Score").GetComponent<TextMeshProUGUI>().text = string.Format("{0:0.##}", Level2.Instance.score);
            Destroy(gameObject);
            Instantiate(Level2.Instance.particles[2], transform.position,transform.rotation);
            Level2.Instance.playsound(Level2.Instance.LevelSound[5], Level2.Instance.player.position);
        }
       
    }
    
}

