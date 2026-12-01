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
    public Collider2D col;
    public List<GameObject> getroffen = new List<GameObject>();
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
        col = this.gameObject.GetComponent<Collider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        getroffen.Add(collision.gameObject);
        this.gameObject.SendMessage(das.effects[uff],das.strength[uff]);
        uff++;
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
        foreach (GameObject obj in getroffen)
        {
            obj.SendMessage("MagicHit",new MagicHit(0,strength*2,"fire","fire"));
        }
        this.gameObject.SendMessage(das.effects[uff],das.strength[uff]);
        uff++;
    }
    public void Fireblast(int strength)
    {
        foreach(GameObject obj in getroffen)
        {
            obj.SendMessage("MagicHit",new MagicHit(strength,strength,"fire","blast"));
        }
        this.gameObject.SendMessage(das.effects[uff],das.strength[uff]);
        uff++;
    }
    public void Sparkstorm()
    {
        col.size.x = 2;
    }
}
