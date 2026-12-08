using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Tilemaps;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
public class victortalkingscript : MonoBehaviour
{
    public Tilemap detailsup;
    public TileBase[] food = new TileBase[5];
    public Vector3[] tisch = new Vector3[16];
    public Vector3[] wostehen = new Vector3[8];
    public bool met;
    public uimanagerskript mikro;
    public SpriteRenderer bild;
    public int einsatz;
    public int todo;
    public enemywalk2 walk;
    public float speed;
    public Animator anna;
    public GameObject player;
    public GameObject bett;
    public int ungeduld = 0;
    public int merken;
    public bool test;
    public int letztetageszeit;
    public beardotalkingscript beardo;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");
        bild = this.gameObject.GetComponent<SpriteRenderer>();
        mikro = GameObject.Find("Manger").GetComponent<uimanagerskript>();
        walk = this.gameObject.GetComponent<enemywalk2>();
        anna = this.gameObject.GetComponent<Animator>();
        einsatz = 1;
        met = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (test == true)
        {
            StartCoroutine(Tischabdecken());
            test = false;
        }
    }
    public void Angesprochen()
    {
        Done(5);
    }
    public void Tageszeit(int i)
    {
        Debug.Log("MessageRecieved");
        if(beardo.tutorial == false){
        
            if (i == 1)
            {
                Debug.Log("Essenfassen");
                StartCoroutine(Essenfassen());
            }
            else if (i == 2)
            {
                Debug.Log("küchendinge");
                StartCoroutine(Küchendinge());
                letztetageszeit = i;
            }
            else if (i == 3)
            {
                Debug.Log("Essenfassen");
                StartCoroutine(Essenfassen());
            }
            else if (i == 4)
            {
                Debug.Log("küchendinge");
                StartCoroutine(Küchendinge());
                letztetageszeit = i;
            }
            else if (i == 5)
            {
                Debug.Log("Essenfassen");
                StartCoroutine(Essenfassen());
            }
        }
    }
    public void Trageszeit(int i)
    {
        
        if (i == 1)
        {
            Debug.Log("tischdecken");
            StartCoroutine(Tischdecken());
            letztetageszeit = i;
        }
        else if (i == 3)
        {
            Debug.Log("tischdecken");
            StartCoroutine(Tischdecken());
            letztetageszeit = i;
        }
        else if (i == 5)
        {
            Debug.Log("tischdecken");
            StartCoroutine(Tischdecken());
            letztetageszeit = i;
        }
        
    }
    public IEnumerator Küchendinge()
    {
        yield return new WaitForSeconds(Random.Range(1f,10f));
        walk.Move(this.gameObject,new Vector3(-67.5f,-1.5f,this.transform.position.z),5f,anna);
        while (this.transform.position != new Vector3(-67.5f,-1.5f, this.transform.position.z))
        {
            einsatz = 3001;
            Debug.Log("inwhile");
            yield return new WaitForSeconds(5f);
        }
        einsatz = 300;
        for (int i = 0; i<3;i++){
            int ran = Random.Range(1,3);
            if (ran == 1)
            {
            walk.Move(this.gameObject,new Vector3(-69.5f,-2.5f,this.transform.position.z),5f,anna);
            while (this.transform.position != new Vector3(-69.5f,-2.5f, this.transform.position.z))
            {
                Debug.Log("inwhile");
                einsatz = 3001;
                yield return new WaitForSeconds(5f);
            } 
            einsatz = 300;
            yield return new WaitForSeconds(30f);
            }
            else if (ran == 2)
            {
                walk.Move(this.gameObject,new Vector3(-65.5f,-2.5f,this.transform.position.z),5f,anna);
                while (this.transform.position != new Vector3(-65.5f,-2.5f, this.transform.position.z))
                {
                    Debug.Log("inwhile");
                    einsatz = 3001;
                    yield return new WaitForSeconds(5f);
                } 
                einsatz = 300;
                yield return new WaitForSeconds(30f);
            }
            else if (ran == 3)
            {
                walk.Move(this.gameObject,new Vector3(-69.5f,-1.5f,this.transform.position.z),5f,anna);
                while (this.transform.position != new Vector3(-69.5f,-1.5f, this.transform.position.z))
                {
                    Debug.Log("inwhile");
                    einsatz = 3001;
                    yield return new WaitForSeconds(5f);
                } 
                einsatz = 300;
                yield return new WaitForSeconds(30f);
            }
        }
    }
    public IEnumerator Tischdecken()
    {
        int t = 0;
        einsatz = 400;
        for (int i = 0; i<wostehen.Length; i++)
        {
            walk.Move(this.gameObject,wostehen[i],5f,anna);
            while (this.transform.position != wostehen[i])
            {
                einsatz = 4001;
                yield return new WaitForSeconds(0.5f);
            } 
            einsatz = 400;
            int ran = Random.Range(0,4);
            detailsup.SetTile(detailsup.WorldToCell(tisch[t]),food[ran]);
            t++;
            yield return new WaitForSeconds(0.5f);
            ran = Random.Range(0,4);
            detailsup.SetTile(detailsup.WorldToCell(tisch[t]),food[ran]);
            t++;
            yield return new WaitForSeconds(0.5f);
        }
        walk.Move(this.gameObject,new Vector3(-67.5f,-1.5f,this.transform.position.z),5f,anna);
        einsatz = 401;
    }
    public IEnumerator Tischabdecken()
    {
        int t = 0;
        einsatz = 400;
        for (int i = 0; i<wostehen.Length; i++)
        {
            walk.Move(this.gameObject,wostehen[i],5f,anna);
            while (this.transform.position != wostehen[i])
            {
                yield return new WaitForSeconds(1f);
                einsatz = 40001;
            } 
            einsatz = 400;
            int ran = Random.Range(0,4);
            detailsup.SetTile(detailsup.WorldToCell(tisch[t]),null);
            t++;
            yield return new WaitForSeconds(1f);
            ran = Random.Range(0,4);
            detailsup.SetTile(detailsup.WorldToCell(tisch[t]),null);
            t++;
            yield return new WaitForSeconds(1f);
        }
        walk.Move(this.gameObject,new Vector3(-67.5f,-1.5f,this.transform.position.z),5f,anna);
    }
    public IEnumerator Essenfassen()
    {
        yield return new WaitForSeconds(Random.Range(1f,20f));
        walk.Move(this.gameObject,new Vector3(-67.5f,3.5f,this.transform.position.z),5f,anna);
        while (this.transform.position != new Vector3(-67.5f,3.5f, this.transform.position.z))
        {
            yield return new WaitForSeconds(5f);
        }
        yield return new WaitForSeconds(Random.Range(70f,80f));
        StartCoroutine(Tischabdecken());
    }
    public void Done(int i)
    {
        if (met == false)
        {
            merken = einsatz;
            einsatz = 1;
            met = true;
        }
        if (einsatz == 1)
        {
            mikro.Sag(this.gameObject,bild.sprite,"Hello there, my name is Victor. I am the main chef of this kloster. If you want food, we eat in the morning, noon and evening. It would be my honor to serve you some food to.");
            if (merken != 0&&merken != 1)
            {
                einsatz = merken;
            }
            else
            {
                einsatz = 2;
            }
        }
        else if (einsatz == 300)
        {
            mikro.Sag(this.gameObject,bild.sprite,"Cooking is so stressfull. I am cooking a tasty meal right now, maybe we can talk later.");
            einsatz = 301;
        }
        else if (einsatz == 301)
        {
            einsatz = 300;
        }
        else if (einsatz == 400)
        {
            mikro.Sag(this.gameObject,bild.sprite,"If you want to eat anything just take some. Nobody will be mad at you.");
            einsatz = 401;
        }
        else if (einsatz == 401)
        {
            einsatz = 400;
        }
    }
}
