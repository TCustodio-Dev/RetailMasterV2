using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RetailMasterV2.Models
{
    public partial class tb_fornecedores
    {
        [Key]
        public int for_id { get; set; }

        [Required]
        [StringLength(200)]

        public string for_nome { get; set; }

        [Required]
        [StringLength(20)]

        public string for_cnpj { get; set; }

        [Required]
        [StringLength(14)]

        public string for_telefone { get; set; }

        [StringLength(50)]

        public string for_email { get; set; }
    }
}

