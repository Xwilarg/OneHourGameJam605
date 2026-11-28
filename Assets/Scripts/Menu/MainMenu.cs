using UnityEngine;
using UnityEngine.SceneManagement;

namespace OneHourJam.Menu
{
    public class MainMenu : MonoBehaviour
    {
        public void PlayGame()
        {
            SceneManager.LoadScene("Main");
        }
    }
}
