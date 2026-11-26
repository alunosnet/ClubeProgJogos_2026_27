using UnityEngine;

/// <summary>
/// Esta classe é um Singletone que se vai instanciar a ela própria e da qual só existe uma instância
/// </summary>
public class SistemaInput : MonoBehaviour
{
    InputSystem_Actions inputActions;
    public static SistemaInput instance;
    public float EixoHorizontal; //-1 0 1
    public bool Saltou; // Saltar 
    public void Awake()
    {
        //garantir que só existe um
        if (instance!=null && instance != this)
        {
            Destroy(this);
            return;
        }
        //criar uma instancia
        instance = this;
        inputActions = new InputSystem_Actions();
    }
    private void OnEnable()
    {
        inputActions.Enable();
    }
    private void OnDisable()
    {
        inputActions.Disable();
    }
    private void LerEixoHorizontal()
    {
        Vector2 movimento = inputActions.Player.Move.ReadValue<Vector2>();
        EixoHorizontal = movimento.x;
    }
    private void LerSaltar()
    {
        //Ler o estado da tecla (só executa na frame atual)
        Saltou = inputActions.Player.Jump.triggered;
        if (Saltou) Debug.Log("SAltou");
    }
    // Update is called once per frame
    void Update()
    {
        LerEixoHorizontal();
        LerSaltar();
    }
}
