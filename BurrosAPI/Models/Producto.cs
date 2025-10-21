using System;
using System.Collections.Generic;

namespace BurrosAPI.Models;

public partial class Producto
{
    public int Id { get; set; }

    public string? Nombre { get; set; }

    public string? Imagen { get; set; }

    public int Precio { get; set; }

    public string? Descripcion { get; set; }
}
