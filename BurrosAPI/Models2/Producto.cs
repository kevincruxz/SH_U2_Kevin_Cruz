using System;
using System.Collections.Generic;

namespace BurrosAPI.Models2;

public partial class Producto
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Imagen { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public int Precio { get; set; }
}
