using UnityEngine;
using UnityEngine.UI;
using UnityEngine;
using extOSC;

[DefaultExecutionOrder(-1)]
public class GameManager : MonoBehaviour
{
    public extOSC.OSCReceiver oscReceiver;
    

    public static GameManager Instance { get; private set; }

    [SerializeField] private Player player;
    [SerializeField] private Spawner spawner;
    [SerializeField] private Parallax ground;
    [SerializeField] private Text scoreText;
   // [SerializeField] private GameObject playButton;
    [SerializeField] private GameObject gameOver;
    private int etatEnMemoire = 1; // Le code initalise l'état initial du bouton comme relâché
    public int score { get; private set; } = 0;

    public extOSC.OSCTransmitter oscTransmitter;

    private bool isPlaying = false;
    public void Flappy(OSCMessage message)
    {
        int nouveauEtat = message.Values[0].IntValue;   // REMPLACER ici les ... par le code qui permet de récuérer la nouvelle donnée du flux
        if (etatEnMemoire != nouveauEtat)
        { // Le code compare le nouvel etat avec l'etat en mémoire
            etatEnMemoire = nouveauEtat; // Le code met à jour l'état mémorisé
            if (!isPlaying && nouveauEtat == 0)
            {
                Play();
            }
            else
            {

            }

        }
    }
    private void Awake()
    {
        oscReceiver.Bind("/bouton", Flappy);
        if (Instance != null) {
            DestroyImmediate(gameObject);
        } else {
            Instance = this;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) {
            Instance = null;
        }
    }

    public bool IsPlaying() {
        return isPlaying;
    }

    private void Start()
    {
        Stop();
        oscReceiver.Bind("/bouton", Flappy);
    }

    public void Stop()
    {
        //Time.timeScale = 0f;
        player.enabled = false;
        spawner.enabled = false;
        ground.enabled = false;
        Pipes[] pipes = FindObjectsOfType<Pipes>();

        for (int i = 0; i < pipes.Length; i++) {
            pipes[i].enabled = false;
        }

        isPlaying = false;
    }

    public void Play()
    {
        score = 0;
        scoreText.text = score.ToString();

        //playButton.SetActive(false);
        gameOver.SetActive(false);

        //Time.timeScale = 1f;
        player.enabled = true;
        spawner.enabled = true;
        ground.enabled = true;

        Pipes[] pipes = FindObjectsOfType<Pipes>();

        for (int i = 0; i < pipes.Length; i++) {
            Destroy(pipes[i].gameObject);
        }

        isPlaying = true;

        var oSCMessage = new OSCMessage("/pixel");  // CHANGER l'adresse /pixel pour l'adresse désirée
        oSCMessage.AddValue(OSCValue.Int(0)); // Ajoute l'entier 255
        oSCMessage.AddValue(OSCValue.Int(255)); // Ajoute un autre 255
        oSCMessage.AddValue(OSCValue.Int(0)); // Ajoute un troisième 255
        oscTransmitter.Send(oSCMessage);
        Debug.Log(oSCMessage);
    }

    public void GameOver()
    {
        //.SetActive(true);
        gameOver.SetActive(true);
        var oSCMessage = new OSCMessage("/pixel");  // CHANGER l'adresse /pixel pour l'adresse désirée
        oSCMessage.AddValue(OSCValue.Int(255)); // Ajoute l'entier 255
        oSCMessage.AddValue(OSCValue.Int(0)); // Ajoute un autre 255
        oSCMessage.AddValue(OSCValue.Int(0)); // Ajoute un troisième 255

        oscTransmitter.Send(oSCMessage);
        Debug.Log(oSCMessage);
        Stop();
    }

    public void IncreaseScore()
    {
        score++;
        scoreText.text = score.ToString();
    }

    public void Update()
    {
        

        if (!isPlaying && (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))) {
            Play();
            
        }
      
    }


}
