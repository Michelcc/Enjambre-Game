using UnityEngine;
using TMPro;

public class EndingManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject panelIntro;
    public GameObject panelBossHUD;
    public GameObject panelDecision;
    public GameObject panelFinal;

    [Header("Final Text UI")]
    public TextMeshProUGUI finalTitle;
    public TextMeshProUGUI finalBody;

    private string finalChoice;

    void Start()
    {
        // Solo Intro visible al inicio
        if (panelIntro != null) panelIntro.SetActive(true);
        if (panelBossHUD != null) panelBossHUD.SetActive(false);
        if (panelDecision != null) panelDecision.SetActive(false);
        if (panelFinal != null) panelFinal.SetActive(false);

        // Leer elección guardada (si vino desde escena anterior)
        finalChoice = GameManagerEnjambre.Instance.finalChoice;
    }

    // Llamado por botón "Iniciar batalla" en Panel_Intro
    public void StartBattle()
    {
        if (panelIntro != null) panelIntro.SetActive(false);
        if (panelBossHUD != null) panelBossHUD.SetActive(true);
    }

    // Llamado por BossHealth cuando muere
    public void OnBossDefeated()
    {
        if (panelBossHUD != null) panelBossHUD.SetActive(false);

        if (finalChoice == "" || finalChoice == null)
        {
            // Mostrar panel de decisión si NO hubo elección antes
            if (panelDecision != null)
                panelDecision.SetActive(true);
        }
        else
        {
            // Ya tenía elección → mostrar final directo
            ShowFinal(finalChoice);
        }
    }

    // Llamado por los botones del panelDecision
    public void ChooseFinalAndShow(string choice)
    {
        finalChoice = choice;
        ShowFinal(choice);
    }

    private void ShowFinal(string choice)
    {
        if (panelDecision != null) panelDecision.SetActive(false);
        if (panelFinal != null) panelFinal.SetActive(true);

        switch (choice)
        {
            case "destroy":
                finalTitle.text = "Final: Destrucción";
                finalBody.text = "Decides destruir el enjambre para siempre...";
                break;

            case "control":
                finalTitle.text = "Final: Control";
                finalBody.text = "Tomas control del enjambre y lo sometes a tu voluntad...";
                break;

            case "ally":
                finalTitle.text = "Final: Alianza";
                finalBody.text = "Formas una alianza con el enjambre y cambias el destino del mundo...";
                break;
        }
    }
}

