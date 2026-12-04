using System.ComponentModel.DataAnnotations;

namespace TransformadoresApp.Models.Purchasing
{
    public class Supplier
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El código es obligatorio.")]
        [StringLength(20, ErrorMessage = "El código no puede superar los 20 caracteres.")]
        [Display(Name = "Código")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "La razón social es obligatoria.")]
        [StringLength(150, ErrorMessage = "La razón social no puede superar los 150 caracteres.")]
        [Display(Name = "Razón Social")]
        public string BusinessName { get; set; } = string.Empty;

        [StringLength(150, ErrorMessage = "El nombre comercial no puede superar los 150 caracteres.")]
        [Display(Name = "Nombre Comercial")]
        public string? FantasyName { get; set; }

        [StringLength(20, ErrorMessage = "El identificador fiscal no puede superar los 20 caracteres.")]
        [RegularExpression(
        @"^(?=.*\d)[A-Za-z0-9]+(?:[ .-]?[A-Za-z0-9]+)*$",
        ErrorMessage = "Ingresá un CUIT, RUT o NIT válido. Se admiten letras, números, puntos, espacios y guiones, y debe contener al menos un número.")]
        [Display(Name = "CUIT / RUT / NIT")]
        public string? TaxId { get; set; }

        [StringLength(150, ErrorMessage = "El email no puede superar los 150 caracteres.")]
        [EmailAddress(ErrorMessage = "Ingresá un correo electrónico válido.")]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        [StringLength(50, ErrorMessage = "El teléfono no puede superar los 50 caracteres.")]
        [RegularExpression(
            @"^(?=(?:\D*\d){8,15}\D*$)[0-9+().\s-]+$",
            ErrorMessage = "El teléfono debe contener entre 8 y 15 números. Podés utilizar +, espacios, guiones y paréntesis.")]
        [Display(Name = "Teléfono")]
        public string? Phone { get; set; }

        [StringLength(200, ErrorMessage = "La dirección no puede superar los 200 caracteres.")]
        [RegularExpression(
        @"^(?=.*[\p{L}\p{M}])[\p{L}\p{M}\d\s.,#'’ºª°/-]+$",
        ErrorMessage = "La dirección debe contener letras y solo puede incluir números y caracteres habituales de un domicilio.")]
        [Display(Name = "Dirección")]
        public string? Address { get; set; }

        [StringLength(100, ErrorMessage = "La ciudad no puede superar los 100 caracteres.")]
        [RegularExpression(
        @"^(?=.*[\p{L}\p{M}])[\p{L}\p{M}\s.'’-]+$",
        ErrorMessage = "La ciudad debe contener letras y no puede incluir números.")]
        [Display(Name = "Ciudad")]
        public string? City { get; set; }

        [StringLength(100, ErrorMessage = "La provincia no puede superar los 100 caracteres.")]
        [RegularExpression(
        @"^(?=.*[\p{L}\p{M}])[\p{L}\p{M}\s.'’-]+$",
        ErrorMessage = "La provincia debe contener letras y no puede incluir números.")]
        [Display(Name = "Provincia")]
        public string? Province { get; set; }

        [StringLength(100, ErrorMessage = "El país no puede superar los 100 caracteres.")]
        [RegularExpression(
        @"^(?=.*[\p{L}\p{M}])[\p{L}\p{M}\s.'’-]+$",
        ErrorMessage = "El país debe contener letras y no puede incluir números.")]
        [Display(Name = "País")]
        public string? Country { get; set; }

        [StringLength(500, ErrorMessage = "Las observaciones no pueden superar los 500 caracteres.")]
        [Display(Name = "Observaciones")]
        public string? Notes { get; set; }

        public bool IsActive { get; set; } = true;
    }
}