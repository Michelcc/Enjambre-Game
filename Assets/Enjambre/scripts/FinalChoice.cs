using UnityEngine;

public class FinalChoice : MonoBehaviour
{
    public void ChooseDestroy() { GameManagerEnjambre.Instance.SetFinalChoice("destroy"); GameManagerEnjambre.Instance.Load("99_Endings"); }
    public void ChooseControl() { GameManagerEnjambre.Instance.SetFinalChoice("control"); GameManagerEnjambre.Instance.Load("99_Endings"); }
    public void ChooseAlly() { GameManagerEnjambre.Instance.SetFinalChoice("ally"); GameManagerEnjambre.Instance.Load("99_Endings"); }
}
