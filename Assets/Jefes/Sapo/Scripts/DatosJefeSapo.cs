using System;

[Serializable] public sealed class DatosJefeSapo
{
    public int timelineFps;
    public float pixelsPerUnit;
    public float[] canvas, pivot;
    public Secuencia[] animaciones;
    public Eventos events;
    [Serializable] public class Secuencia { public string name; public bool loop; public int totalTicks; public Cuadro[] timeline; public float[] canvas, pivot; }
    [Serializable] public class Cuadro { public string sprite; public int tick, holdTicks; }
    [Serializable] public class Boca { public int frame; public float x, y; }
    [Serializable] public class Lengua { public int[] extendFrames, activeFrames, retractFrames; public Boca[] mouthAnchors; public bool bakedTongue; }
    [Serializable] public class Mosquitos { public int[] spawnFrames; public Boca[] mouthAnchors; }
    [Serializable] public class Eventos { public Lengua tongue; public Mosquitos mosquitoes; }
}
