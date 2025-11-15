using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenuObject;
    [SerializeField] private GameObject gameOverMenu;
    [SerializeField] private GameObject gameFinishMenu;
    private InputSystem inputActions;
    public static bool pauseState;
    private void Start()
    {

        pauseMenuObject.SetActive(false); //Makes the menu invisible at the start.
        pauseState = false;  // Game starts unpaused

        inputActions = new InputSystem();
        inputActions.UI.Enable();

        inputActions.UI.Pause.performed += ToggleMenue;

    }


    private void Update()
    {
        
        if (gameOverMenu.activeSelf || gameFinishMenu.activeSelf)
        {
            pauseMenuObject.SetActive(false);
            inputActions.UI.Disable();
            return;
        }

        pauseMenuObject.SetActive(pauseState);
    
    }

    public void Resume()
    {
        pauseState = false;
        Time.timeScale = 1;
    }

    public void Restart()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void ToggleMenue(InputAction.CallbackContext context)
    {
        pauseState = !pauseState;
    }
}
