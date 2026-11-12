using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheLastSection
{
    public sealed class SceneFlow : MonoBehaviour
    {
        [SerializeField] private string menuScene = "MenuPrincipal";
        [SerializeField] private string cinemaScene = "CinemaPrototipo";

        public void PlayCinema()
        {
            SceneManager.LoadScene(cinemaScene);
        }

        public void OpenMenu()
        {
            SceneManager.LoadScene(menuScene);
        }
    }
}
