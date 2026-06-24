using UnityEngine;
using UnityEngine.SceneManagement; // Adicione esta linha para poder trocar de cena

public class TrocarCena : MonoBehaviour
{
    // Criamos esta função "public" para que ela apareça no menu do botão
    public void IrParaCamera()
    {
        // Certifique-se de que o nome entre aspas é o nome da sua cena de AR
        SceneManager.LoadScene("SampleScene");
    }
}