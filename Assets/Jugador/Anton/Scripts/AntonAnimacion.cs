using UnityEngine;

[RequireComponent(typeof(Animator), typeof(SpriteRenderer), typeof(AbejaControl))]
public sealed class AntonAnimacion : MonoBehaviour
{
    private static readonly int Vuelo = Animator.StringToHash("Base Layer.Vuelo");
    private static readonly int Arriba = Animator.StringToHash("Base Layer.Arriba");
    private static readonly int Abajo = Animator.StringToHash("Base Layer.Abajo");
    private static readonly int Derecha = Animator.StringToHash("Base Layer.Derecha");
    private static readonly int Izquierda = Animator.StringToHash("Base Layer.Izquierda");

    private Animator animator;
    private SpriteRenderer imagen;
    private AbejaControl control;
    private int estado;
    private int prioridad;
    private float finAccion;
    private float inicioDanio;
    private float finParpadeo;
    private bool cargaPendiente;
    private bool remateMostrado;

    public bool Muriendo { get; private set; }

    private void Awake()
    {
        animator = GetComponent<Animator>();
        imagen = GetComponent<SpriteRenderer>();
        control = GetComponent<AbejaControl>();
    }

    public void Disparo() => Accion("Disparo", 2, 5, 16, 75);
    public void Parry(bool exito) => Accion(exito ? "ParryExito" : "ParryFallo", exito ? 4 : 3, 0, 16, 32);
    public void CargarEspecial() => cargaPendiente = true;
    public void Especial()
    {
        cargaPendiente = false;
        Accion("Especial", 6, 26, 40, 40);
    }

    public void Danio(float invulnerabilidad)
    {
        inicioDanio = Time.time;
        finParpadeo = Time.time + invulnerabilidad;
        Accion("Danio", 6, 0, 20, 30);
    }

    public void Morir()
    {
        imagen.forceRenderingOff = false;
        Muriendo = true;
        Accion("Muerte", 7, 0, 40, 24);
    }

    private void Accion(string nombre, int nivel, int inicio, int total, int fps)
    {
        if (Time.time < finAccion && nivel < prioridad)
            return;

        prioridad = nivel;
        finAccion = Time.time + (total - inicio) / (float)fps;
        estado = Animator.StringToHash("Base Layer." + nombre);
        animator.Play(estado, 0, inicio / (float)total);
    }

    private void LateUpdate()
    {
        if (Muriendo)
        {
            AnimatorStateInfo muerte = animator.GetCurrentAnimatorStateInfo(0);
            if (muerte.fullPathHash != estado || muerte.normalizedTime < 1f)
                return;

            if (!remateMostrado)
            {
                remateMostrado = true;
                return;
            }

            Muriendo = false;
            gameObject.SetActive(false);
            return;
        }

        float desdeDanio = Time.time - inicioDanio;
        imagen.forceRenderingOff = Time.time < finParpadeo &&
            desdeDanio >= 0.18f && Mathf.FloorToInt(desdeDanio * 12f) % 2 != 0;

        if (Time.time < finAccion)
            return;

        if (cargaPendiente)
        {
            cargaPendiente = false;
            Accion("CargaEspecial", 2, 0, 26, 36);
            return;
        }

        Vector2 entrada = control.Entrada;
        int siguiente = Vuelo;
        if (entrada != Vector2.zero)
        {
            siguiente = Mathf.Abs(entrada.y) >= Mathf.Abs(entrada.x)
                ? (entrada.y > 0 ? Arriba : Abajo)
                : (entrada.x > 0 ? Derecha : Izquierda);
        }

        if (siguiente != estado)
        {
            float fase = prioridad == 0
                ? animator.GetCurrentAnimatorStateInfo(0).normalizedTime % 1f
                : 0f;
            animator.Play(siguiente, 0, fase);
            estado = siguiente;
        }
        prioridad = 0;
    }
}

