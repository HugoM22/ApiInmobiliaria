namespace Inmobiliaria.Api.Models;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#region Propietario
[Index(nameof(Email), IsUnique = true)]
public class Propietario
{
    [Key]
    public int IdPropietario { get; set; }

    [Required, MaxLength(60)]
    public string Nombre { get; set; } = "";

    [Required, MaxLength(60)]
    public string Apellido { get; set; } = "";

    [Required, MaxLength(20)]
    public string Dni { get; set; } = "";

    [MaxLength(30)]
    public string Telefono { get; set; } = "";

    [Required, EmailAddress, MaxLength(120)]
    public string Email { get; set; } = "";

    [Required]
    public string PasswordHash { get; set; } = "";

    public List<Inmueble> Inmuebles { get; set; } = new();
}
#endregion

#region Inmueble
public class Inmueble
{
    [Key]
    public int IdInmueble { get; set; }

    [Required, MaxLength(150)]
    public string Direccion { get; set; } = "";

    [MaxLength(40)]
    public string Tipo { get; set; } = "";

    [MaxLength(40)]
    public string Uso { get; set; } = "";

    public int Ambientes { get; set; }
    public int Superficie { get; set; }
    public double Latitud { get; set; }
    public double Longitud { get; set; }


    public double Valor { get; set; }

    public string Imagen { get; set; } = "";
    public bool Disponible { get; set; } = false;

    public int IdPropietario { get; set; }
    [ForeignKey(nameof(IdPropietario))]
    public Propietario? Duenio { get; set; }

    public List<Contrato> Contratos { get; set; } = new();
}
#endregion

#region Inquilino
public class Inquilino
{
    [Key]
    public int IdInquilino { get; set; }

    [Required, MaxLength(60)]
    public string Nombre { get; set; } = "";

    [Required, MaxLength(60)]
    public string Apellido { get; set; } = "";

    [Required, MaxLength(20)]
    public string Dni { get; set; } = "";

    [MaxLength(30)]
    public string Telefono { get; set; } = "";

    [Required, EmailAddress, MaxLength(120)]
    public string Email { get; set; } = "";

    public List<Contrato> Contratos { get; set; } = new();
}
#endregion

#region Contrato
public class Contrato
{
    [Key]
    public int IdContrato { get; set; }

    public DateTime FechaInicio { get; set; }
    public DateTime FechaFinalizacion { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal MontoAlquiler { get; set; }

    public bool Estado { get; set; }

    public int IdInquilino { get; set; }
    [ForeignKey(nameof(IdInquilino))]
    public Inquilino? Inquilino { get; set; }

    public int IdInmueble { get; set; }
    [ForeignKey(nameof(IdInmueble))]
    public Inmueble? Inmueble { get; set; }

    public List<Pago> Pagos { get; set; } = new();
}
#endregion

#region Pago
[Index(nameof(IdContrato), nameof(Nro), IsUnique = true)]
public class Pago
{
    [Key]
    public int IdPago { get; set; }

    public int Nro { get; set; }
    public DateTime Fecha { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Importe { get; set; }

    public int IdContrato { get; set; }
    [ForeignKey(nameof(IdContrato))]
    public Contrato? Contrato { get; set; }
}
#endregion
/*

*/