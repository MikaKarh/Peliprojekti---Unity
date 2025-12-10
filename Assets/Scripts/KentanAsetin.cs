using UnityEngine;

public class KentanAsetin : MonoBehaviour
{
    private GameObject ilmastointiteippiObj;
    private GameObject tyokalupakkiObj;
    private GameObject sorkkarautaObj;
    private GameObject taskulamppuObj;

    void Start()
    {
        ilmastointiteippiObj = GameObject.Find("ilmastointiteippi");
        if (ilmastointiteippiObj != null)
        {
            ilmastointiteippiObj.transform.position = new Vector3(-7f, 0f, 7f);
        }
        else
        {
            Debug.LogError("Not Found");
        }

        tyokalupakkiObj = GameObject.Find("tyokalupakki");
        if (tyokalupakkiObj != null)
        {
            tyokalupakkiObj.transform.position = new Vector3(6f, 0f, -7f);
        }
        else
        {
            Debug.LogError("Not Found");
        }

        sorkkarautaObj = GameObject.Find("sorkkarauta");
        if (sorkkarautaObj != null)
        {
            sorkkarautaObj.transform.position = new Vector3(-7f, 1f, -7f);
        }
        else
        {
            Debug.LogError("Not Found");
        }

        taskulamppuObj = GameObject.Find("taskulamppu");
        if (taskulamppuObj != null)
        {
            taskulamppuObj.transform.position = new Vector3(7f, 1f, 7f);
        }
        else
        {
            Debug.LogError("Not Found");
        }
    }

    void Update()
    {

    }
}