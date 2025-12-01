using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BossFunctions : MonoBehaviour
{
    public bool active = true;
    public bool phase1;
    public bool phase2;
    public bool phase3;
    public GameObject Enemy;
    public GameObject FlyingEnemy;
    public float minX, maxX;
    public float minY, maxY;
    public Animator animator;
    public float Health = 60;
    public GameObject Waves;
    public This ths;
    public CameraFollow cameraFollow;
    public GameObject spawn1;
    public GameObject spawn2;
    public GameObject waveLeft;
    public GameObject waveRight;
    public bool NOOO = true;
    public float minTime;
    public float maxTime;
    public GameObject dark;
    public AudioSource music;
    public AudioClip finalPhase;
    public Flash flash;
    public AudioSource sound;
    public AudioClip slam;
    public AudioClip spotlight;
    public AudioClip Death;
    public AudioClip Static;
    public AudioClip Umpire;
    public AudioClip Intro;
    public AudioClip secondWave;
    public GameObject Spotlights;
    public AudioClip HAHAHAHAHA;
    public GameObject STAGEAAAHHHAAHAHAHAHAHAHAHAHAHAAHAHAHAAAAAAAA;
    public StartToEndFade startToEndFade;
    public GameObject back;

    void Start()
    {
        sound.PlayOneShot(Intro);
        music.PlayDelayed(3.2f);
        StartCoroutine(RandomTime());
        Invoke("SpotlightSound", 2.1f);
        Invoke("OkYouCanGoNowThanksForYourPatience", 2.5f);
    }
    void Update()
    {
        if (phase3)
        {
            animator.SetBool("Phase3", true);
        }
    }
    IEnumerator RandomTime()
    {
        while (true)
        {
            if (active)
            {
                Attack();
                float waitTime = Random.Range(minTime, maxTime);
                yield return new WaitForSeconds(waitTime);
            }
            else
            {
                yield return null;
            }
        }
    }

    void Attack()
    {
        if (!NOOO)
        {
            if (phase1)
            {
                animator.SetTrigger("Attack");
                sound.PlayOneShot(Static);

                float randomX = Random.Range(minX, maxX);
                float randomY = Random.Range(minY, maxY);
                Vector3 randomPosition = new Vector3(randomX, randomY, 0);

                Instantiate(Enemy, randomPosition, Quaternion.identity);
                Instantiate(FlyingEnemy, randomPosition, Quaternion.identity);
            }
            if (phase2)
            {

                ths.FIIIIRRRRREEEEEEE = true;
                animator.SetBool("Laugh", true);
                animator.SetTrigger("Attack");
                sound.PlayOneShot(HAHAHAHAHA);
                Invoke("StopLaugh", 5.3f);
                Invoke("TurnOff", 5.9f);
            }
            if (phase3)
            {

                animator.SetTrigger("Attack");
                Invoke("Smash", 0.5f);



            }
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {

        {
            if (collision.gameObject.CompareTag("BassWave") && NOOO == false)
            {
                Health -= 1;
            }
            if (collision.gameObject.CompareTag("BassWave") && Health == 81 && NOOO == false)
            {
                sound.PlayOneShot(secondWave);
                music.Pause();
                NOOO = true;
                Invoke("OkYouCanGoNowThanksForYourPatience", 2);
                animator.SetBool("Phase2", true);
                phase1 = false;
                phase2 = true;
                minTime = 8;
                maxTime = 10;
                Invoke("SpotlightSound", 1.6f);
            }
            if (collision.gameObject.CompareTag("BassWave") && Health == 42 && NOOO == false)
            {
                STAGEAAAHHHAAHAHAHAHAHAHAHAHAHAAHAHAHAAAAAAAA.SetActive(true);
                StopLaugh();
                music.Pause();
                sound.Stop();
                Invoke("Umpireuyhggrvefd", 1);
                music.clip = finalPhase;
                NOOO = true;
                animator.SetBool("Phase2", false);
                animator.SetBool("Phase3", true);
                phase2 = false;
                phase3 = true;
                minTime = 10;
                maxTime = 12;
                Invoke("SpotlightSound", 1.6f);
                Invoke("OkYouCanGoNowThanksForYourPatience", 2);


            }
            if (collision.gameObject.CompareTag("BassWave") && Health == 1)
            {
                Destroy(back);
                music.Pause();
                animator.SetBool("Dead", true);
                cameraFollow.shakeStartHard = true;
                phase3 = false;
                sound.PlayOneShot(Death);
                Destroy(Spotlights);
                Destroy(dark);
                NOOO = true;
                Invoke("Out", 3);
                Invoke("Change", 6);
            }
        }
    }
    void TurnOff()
    {
        ths.FIIIIRRRRREEEEEEE = false;
    }
    void Smash()
    {
        sound.PlayOneShot(slam);
        float randomX = Random.Range(minX, maxX);
        float randomY = Random.Range(minY, maxY);
        Vector3 randomPosition = new Vector3(randomX, randomY, 0);
        Instantiate(Enemy, randomPosition, Quaternion.identity);
        Instantiate(FlyingEnemy, randomPosition, Quaternion.identity);
        Instantiate(waveLeft, spawn1.transform.position, Quaternion.identity);
        Instantiate(waveRight, spawn2.transform.position, Quaternion.identity);
        cameraFollow.shakeStartHard = true;
    }
    public void OkYouCanGoNowThanksForYourPatience()
    {
        NOOO = false;
        music.UnPause();
        flash.StartFadeOut();

        if (phase3)
        {
            animator.SetBool("Phase3", true);
            music.PlayOneShot(finalPhase);
        }
    }
    public void SpotlightSound()
    {
        sound.PlayOneShot(spotlight);
    }
    public void Out()
    {
        startToEndFade.FadeInFunction();
    }
    void Change()
    {
        SceneManager.LoadScene("EndScene");
    }
    void Umpireuyhggrvefd()
    {
        sound.PlayOneShot(Umpire);
    }
    void StopLaugh()
    {
        animator.SetBool("Laugh", false);
    }
}