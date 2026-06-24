using UnityEngine;

public class SetaVaiEVem : MonoBehaviour
{
    [Header("Configuração")]
    [Tooltip("Velocidade do movimento de vai e vem.")]
    public float velocidade = 5f;

    [Tooltip("Distância máxima que a seta vai percorrer.")]
    public float distancia = 0.2f;

    // Precisamos guardar o local original da seta para ela saber para onde voltar
    private Vector3 posicaoInicial;

    void Start()
    {
        // Salva as coordenadas iniciais da seta assim que ela aparece na cena
        posicaoInicial = transform.localPosition;
    }

    void Update()
    {
        // O Mathf.Sin gera um valor que flutua suavemente entre -1 e 1 conforme o tempo passa.
        // Multiplicamos isso pela distância para definir o tamanho do pulso.
        float deslocamento = Mathf.Sin(Time.time * velocidade) * distancia;

        // Aplica o deslocamento no eixo Z (profundidade/frente).
        // Se a sua seta mover de lado em vez de para frente, mude o 'deslocamento' de lugar no Vector3:
        // Ex: new Vector3(deslocamento, 0, 0) para eixo X, ou new Vector3(0, deslocamento, 0) para eixo Y.
        transform.localPosition = posicaoInicial + new Vector3(0, 0, deslocamento);
    }
}