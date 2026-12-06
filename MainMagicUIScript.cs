using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Tilemaps;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
public class MainMagicUIScript : MonoBehaviour
{
    public GameObject currenttier;
    public GameObject buildSpace;
    public SpellBuildScript builder;
    public GameObject inventorylist;
    public GameObject SpellUI;
    public GameObject RangedSpell;
    public GameObject effectcontent;
    public GameObject lastone;
    public GameObject spellcontent;
    [System.Serializable]
    public class Spell
    {
        public List<string> effects;
        public List<int> strength;
        public string name;
        public float cooldown;
        public int manacost;//not shure if im gonna need this
        public string description;
        public Sprite bild;
        public Spell(List<string> effects,List<int> strength,string name,float cooldown,int manacost,string description,Sprite bild)
        {
            this.effects = effects;
            this.strength = strength;
            this.name = name;
            this.cooldown = cooldown;
            this.manacost = manacost;
            this.description = description;
            this.bild = bild;
        }
        public List<string> Effects
        {
            get
            {
                return effects;
            }
            set
            {
                effects = value;
            }
        }
        public List<int> Strength
        {
            get
            {
                return strength;
            }
            set
            {
                strength = value;
            }
        }
        /*public List<string> GetEffects()
        {
            return effects;
        }
        public List<int> GetStrength()
        {
            return strength;
        }*/
    }
    public List<Spell> spellsowned = new List<Spell>();
    public Spell[] spellsequipped = new Spell[5];
    public Spell spellpos;
    public Image spellposimage;
    public playermovement uiman;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //uiman = GameObject.Find("Player").GetComponent<playermovement>(); doesnt work because hasnt started yet
        spellpos = null;
    }

    // Update is called once per frame
    void Update()
    {
        if (spellpos != null)
        {
            spellposimage.sprite = spellpos.bild;
        }
    }
    
    public void C()
    {
        Debug.Log("inthis");
        Debug.Log(uiman.uiopen + "and" + buildSpace.activeInHierarchy);
        if(uiman.uiopen == null && buildSpace.activeInHierarchy != true){
            Debug.Log("1");
            this.gameObject.SetActive(true);
            uiman.uiopen = this.gameObject;
            Aufreihen(spellsowned,spellcontent,SpellUI,"doesntmatter");

        }
        else if (uiman.uiopen == buildSpace)
        {
            Debug.Log("2");
            currenttier.SendMessage("SendHome");
            uiman.currentspell = null;
            foreach(Transform child in effectcontent.transform)
            {
                Destroy(child.gameObject);
            }
            currenttier.SetActive(false);
            buildSpace.SetActive(false);
            uiman.uiopen = null;
        }
        else
        {
            Debug.Log("3");
            Escape();
        }
    }
    public void Escape()
    {
        
        if(buildSpace.activeInHierarchy == true){
            uiman.currentspell = null;
            Debug.Log("inescape");
            currenttier.SendMessage("SendHome");
            foreach(Transform child in effectcontent.transform)
            {
                Destroy(child.gameObject);
            }
            currenttier.SetActive(false);
            buildSpace.SetActive(false);
            this.gameObject.SetActive(true);
            uiman.uiopen = this.gameObject;
            Aufreihen(spellsowned,spellcontent,SpellUI,"doesntmatter");
        }
            
        else if(this.gameObject.activeInHierarchy == true)
        {
            foreach(Transform child in spellcontent.transform)
            {
                Destroy(child.gameObject);
            }
            this.gameObject.SetActive(false);
            uiman.uiopen = null;
        }
    }
    public void OpenBuildSpace(GameObject tier)
    {
        foreach(Transform child in spellcontent.transform)
        {
            Destroy(child.gameObject);
        }
        buildSpace.SetActive(true);
        builder.currentier = tier;
        currenttier = tier;
        builder.Aufreihen(builder.stuffowned,builder.effectinvcontent,builder.spellui,"penis");
        uiman.uiopen = buildSpace;
        tier.SetActive(true);
        this.gameObject.SetActive(false);
    }
    public void Aufreihen(List<Spell> das,GameObject content,GameObject ui, string was)
    {
        for (int i = 0; i < das.Count; i++)
        {
            GameObject obj = Instantiate(ui, Vector3.zero, Quaternion.identity);
            obj.transform.SetParent(content.transform);
            spelluiinvscript script = obj.GetComponent<spelluiinvscript>();
            script.das = das[i];
        }
    }
    public void StartWriting(GameObject obj)
    {
        if (obj != uiman.uiopen)
        {
            lastone = uiman.uiopen;
            uiman.uiopen = obj;
        }
        
    }
    public void StopWriting(GameObject obj)
    {
        if (obj == uiman.uiopen)
        {
            uiman.uiopen = lastone;
        }
        
    }
    public void Abreihen(GameObject content)
    {
        foreach(Transform child in content.transform)
        {
            Debug.Log(child.name);
            Destroy(child.gameObject);
        }
    }
}
