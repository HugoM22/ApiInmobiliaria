namespace Inmobiliaria.Api.Models;

public record LoginRequest(string Email, string Password);
public record TokenResponse(string Token);

// Perfil
public record PropietarioDto(string Email, string Nombre, string Apellido, string Telefono, string Dni);
public record PropietarioUpdateDto(string Nombre, string Apellido, string Telefono);
public record ChangePasswordDto(string PasswordActual, string PasswordNueva);

// Inmuebles
public record InmuebleCreateDto(string Direccion, string? Tipo, string? Uso, int Ambientes, int Superficie,double Latitud, double Longitud, double Valor);
public record InmuebleDto(int IdInmueble, string Direccion,string Tipo,string Uso,int Ambientes, int Superficie, double Latitud, double Longitud ,string? Imagen, bool Disponible);
public record ToggleInmuebleDto(bool Habilitar);

// Contratos y Pagos
public record PagoDto(int IdPago, int Nro, DateTime Fecha, decimal Importe);
public record ContratoDto(int IdContrato, DateTime FechaInicio, DateTime FechaFinalizacion,
                          decimal MontoAlquiler, IEnumerable<PagoDto> Pagos);