using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Proxies.Pokemon.DTO
{
    public record PokemonListDTO<T>(int count,object next,object previous,List<T> results);
    public record Element(string name,string url);
    
}
