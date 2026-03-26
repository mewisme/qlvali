using QLVali.Models;
namespace QLVali.Repository
{
    public class LoaiSpRepository : ILoaiSpRepository
    {
        private readonly QlbanVaLiContext context;
        public LoaiSpRepository(QlbanVaLiContext context)
        {
            this.context = context;
        }

        public TLoaiSp Add(TLoaiSp loaiSp)
        {
            context.TLoaiSps.Add(loaiSp);
            context.SaveChanges();
            return loaiSp;
        }

        public TLoaiSp Delete(string maLoaiSp)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<TLoaiSp> GetAllLoaiSp()
        {
            return context.TLoaiSps;
        }

        public TLoaiSp GetLoaiSp(string maLoaiSp)
        {
            return context.TLoaiSps.Find(keyValues: maLoaiSp);
        }

        public TLoaiSp Update(TLoaiSp loaiSp)
        {
            context.Update(loaiSp);
            context.SaveChanges();
            return loaiSp;
        }
    }
}
