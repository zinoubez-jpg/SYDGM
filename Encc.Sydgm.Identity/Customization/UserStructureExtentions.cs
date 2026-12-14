using System.ComponentModel.DataAnnotations.Schema;

namespace Encc.Sydgm.Identity
{
    public partial class User
    {
        [NotMapped]
        public string FullName { get => $"{Nom} {Prenom}"; }

    }
}
