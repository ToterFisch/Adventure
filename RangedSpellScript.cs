using UnityEngine;

public class RangedSpellScript : MonoBehaviour
{
    public MainMagicUIScript.Spell das;
    public List<GameObject> getroffen = new List<GameObject>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        getroffen.Add(collision.gameObject);
        for(int i = 0; i < das.effects.Count; i++)
        {
            if (das.effects[i] != null)
            {
                this.gameObject.SendMessage(das.effects[i],das.strength[i]);
            }
        }

    }
}
