using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class GerenciadorTextos : MonoBehaviour
{
    [Header("Configurações da UI")]
    [SerializeField] private TMP_Text campoTextoUI;

    [Header("Conteúdo")]
    private List<string> listaDeTextos = new List<string>()
    {
        "1. Inspeção Visual: Verifique se a impressora está limpa, sem resíduos de impressões anteriores na mesa ou no bico extrusor",
        "2. Verificar Conexões: Verifique o encaixe firme de todos os cabos e confirme se a chave de tensão (110V/220V) está correta",
        "3. Ligue a impressora, conectando seu cabo de alimentação na tomada e pressionando o botão principal",
        "4. Certifique-se de que o carretel de filamento está corretamente posicionado no suporte",
        "5. Acesse o menu através do botão de controle para pré-aquecimento do bico de injeção (Nozzle)",
        "6. Aquecimento: No menu, vá em Control > Temperature > Nozzle e ajuste a temperatura do seu material (ex: PLA a ~200°C)",
        "7. Filamento: Com o bico quente, pressione a trava do extrusor e insira o filamento até que ele comece a sair pelo bico (Nozzle)",
        "8. Observe se o filamento derretido começa a sair pelo bico. Se necessário, utilize a função \"Extrude\" para forçar a passagem de material",
        "9. Preparar Nivelamento: Selecione Prepare > Auto Home e aguarde. Depois, vá em Prepare > Disable Steppers para liberar os motores",
        "10. Mova o bico para os quatro cantos e centro da mesa de impressão, conforme a imagem, e ajuste o parafuso de nivelamento da altura da mesa de impressão",
        "11. Calibração: Coloque um papel sulfite entre o bico e a mesa. Ajuste as roldanas até o papel raspar levemente ao ser movido, sem prender",
        "12. Repita o processo pelo menos duas vezes para garantir a precisão",
        "13. Borrife álcool isopropílico em um pano limpo e passe sobre toda a superfície da mesa para remover poeira e oleosidade",
        "14. Preparar Mesa: Em mesas de vidro liso, aplique 5 gotas de adesivo líquido e espalhe com um pano para a peça não soltar",
        "15. Transfira o arquivo desejado inserindo o cartão SD na impressora com o arquivo fatiado no software de fatiamento (CURA)",
        "16. Para Remover ou Inserir o cartão com mais segurança desligue a impressora 3D e após inserir o cartão com o código do modelo desejado, ligar novamente a impressora",
        "17. Imprimir: No menu selecione Print from SD no menu e escolha o seu arquivo \".gcode\". A impressora iniciará o aquecimento",
        "18. Monitorar a Primeira Camada: ACOMPANHE ATENTAMENTE A IMPRESSÃO DA PRIMEIRA CAMADA. Esta é a base para o sucesso de toda a impressão",
        "19. Primeira Camada: O filamento depositado deve ficar levemente \"esmagado\". Se ficar redondo, o bico está muito longe; se falhar, está perto demais",
        "20. Correção: Se a peça não colar na primeira camada, cancele em Stop Print, limpe a mesa, refaça o nivelamento e reinicie",
        "21. Monitoramento: Verifique a impressão de tempos em tempos para evitar falhas como deslocamento de camadas ou \"espaguetes\" de filamento",
        "22. Remoção: Ao finalizar, aguarde a mesa esfriar (abaixo de 40°C). Nunca tente remover a peça com a mesa quente; ao esfriar, ela se soltará facilmente",
        "23. Se necessário, utilize a espátula com cuidado, deslizando-a sob uma das quinas da peça para descolá-la. Use óculos de segurança durante este processo",
        "24. Finalização: Retire os suportes com o alicate ou dedos, limpe a mesa para o próximo uso e desligue a impressora"
    };

    private int indexAtual = 0;

    void Start()
    {
        if (listaDeTextos.Count > 0 && campoTextoUI != null)
        {
            AtualizarTextoNaTela();
        }
        else
        {
            Debug.LogError("O campoTextoUI não foi associado no Inspector.");
        }
    }

    // Permite que a impressora descubra em qual passo a UI está
    public int PegarIndexAtual()
    {
        return indexAtual;
    }

    public void AvancarTexto()
    {
        if (listaDeTextos.Count == 0) return;
        indexAtual++;
        if (indexAtual >= listaDeTextos.Count) indexAtual = 0;
        AtualizarTextoNaTela();
    }

    public void VoltarTexto()
    {
        if (listaDeTextos.Count == 0) return;
        indexAtual--;
        if (indexAtual < 0) indexAtual = listaDeTextos.Count - 1;
        AtualizarTextoNaTela();
    }

    private void AtualizarTextoNaTela()
    {
        campoTextoUI.text = listaDeTextos[indexAtual];

        // Procura a impressora e avisa ela para mudar a seta
        SincronizadorIndicadores impressora = FindFirstObjectByType<SincronizadorIndicadores>();
        if (impressora != null)
        {
            impressora.MostrarSeta(indexAtual);
        }
    }
}