using System.Collections.Generic;

namespace Encc.Sydgm.Identity
{
    public class Niveau : Referentiel
    {
        public virtual ICollection<Structure> Structures { get; set; }

    }
}
