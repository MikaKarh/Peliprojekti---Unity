using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UINautto : MonoBehaviour
{
    public GameObject uiKuvaObj;

    public Image uiImage;

    public TextMeshProUGUI uiTeksti;

    public Sprite teippiSprite;
    public Sprite tyokalupakkiSprite;
    public Sprite sorkkarautaSprite;
    public Sprite taskulamppuSprite;

    public void AsetaUI(string esineNimi, bool onKannossa)
    {
        if (onKannossa)
        {
            uiKuvaObj.SetActive(true);

            uiTeksti.text = esineNimi;

            switch (esineNimi)
            {
                case "ilmastointiteippi":
                    uiImage.sprite = teippiSprite;
                    break;
                case "tyokalupakki":
                    uiImage.sprite = tyokalupakkiSprite;
                    break;
                case "sorkkarauta":
                    uiImage.sprite = sorkkarautaSprite;
                    break;
                case "taskulamppu":
                    uiImage.sprite = taskulamppuSprite;
                    break;
                default:
                    uiImage.sprite = null;
                    break;
            }
        }
        else
        {
            uiKuvaObj.SetActive(false);
            uiTeksti.text = "";
        }
    }
}