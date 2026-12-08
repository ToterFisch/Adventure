using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Tilemaps;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;
using System;
using System.Linq;
public class MagicalHitScript : MonoBehaviour
{
    public int leben;
    
    /*public int fire;
    public float firestop;
    public int ice;
    public float icestop;
    public int poison;
    public float poisonstop;*/
    public float timer;
    public int timecounter;
    public Dictionary<string, int> dick = new Dictionary<string, int>{{"fire",0},{"poison",0},{"ice",0}};
    public Dictionary<string, int> dicktimes = new Dictionary<string, int>{{"fire",5},{"poison",5},{"ice",5}};
    public Dictionary<int, string> getnames = new Dictionary<int, string>{{0,"fire"},{1,"poison"},{2,"ice"}};
    public float speedbefore;
    public float speed;
    public effectanimationsscript effects;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        speedbefore = 0;
        effects.anna.SetInteger("effect",1);
    }

    // Update is called once per frame
    void Update()
    {
        if (dick["ice"] == 0 && speedbefore != 0)
        {
            speed = speedbefore;
            speedbefore = 0;
        }
        if (timer < 1)
        {
            timer = timer + Time.deltaTime;
        }
        else
        {
            timer = 0;
            timecounter++;
        }
        for (int i = 0; i< dick.Count; i++)
        {
            
            //Debug.Log(getnames[i]+dick[getnames[i]]);
            if (dick[getnames[i]] > 0 && dicktimes[getnames[i]] == timecounter%(dicktimes[getnames[i]]+1) && timer == 0) //the &&timer == 0 was missing 
            {
                Debug.Log(getnames[i]+dick[getnames[i]]+" timer:"+timer);
                this.gameObject.SendMessage(getnames[i]);
            }
            else if (dick[getnames[i]] <= 0 && dicktimes[getnames[i]] == timecounter%(dicktimes[getnames[i]]+1) && timer == 0)
            {
                Debug.Log(getnames[i]+dick[getnames[i]]+" timer:"+timer+"deinemudda");
                effects.anna.SetInteger("effect",0);
            }
        }
        //Debug.Log((timecounter%(dicktimes[getnames[0]]+1))+getnames[0]);
        
    }
    public void fire()
    {
        this.gameObject.SendMessage("Hit",new swordattakskript.values(dick["fire"],"burn"));
        dick["fire"] = dick["fire"]/2;
        effects.anna.SetInteger("effect",2);
        Debug.Log("fire" + dick["fire"]+"anna"+effects.anna.GetInteger("effect"));
    }
    public void poison()
    {
        this.gameObject.SendMessage("Hit",new swordattakskript.values(leben/5,"poison"));
        dick["poison"] --;
        effects.anna.SetInteger("effect",3);
    }
    public void ice()
    {
        this.gameObject.SendMessage("Hit",new swordattakskript.values(leben/10,"frost"));
        
        if (speedbefore != 0)
        {
            speedbefore = speed;
            speed = speed/2;
        }
        effects.anna.SetInteger("effect",1);
        dick["ice"] --;
    }
    public void MagicHit(RangedSpellScript.MagicHit hit)
    {
        dick[hit.effect] += hit.value;
        this.gameObject.SendMessage("Hit",new swordattakskript.values(hit.damage,hit.schadensart));
        
    }
    
}
