using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace RHControl.Models;

public class Cargo
{
    [Key]
    [DisplayName("Id Cargo")]
    public int IdCargo { get; set; }

    [Required(ErrorMessage = "Informe o nome do Cargo")]
    public string NomeCargo { get; set; }
    
    [Required(ErrorMessage = "Informe a descrição do cargo")]
    [StringLength(100, ErrorMessage = " A Descricao deve ter até 100 caracteres")]
    [MinLength(3, ErrorMessage = "A Descricao deve pelo menos 3 Caracteres")]
    [Display(Name = "Descricao")]
    public string? Descricao { get; set; }
    
    [Required(ErrorMessage = "Informe a DataCriacao de criação do cargo")]
    public DateTime DataCriacao { get; set; } = DateTime.Now;

    //  Um cargo pode ter vários funcionários
    public List<Funcionario> Funcionarios { get; set; } = new();
}