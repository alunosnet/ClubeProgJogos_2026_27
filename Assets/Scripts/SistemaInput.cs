using UnityEngine;

public class SistemaInput : MonoBehaviour
{
    InputSystem_Actions inputActions;
    public static SistemaInput instance;
    public float EixoHorizontal; //-1 0 1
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
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        LerEixoHorizontal();
    }
}
