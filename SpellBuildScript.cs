using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Tilemaps;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
public class SpellBuildScript : MonoBehaviour
{
    public TMP_Text[] effecttexts = new TMP_Text[3];
    // 1:name,2:cooldown,3:description
    public Image effectbild;
    public TMP_Text[] factortexts = new TMP_Text[4];
    // 1:name,2:strength,3:cooldown,4:description
    public GameObject currentier;
    public GameObject spellui;
    public GameObject effectinvcontent;
    public GameObject inspected;
    public GameObject effectdisplay;
    public GameObject numberdisplay;
    [System.Serializable] //this was why i couldnt see it in the editor
    public class Effect
    {
        public string name;
        public Sprite image;
        public int strength;
        public string description;
        public float cooldown;
        public string type;
        public Effect(string name, Sprite image, string description , int strength,float cooldown,string type)
        {
            this.name = name;
            this.image = image;
            this.description = description;
            this.strength = strength;
            this.cooldown = cooldown;
            this.type = type;
        }
    }

    public List<Effect> effectsowned;
    public List<Effect> factorsowned;
    public List<Effect> multiplierowned;
    public List<Effect> stuffowned;
    public Effect[] juststuff;
    public MainMagicUIScript maini;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        
    }
    
    // Update is called once per frame
    void Update()
    {
        
        if (inspected != null)
        {
            uiinvscript scrub = inspected.GetComponent<uiinvscript>();
            if (scrub.das.type == "effect")
            {
                effectdisplay.SetActive(true);
                effecttexts[0].text = scrub.das.name;
                effecttexts[1].text = scrub.das.cooldown.ToString();
                effecttexts[2].text = scrub.das.description;
                effectbild.sprite = scrub.das.image;
            }
            else if (scrub.das.type == "factor")
            {
                numberdisplay.SetActive(true);
                factortexts[0].text = scrub.das.name;
                factortexts[1].text = scrub.das.strength.ToString();
                factortexts[2].text = scrub.das.cooldown.ToString();
                factortexts[3].text = scrub.das.description;
            }
            else if (scrub.das.type == "multiplier")
            {
                numberdisplay.SetActive(true);
                factortexts[0].text = scrub.das.name;
                factortexts[1].text = scrub.das.strength.ToString();
                factortexts[2].text = scrub.das.cooldown.ToString();
                factortexts[3].text = scrub.das.description;
            }
        }
        else
        {
            effectdisplay.SetActive(false);
            numberdisplay.SetActive(false);
        }
    }
    public void SpellSpeichern()
    {
        tierscript tier = currentier.GetComponent<tierscript>();
        tier.MachMathe();
        MainMagicUIScript.Spell  newone = new MainMagicUIScript.Spell(new List<string>(),new List<int>(),"",0f,0,"",null);
        newone.name = tier.name;
        newone.description = tier.description;
        newone.effects.Add(tier.maineffectr.das.name);
        newone.strength.Add(tier.mainstrength);
        newone.effects.Add(tier.sideeffect1);
        newone.strength.Add(tier.sidestrength1);
        newone.effects.Add(tier.sideeffect2);
        newone.strength.Add(tier.sidestrength2);
        newone.effects.Add(tier.sideeffect3);
        newone.strength.Add(tier.sidestrength3);
        newone.effects.Add(tier.sideeffect4);
        newone.strength.Add(tier.sidestrength4);
        newone.effects.Add(tier.sideeffect5);
        newone.strength.Add(tier.sidestrength5);
        newone.effects.Add(tier.sideeffect6);
        newone.strength.Add(tier.sidestrength6);
        newone.cooldown = tier.cooldown;
        newone.bild = tier.maineffectr.das.image;
        maini.spellsowned.Add(newone);
    }
    public void Anzeigen(Effect das)
    {
        if (das.type == "effect")
        {
            effecttexts[0].text = das.name;
            effecttexts[1].text = das.cooldown.ToString();
            effecttexts[2].text = das.description;
            effectbild.sprite = das.image;
        }
    }
    public void Aufreihen(List<Effect> das,GameObject content,GameObject ui, string was)
    {
        for (int i = 0; i < das.Count; i++)
        {
            GameObject obj = Instantiate(ui, Vector3.zero, Quaternion.identity);
            obj.transform.SetParent(content.transform);
            uiinvscript script = obj.GetComponent<uiinvscript>();
            script.das = das[i];
        }
    }
    public void Schließen(GameObject content)
    {
        foreach(Transform child in content.transform)
        {
            Debug.Log(child.name);
            Destroy(child.gameObject);
        }
    }
}
