using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Tilemaps;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
public class RangedSpellScript : MonoBehaviour
{
    public MainMagicUIScript.Spell das;
    public int uff = 0;
    public BoxCollider2D col;
    public bool debug;
    public bool charged;
    public float speed;
    public List<GameObject> getroffen = new List<GameObject>();
    public Animator anni;
    [System.Serializable]
    public class MagicHit
    {
        public int damage;
        public int value;
        public string effect;
        public string schadensart;

        
        public MagicHit(int damage, int value, string effect, string schadensart)
        {
            this.damage = damage;
            this.value = value;
            this.effect = effect;
            this.schadensart = schadensart;
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        col = this.gameObject.GetComponent<BoxCollider2D>();
        anni = this.gameObject.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if(charged == true)
        {
            transform.Translate(Vector3.up * Time.deltaTime*speed);
        }
        
        if (debug == true)
        {
            Sparkstorm(16);
            debug = false;
        }
        if (charged == false)
        {
            Debug.Log(das.effects[uff]);
            if (uff >= das.effects.Count || das.effects[uff] == "" || das.effects[uff] == null)
            {
                if (uff != 3000)
                {
                    StartCoroutine("Delete");
                    Debug.Log("Deleting");
                    uff = 3000;
                }
                
            }
            else
            {
                this.gameObject.SendMessage(das.effects[uff],das.strength[uff]);
            }
        }
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.transform.CompareTag("Player")&& !collision.transform.CompareTag("dontmind"))
        {
            getroffen.Add(collision.gameObject);
            if(charged == true)
            {
                this.gameObject.SendMessage(das.effects[uff],das.strength[uff]);
                charged = false;   
            }
        }
        
        
        
        /*for(int i = 0; i < das.effects.Count; i++)
        {
            if (das.effects[i] != null)
            {
                this.gameObject.SendMessage(das.effects[i],das.strength[i]);            i dont like this version
            }
        }*/
    }
    public void Incinerate(int strength)
    {
        Debug.Log(das.effects[uff]);
        foreach (GameObject obj in getroffen)
        {
            obj.SendMessage("MagicHit",new MagicHit(0,strength,"fire","burn"));
        }
        uff++;
    }
    public void Fireblast(int strength)
    {
        Debug.Log(das.effects[uff]);
        foreach(GameObject obj in getroffen)
        {
            obj.SendMessage("MagicHit",new MagicHit(strength/2,strength/2,"fire","blast"));
        }
        uff++;
    }
    public void Sparkstorm(int strength)
    {
        //col.bounds.Expand(new Vector2(strength/4,strength/4));
        Debug.Log(das.effects[uff]);
        col.size = new Vector2(strength/15,strength/15);
        anni.SetInteger("spell",1);
        das.effects[uff] = "Sparkstormdamage";
    }
    public void Sparkstormdamage(int strength)
    {
        Debug.Log(das.effects[uff]);
        foreach(GameObject obj in getroffen)
        {
            obj.SendMessage("MagicHit",new MagicHit(strength/5,strength/5,"fire","burn"));
        }
        uff++;
    }
    public IEnumerator Delete()
    {
        yield return new WaitForSeconds(0.5f);
        Destroy(this.gameObject);
    }
}
