using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
<<<<<<< HEAD

    public GameObject gameOverText;
    public bool gameOver = false;
    public static GameController instance;
    // Start is called before the first frame update
=======
    public GameObject gameOverText;
    public bool gameOver = false;

    public static GameController instance;
>>>>>>> e5817ffe2fca3cc5493428e6e71f026ddbecea87

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }
<<<<<<< HEAD
=======
    // Start is called before the first frame update
>>>>>>> e5817ffe2fca3cc5493428e6e71f026ddbecea87
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (gameOver == true && (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)))
        {
<<<<<<< HEAD
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
=======

            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

>>>>>>> e5817ffe2fca3cc5493428e6e71f026ddbecea87
    public void BirdDied()
    {
        gameOverText.SetActive(true);
        gameOver = true;
    }
}
