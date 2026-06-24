using UnityEngine;
using System.Collections.Generic;

public class SincronizadorIndicadores : MonoBehaviour
{
    [Header("Organize as Setas Aqui")]
    [Tooltip("Arraste as setas na mesma ordem dos textos do tutorial.")]
    public List<GameObject> listaDeSetas;

    void Start()
    {
        // Assim que a impressora aparece na câmera, ela pergunta para a UI qual seta deve acender
        GerenciadorTextos gerenciadorUI = FindFirstObjectByType<GerenciadorTextos>();
        if (gerenciadorUI != null)
        {
            MostrarSeta(gerenciadorUI.PegarIndexAtual());
        }
    }

    public void MostrarSeta(int indexDoTexto)
    {
        // 1. Apaga todas as setas para limpar a tela
        foreach (GameObject seta in listaDeSetas)
        {
            if (seta != null) seta.SetActive(false);
        }

        // 2. Acende apenas a seta correspondente ao texto atual
        if (indexDoTexto >= 0 && indexDoTexto < listaDeSetas.Count)
        {
            if (listaDeSetas[indexDoTexto] != null)
            {
                listaDeSetas[indexDoTexto].SetActive(true);
            }
        }
    }
}