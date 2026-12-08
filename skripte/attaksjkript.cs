using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;

public class attackscript : MonoBehaviour
{
    public MainMagicUIScript magic;
    public GameObject swordattack;
    public GameObject hammerattack;
    public GameObject lanceattack;
    public Transform player;
    public float distanceFromPlayer;
    public float speed;
    public bool cando2;
    public bool cando;
    public string todo;
    public inventory invman;
    public playermovement uiman;
    public feldscript feld;
    public void Start()
    {
        uiman = GameObject.Find("Player").GetComponent<playermovement>();
        cando=true;
        cando2=true;
        invman = GameObject.Find("Manger").GetComponent<inventory>();
        feld = GameObject.Find("feld").GetComponent<feldscript>();
    }
    public void Update()
    {
        //this skript was written by ai because i didnt want to do it, i will update it with my own version at some point i hope
        //just hate this math stuff
        Vector3 mousePosition =
            Camera.main.ScreenToWorldPoint(Input.mousePosition);

        mousePosition.z = player.position.z;

        Vector3 direction =
            mousePosition - player.position;

        direction.z = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        direction.Normalize();

        // Objekt mit Abstand zum Spieler platzieren
        transform.position =
            player.position + direction * distanceFromPlayer;

        // Objekt selbst zur Maus ausrichten
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        transform.rotation =
            Quaternion.Euler(0f, 0f, angle);
        //this part is written by me again



        if(Input.GetMouseButtonDown(0) && uiman.uiopen == null)
        {
            int layerMask = LayerMask.GetMask("truhe","npc","Default");
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero, Mathf.Infinity, layerMask);
            if(hit.collider != null){
                if (hit.collider.gameObject.transform.CompareTag("truhe")){
                    hit.collider.gameObject.SendMessage("Offnen");
                }
                else if(hit.collider.gameObject.transform.CompareTag("drop")){
                    hit.collider.gameObject.SendMessage("aufheben",GameObject.Find("Player"));
                }
                else if(hit.collider.gameObject.transform.CompareTag("npc")){
                    hit.collider.gameObject.SendMessage("Angesprochen");
                }
                else if (hit.collider.gameObject.transform.CompareTag("attack"))
                {
                    hit.collider.gameObject.SendMessage("Pariert");
                }
                
            }
            else if (cando==true){
                this.gameObject.SendMessage(invman.donned[3].angriffsart,3);
                Debug.Log(invman.donned[3].art);
                cando = false;
                StartCoroutine(makeready(3));
            }
        }
        if(Input.GetMouseButtonDown(1) && uiman.uiopen == null)
        {
            if (cando2==true){
                
                this.gameObject.SendMessage(invman.donned[4].angriffsart,4);
                Debug.Log(invman.donned[4].art);
                cando2 = false;
                StartCoroutine(makeready2(4));
            }
        }
    }
    public void sword(int i){
        GameObject swordle = Instantiate(swordattack,transform.position,transform.rotation);
        
        swordle.transform.Rotate(new Vector3(0,0,-90));
        swordle.transform.SetParent(player);
        swordle.GetComponent<swordattakskript>().werte = new swordattakskript.values(invman.donned[i].schaden,invman.donned[i].schadensart);
        
    }
    public void hammer(int i){
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = player.position.z;
        Vector3 direction = mousePosition - player.position;
        direction.z = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        direction.Normalize();

        transform.position = player.position + direction * hammerattack.GetComponent<swordattakskript>().distanceFromPlayer;
        GameObject hamle = Instantiate(hammerattack,transform.position,transform.rotation);
        hamle.transform.Rotate(new Vector3(0,0,-90));
        hamle.transform.SetParent(player);
        hamle.GetComponent<swordattakskript>().werte = new swordattakskript.values(invman.donned[i].schaden,invman.donned[i].schadensart);
    }
    public void lance(int i){

        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = player.position.z;
        Vector3 direction = mousePosition - player.position;
        direction.z = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        direction.Normalize();

        transform.position = player.position + direction * hammerattack.GetComponent<swordattakskript>().distanceFromPlayer;

        GameObject lancle = Instantiate(lanceattack,transform.position,transform.rotation);
        lancle.transform.SetParent(player);
        lancle.transform.Rotate(new Vector3(0,0,-90));
        lancle.GetComponent<swordattakskript>().werte = new swordattakskript.values(invman.donned[i].schaden,invman.donned[i].schadensart);
    }
    public void harvest()
    {
        feld.Harvest();
    }
    public void seed()
    {
        feld.PlantDown();
    }
    public IEnumerator makeready(int wepint)
    {
        
        yield return new WaitForSeconds(invman.donned[wepint].geschw);
        cando=true;
    }
    public IEnumerator makeready2(int wepint)
    {
        
        yield return new WaitForSeconds(invman.donned[wepint].geschw);
        cando2=true;
    }
    public void Q()
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = player.position.z;
        Vector3 direction = mousePosition - player.position;
        direction.z = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        direction.Normalize();

        transform.position = player.position + direction * distanceFromPlayer/2;
        GameObject spello = Instantiate(magic.RangedSpell,transform.position,transform.rotation);
        Debug.Log("casting spell");
        spello.transform.Rotate(new Vector3(0,0,-90));
        spello.GetComponent<RangedSpellScript>().das = new MainMagicUIScript.Spell(new List<string>(magic.spellpos.Effects),magic.spellpos.strength,null,0f,0,null,null);
        //the solution for the one code line above was found with the help of AI i tried to find a way to make it work but was to stupid, it was this piece of code: new List<string>(magic.spellpos.Effects)

    }
}
