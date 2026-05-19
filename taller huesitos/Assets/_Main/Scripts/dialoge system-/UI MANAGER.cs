using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIMANAGER : MonoBehaviour
{

    [SerializeField]
    private GameObject _PanelDialogo;
    [SerializeField]
    private TMP_Text _TextDialoge;

    [Header("Botones")]
    [SerializeField]
    private TMP_Text[] _TextButton;


    private void Awake()
    {
        
    }

    private void Start()
    {
        _TextDialoge.text = "encuentras a tu amigo, que hacer??";

        _TextButton[0].text = "VOLVER!!";
        _TextButton[1].text = "Salir Corriendo";
        _TextButton[2].text = "Salir con ella";
    }

    private void Update()
    {
        


    }



}



