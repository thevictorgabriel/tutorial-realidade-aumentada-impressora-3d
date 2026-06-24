using UnityEngine;
using UnityEngine.SceneManagement; // Biblioteca obrigatória para trocar de cena

public class GerenciadorDeCenas : MonoBehaviour
{
    // Função para o botão "X" na cena de Realidade Aumentada
    public void VoltarParaMenu()
    {
        // Substitua "MenuScene" pelo nome exato do arquivo da sua cena de Menu
        SceneManager.LoadScene("MenuScene");
    }

    // Função para o botão "Sair" na cena de Menu
    public void FecharAplicativo()
    {
        Debug.Log("O aplicativo foi fechado!");
        // O Application.Quit só funciona no celular/PC instalado. 
        // No editor da Unity, usamos o Debug.Log para avisar que deu certo.
        Application.Quit();
    }
}