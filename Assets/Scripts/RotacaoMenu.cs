using UnityEngine;

public class RotacaoMenu : MonoBehaviour
{
    [Header("Configuração")]
    [Tooltip("Velocidade do giro. Valores positivos giram para um lado, negativos para o outro.")]
    public float velocidadeGiro = 15f;

    void Update()
    {
        // Gira o objeto no eixo Y (Vertical) constantemente, de forma suave
        transform.Rotate(0, velocidadeGiro * Time.deltaTime, 0);
    }
}