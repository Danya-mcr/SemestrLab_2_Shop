using Core;
using Models;
using System.Text.RegularExpressions;

namespace Repository
{
    public class AlbumRepository : CRUDRepository<Album>
    {
        public AlbumRepository(AbstractContext<Album> cntxt) : base(cntxt) { }
    }
}
