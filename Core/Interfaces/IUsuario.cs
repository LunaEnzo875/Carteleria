using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core.Entidades;
using Core.Dto;
namespace Core.Interfaces;

    public interface IUsuario
    {
        public IEnumerable<DtoUsuario> GetUsuarios();    
    }