using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SelectionShop : MonoBehaviour
{
    [Header("Design Dois")]
    public Image esquerda;
    public Image centro;
    public Image direita;

    public MascotSkin[] skins;

    [Header("Compra")]
    [SerializeField] private Button Comprar;
    [SerializeField] private Button Equipar;
    [SerializeField] private Button Equipado;

    [SerializeField] private TextMeshProUGUI precotxt;
    [SerializeField] private GameObject estrelaequipar;
    [SerializeField] private TextMeshProUGUI estrelastxt;

    [SerializeField] private int[] precos;

    private int indiceCentro = 0;
    private int Estrelas;

    // Personagem atualmente equipado
    private int personagemEquipado;

    private bool[] desbloqueado;

    private void Start()
    {
        // Cria a lista de personagens desbloqueados
        desbloqueado = new bool[skins.Length];

        // O primeiro personagem come�a desbloqueado
        desbloqueado[0] = true;

        // Carrega os personagens comprados
        for (int i = 1; i < skins.Length; i++)
        {
            desbloqueado[i] =
                PlayerPrefs.GetInt("Character_" + i, 0) == 1;
        }

        // Carrega as estrelas
        Estrelas =
            PlayerPrefs.GetInt("EstrelasDisponiveis", 0);

        // Carrega o personagem equipado
        personagemEquipado =
            PlayerPrefs.GetInt("CharacterEquipada", 0);

        AtualizarEstrelas();
        Atualizar();
    }

    private void Atualizar()
    {
        if (skins.Length == 0)
            return;

        // Sprite da esquerda
        esquerda.sprite =
            skins[(indiceCentro - 1 + skins.Length) % skins.Length].shopSprite;

        // Sprite do centro
        centro.sprite =
            skins[indiceCentro].shopSprite;

        // Sprite da direita
        direita.sprite =
            skins[(indiceCentro + 1) % skins.Length].shopSprite;

        AtualizarBotoes();
    }

    public void Direita()
    {
        indiceCentro = (indiceCentro + 1) % skins.Length;

        Atualizar();
    }

    public void Esquerda()
    {
        indiceCentro = (indiceCentro - 1 + skins.Length) % skins.Length;

        Atualizar();
    }

    private void AtualizarBotoes()
    {
        // PERSONAGEM N�O COMPRADO

        if (!desbloqueado[indiceCentro])
        {
            Comprar.gameObject.SetActive(true);
            Equipar.gameObject.SetActive(false);
            Equipado.gameObject.SetActive(false);

            estrelaequipar.SetActive(true);

            precotxt.text =
                skins[indiceCentro].price.ToString();

            Comprar.interactable =
                Estrelas >= skins[indiceCentro].price;

            return;
        }

        // PERSONAGEM EQUIPADO

        if (personagemEquipado == indiceCentro)
        {
            Comprar.gameObject.SetActive(false);
            Equipar.gameObject.SetActive(false);
            Equipado.gameObject.SetActive(true);

            estrelaequipar.SetActive(false);

            return;
        }

        // PERSONAGEM COMPRADO, MAS N�O EQUIPADO

        Comprar.gameObject.SetActive(false);
        Equipar.gameObject.SetActive(true);
        Equipado.gameObject.SetActive(false);

        estrelaequipar.SetActive(false);
    }

    public void ComprarSkin()
    {
        // Impede comprar uma skin j� desbloqueada
        if (desbloqueado[indiceCentro])
            return;

        // Impede comprar se n�o tiver estrelas suficientes
        if (Estrelas < skins[indiceCentro].price)
            return;

        // Retira as estrelas
        Estrelas -= skins[indiceCentro].price;

        // Desbloqueia o personagem
        desbloqueado[indiceCentro] = true;

        // Salva o personagem comprado
        PlayerPrefs.SetInt(
            "Character_" + indiceCentro,
            1
        );

        // Salva as estrelas
        PlayerPrefs.SetInt(
            "EstrelasDisponiveis",
            Estrelas
        );

        PlayerPrefs.Save();

        // Atualiza a quantidade de estrelas
        AtualizarEstrelas();

        // Atualiza os bot�es
        AtualizarBotoes();
    }

    public void EquiparPersonagem()
    {
        // S� permite equipar personagens comprados
        if (!desbloqueado[indiceCentro])
            return;

        // O personagem que est� no centro � equipado
        personagemEquipado = indiceCentro;

        // Salva o personagem equipado
        PlayerPrefs.SetInt(
            "CharacterEquipada",
            personagemEquipado
        );

        PlayerPrefs.Save();

        if(SkinManager.Instance != null) SkinManager.Instance.LoadEquippedSkin();

        // Atualiza os bot�es
        AtualizarBotoes();
    }

    private void AtualizarEstrelas()
    {
        estrelastxt.text =
            Estrelas.ToString();
    }
}