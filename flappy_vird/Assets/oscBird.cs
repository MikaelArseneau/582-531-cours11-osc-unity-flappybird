using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using extOSC;

public class oscBird : MonoBehaviour
{
    public extOSC.OSCReceiver oscReceiver;

    // Start is called before the first frame update
    void Start()
    {
        oscReceiver.Bind("/bouton", TraiterOscAngle);

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void TraiterOscAngle(OSCMessage message)
{
// Si le message n'a pas d'argument ou l'argument n'est pas un Int on l'ignore
    if (message.Values.Count == 0)
    {
        Debug.Log("No value in OSC message");
        return;
    }
        
    if (message.Values[0].Type != OSCValueType.Int)
    {
        Debug.Log("Value in message is not an Int");
        return;
    }

    // Récupérer la valeur de l’angle depuis le message OSC
    int value = message.Values[0].IntValue;   
}

}
