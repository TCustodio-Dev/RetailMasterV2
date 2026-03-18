using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RetailMasterV2.Models
{
    public partial class tb_funcionarios
    {
        [Key]
        public int fun_id { get; set; }

        [Required]
        [StringLength(100)]

        public string fun_nome { get; set; }

        [Required]
        [StringLength(50)]

        public string fun_cargo { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal fun_salario { get; set; }

        public DateTime fuun_data_contratacao { get; set; }
    }
}

