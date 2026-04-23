using UnityEngine;
using UnityEngine.SceneManagement;

public class OpcionesMenu : MonoBehaviour
{
    public void vamosAjugar()
    {
        SceneManager.LoadSceneAsync(1);
    }

}
