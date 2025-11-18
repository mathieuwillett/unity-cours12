using extOSC;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;


public class Player : MonoBehaviour
{
    public float torqueForce = 1f;
    public float jumpForce = 5f;

    public float checkRadius = 0.1f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;

    public extOSC.OSCReceiver oscReceiver;

    public bool droite;
    public bool gauche;
    float encodeurTrue;

    private int etatEnMemoire = 1;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        oscReceiver.Bind("/change", TraiterOscChange);
        oscReceiver.Bind("/boutonEncodeur", TraiterOscBouton);
    }


    void TraiterOscChange(OSCMessage message)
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
        int change = message.Values[0].IntValue;
        Debug.Log("change " + change);

        if (change < 0)
        {
            droite = false;
            gauche = true;
        }
        else if (change > 0)
        {
            droite = true;
            gauche = false;
        }
        else
        {
            droite = false;
            gauche = false;
        }

        if (droite == true)
        {
            rb.AddTorque(-torqueForce * change);
        }
        if (gauche == true)
        {
            rb.AddTorque(torqueForce * -change);
        }
    }

    void TraiterOscBouton(OSCMessage message)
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
        int boutonEncodeur = message.Values[0].IntValue;
        //Debug.Log("bouton " + boutonEncodeur);

        int nouveauEtat = boutonEncodeur;// REMPLACER ici les ... par le code qui permet de récuérer la nouvelle donnée du flux
        if (etatEnMemoire != nouveauEtat)
        { // Le code compare le nouvel etat avec l'etat en mémoire
            etatEnMemoire = nouveauEtat; // Le code met à jour l'état mémorisé
            if (nouveauEtat == 0)
            {
                // METTRE ici le code pour lorsque le bouton est appuyé
                if (IsGrounded())
                {
                    rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
                }
            }
            else
            {
                // METTRE ici le code pour lorsque le bouton est relaché
            }
        }
    }

    void FixedUpdate()
    {

        // Roll left/right
        if (Input.GetKey(KeyCode.RightArrow) || droite == true)
        {
            rb.AddTorque(-torqueForce); // clockwise
        }
        if (Input.GetKey(KeyCode.LeftArrow) || gauche == true)
        {
            rb.AddTorque(torqueForce); // counter-clockwise
        }
    }


    void Update()
    {
        // Jump
        // GetKeyDown() does not work in FixedUpdate()
        if (Input.GetKeyDown(KeyCode.UpArrow)) 
        {
            if (IsGrounded())
            {
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            }
        }
    }

    public bool IsGrounded()
    {
        float extraHeight = 0.1f;
        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            Vector2.down,
            GetComponent<CircleCollider2D>().radius + extraHeight,
            groundLayer
        );
        return hit.collider != null;
    }
}
