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
    /*public int fire;
    public float firestop;
    public int ice;
    public float icestop;
    public int poison;
    public float poisonstop;*/
    public float timer;
    public Dictionary<string, int> dick = new Dictionary<string, int>{{"fire",0},{"poison",0},{"ice",0}};
    public Dictionary<string, int> dicktimes = new Dictionary<string, int>{{"fire",0},{"poison",0},{"ice",0}};
    public Dictionary<int, string> getnames = new Dictionary<int, string>{{0,"fire"},{1,"poison"},{2,"ice"}};
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer = timer + Time.deltaTime;
      
    }
    public void MagicHit(RangedSpellScript.MagicHit hit)
    {
        dick[hit.effect] += 1;
        this.gameObject.SendMessage("Hit",new swordattakskript.values(hit.damage,hit.schadensart));
    }
    
}
