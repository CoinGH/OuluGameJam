using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

[Serializable]
public struct DeathDialogues
{
    public Dialogue[] dialogue;
}
public class DeathCounter : MonoBehaviour
{
    [SerializeField] public DeathDialogues[] player1DeathDialogues;
    [SerializeField] public DeathDialogues[] player2DeathDialogues;
    public int discrepancyToTriggerDialogue = 7;
    private int player1Deaths, player2Deaths;
    public void OnDeath(GameObject player)
    {
        if (player.name == "Player1")
        {
            player1Deaths++;
        }
        else if (player.name == "Player2")
        {
            player2Deaths++;
        }
        Debug.Log(player1Deaths + " player1Deaths " + player2Deaths + " player2Deaths");

        if (player1Deaths >= player2Deaths + discrepancyToTriggerDialogue)
        {
            DialogueManager DM = GameObject.Find("DialogueManager").GetComponent<DialogueManager>();
            int i = Random.Range(0, player1DeathDialogues.Length);
            DM.displayDialogue(player1DeathDialogues[i].dialogue);
            player1Deaths = 0;
            player2Deaths = 0;
        }
        if (player2Deaths >= player1Deaths + discrepancyToTriggerDialogue)
        {
            DialogueManager DM = GameObject.Find("DialogueManager").GetComponent<DialogueManager>();
            int i = Random.Range(0, player2DeathDialogues.Length);
            DM.displayDialogue(player2DeathDialogues[i].dialogue);
            player1Deaths = 0;
            player2Deaths = 0;
        }
    }
}
