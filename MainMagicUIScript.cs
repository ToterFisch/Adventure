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
    public GameObject effectcontent;
    public GameObject spellcontent;
    [System.Serializable]
    public class Spell
    {
        public List<string> effects;
        public List<int> strength;
        public string name;
        public float cooldown;
        public int manacost;//not shure if im gonna need this
        public Spell(List<string> effects,List<int> strength,string name,float cooldown,int manacost)
        {
            this.effects = effects;
            this.strength = strength;
            this.name = name;
            this.cooldown = cooldown;
            this.manacost = manacost;
        }
    }
    public List<Spell> spellsowned = new List<Spell>();
    public playermovement uiman;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        uiman = GameObject.Find("Player").GetComponent<playermovement>(); 
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void C()
    {
        if(uiman.uiopen == null && buildSpace.activeInHierarchy != true){
            this.gameObject.SetActive(true);
            anzeigendingens.SetActive(true);
            invan = true;
            invon(shoes,itemanzeigecontent,itemanzeige,null, lastone);
            uiman.uiopen = invents;
        }
        else if (uiman.uiopen == buildSpace)
        {
            foreach(Transform child in effectcontent.transform)
            {
                Destroy(child.gameObject);
            }
            //gonna need this later on
            currenttier.SetActive(false);
            buildSpace.SetActive(false);
            uiman.uiopen = null;
        }
        else
        {
            Escape();
        }
    }
    public void Escape()
    {
        
        if(this.gameObject.activeInHierarchy == true){
            foreach(Transform child in effectcontent.transform)
            {
                Destroy(child.gameObject);
            }
            //gonna need this later on
            currenttier.SetActive(false);
            buildSpace.SetActive(false);
            uiman.uiopen = null;
        }
            
        else if(invents.activeInHierarchy == true)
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
        buildSpace.SetActive(true);
        builder.currentier = tier;
        currenttier = tier;
        uiman.uiopen = buildSpace;
        tier.SetActive(true);
        this.gameObject.SetActive(false);
    }
    /*public void Aufreihen(List<Spell> das,GameObject content,GameObject ui, string was)
    {
        for (int i = 0; i < das.Count; i++)
        {
            GameObject obj = Instantiate(ui, Vector3.zero, Quaternion.identity);
            obj.transform.SetParent(content.transform);
            uiinvscript script = obj.GetComponent<uiinvscript>();
            script.das = das[i];
        }
    }*/
}
