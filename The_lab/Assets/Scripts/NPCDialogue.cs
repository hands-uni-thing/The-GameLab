using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCDialogue : MonoBehaviour
{
    public DialogueManager dialogue;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            string[] dialogues =
            {
                "Red Riding Hood: Hello, stranger. You are one bizarre, inconceivable, amalgamation of a creature. Care for a cup of tea?",
                "Bobby: I'm Bobby! I'm just a dude... also are you British or something?",
                "Red Riding Hood: Irrelevant. My offer still stands, if the soul is willing.",
                "Bobby: Well... I want out but a cup of tea does sound like.",
                "A great thing.",
                "Red Riding Hood: Heh, predictable. Stranger.",
            };
            dialogue.SetSentences(dialogues);
            dialogue.StartCoroutine(dialogue.TypeDialogue());

            Destroy(GetComponent<BoxCollider2D>(), 5f);
        }
    }
}
