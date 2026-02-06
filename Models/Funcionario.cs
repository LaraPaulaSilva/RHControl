using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RHControl.Models;

public class Funcionario
{
    [Key]
    [Display(Name = "IdFuncionario")]
    public int IdFuncionario { get; set; }
    
    [Required(ErrorMessage = "Informe o nome")]
    [StringLength(100, ErrorMessage = " O Nome deve ter até 100 caracteres")]
    [MinLength(3, ErrorMessage = "O nome deve pelo menos 3 Caracteres")]
    [Display(Name = "Nome")]
    public string NomeFuncionario { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Informe o CPF")]
    [StringLength(14, MinimumLength = 14, ErrorMessage = "O CPF deve conter exatamente 14 dígitos.")]
    [Display(Name = "CPF")]
    public string CPF { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o Email.")]
    [EmailAddress (ErrorMessage = "Email inválido")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Informe o Telefone.")]
    [Phone]
    [Display(Name = "Telefone")]
    public string Telefone { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Informe a data de nascimento.")]
    [Display(Name = "Data de Nascimento")]
    public DateTime DataNascimento { get; set; }
    
    [Required(ErrorMessage = "Informe a data de contratação.")]
    [Display(Name = "Data de Contratacao")]
    public DateTime DataContratacao { get; set; }
    
    [Required(ErrorMessage = "Informe o salario.")]
    [Display(Name = "Salario")]
    public decimal Salario { get; set; }
    
    [Required(ErrorMessage = "Informe o Cargo")]
    [Display(Name = "Cargo")]
    public int IdCargo { get; set; }

    [ForeignKey("IdCargo")]
    public Cargo? Cargo { get; set; }}