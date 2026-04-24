
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;

public class Level2 : MonoBehaviour
{
    public static Level2 Instance;
    public Transform player;
    public int itemlevel;
    public int score;
    public AudioClip[] LevelSound;
    public Transform MainCanvas;
    public Animator animator;
    public Transform[] Enemy;
    public int star;
    public int Jewel;
    public int powern = 5;
    public Transform[] particles;
   
    private void Awake()
    {
        Instance = this;
    }
    // Start is called before the first frame update
    void Start()
    {
    
    }

    // Update is called once per frame
    void Update()
    {
        if ((itemlevel >= 3)&& (score >= 150))
        {
            Level2.Instance.MainCanvas.Find("PanelStatus").Find("WINLEVEL").gameObject.SetActive(true);
        }
        if ((star >= 5) && (score >= 400))
        {
            Level2.Instance.MainCanvas.Find("PanelStatus").Find("WINLEVEL").gameObject.SetActive(true);
        }
        if ((star>=2)&&(itemlevel <= 2)&&(score >= 500))
        {
            Level2.Instance.MainCanvas.Find("PanelStatus").Find("WINLEVEL").gameObject.SetActive(true);
        }
        if((Jewel>=6)&&(score >= 770))
        {
            Level2.Instance.MainCanvas.Find("PanelStatus").Find("WINLEVEL").gameObject.SetActive(true);
        }




        if(Input.GetKeyUp(KeyCode.Escape))
        {
            Level2.Instance.MainCanvas.Find("PanelStatus").Find("PNLP").gameObject.SetActive(true);
            Time.timeScale = 0;
        }
      
    }
    public void playsound(AudioClip sound,Vector3 ownpos)
    {
        GameObject obj = SoundFxPooler2.curret.GetpooledObject();
        AudioSource audio = obj.GetComponent<AudioSource>();
        obj.transform.position = ownpos;
        obj.SetActive(true);
        audio.PlayOneShot(sound);
        StartCoroutine(DisableSound(audio));

        IEnumerator DisableSound(AudioSource audio)
        {
            while (audio.isPlaying)
            {
                yield return new WaitForSeconds(0.5f);
                audio.gameObject.SetActive(false);
            }
        }

    }
    public void Restart()
    {
       SceneManager.LoadScene(SceneManager.GetActiveScene().name);

    }
    public void uplevel()
    {
       SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex+1);
        Time.timeScale = 0;
    }
    public void ply()
    {
        MainCanvas.Find("Joystick").gameObject.SetActive(true);
        MainCanvas.Find("ArrowsVertical2").gameObject.SetActive(true);
        MainCanvas.Find("JumpButton").gameObject.SetActive(true);
        MainCanvas.Find("AttackButton").gameObject.SetActive(true);
        MainCanvas.Find("PanelStatus").Find("PNLP").gameObject.SetActive(false );
        MainCanvas.Find("PanelStatus").Find("MENU").gameObject.SetActive(true);
        MainCanvas.Find("Button_pause").gameObject.SetActive(true);
        MainCanvas.Find("Button_play").gameObject.SetActive(true);
        MainCanvas.Find("Button_menu").gameObject.SetActive(true);
        MainCanvas.Find("minimapout").gameObject.SetActive(true);
        Time.timeScale = 0;
    }
    public void reum()
    {
        MainCanvas.Find("PanelStatus").Find("MENU").gameObject.SetActive(false );
        Time.timeScale = 1;
    }
    public void reum2()
    {
        MainCanvas.Find("PanelStatus").Find("MENU").gameObject.SetActive(false);
    }
    public void Quit()
    {
        Application.Quit();
    }
    public void Controller()
    {
        MainCanvas.Find("PanelStatus").Find("CONTROLE").gameObject.SetActive(true );
    }
    public void goback()
    {
        MainCanvas.Find("PanelStatus").Find("CONTROLE").gameObject.SetActive(false );
    }
    public void Resum()
    {
        Time.timeScale= 0;
    }
    public void Play()
    {
        Time.timeScale = 1;
    }
    public void Menu()
    {
        MainCanvas.Find("PanelStatus").Find("PNLP").gameObject.SetActive(true);
        MainCanvas.Find("PanelStatus").Find("Text (TMP)").gameObject.SetActive(false);
       // MainCanvas.Find("PanelStatus").Find("power1").gameObject.SetActive(false);
       // MainCanvas.Find("PanelStatus").Find("Text (TMP)1").gameObject.SetActive(false);
        MainCanvas.Find("Button_menu").gameObject.SetActive(false);
        MainCanvas.Find("Button_pause").gameObject.SetActive(false);
        MainCanvas.Find("Button_play").gameObject.SetActive(false);
        MainCanvas.Find("Joystick").gameObject.SetActive(false);
        MainCanvas.Find("JumpButton").gameObject.SetActive(false);
        MainCanvas.Find("ArrowsVertical2").gameObject.SetActive(false);
        MainCanvas.Find("AttackButton").gameObject.SetActive(false);
        MainCanvas.Find("minimapout").gameObject.SetActive(false);
        Time.timeScale = 0;
    }
    public void Backmenu()
    {
        MainCanvas.Find("PanelStatus").Find("SettingMenu").gameObject.SetActive(false);
    }
    public void option()
    {
        MainCanvas.Find("PanelStatus").Find("SettingMenu").gameObject.SetActive(true);
    }
}
