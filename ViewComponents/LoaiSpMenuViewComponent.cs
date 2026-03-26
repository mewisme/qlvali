using Microsoft.AspNetCore.Mvc;
using QLVali.Repository;

namespace QLVali.ViewComponents
{
    public class LoaiSpMenuViewComponent : ViewComponent
    {
        private readonly ILoaiSpRepository loaiSpRepository;

        public LoaiSpMenuViewComponent(ILoaiSpRepository loaiSpRepositoryParam)
        {
            loaiSpRepository = loaiSpRepositoryParam;
        }

        public IViewComponentResult Invoke()
        {
            var loaiSp = loaiSpRepository.GetAllLoaiSp().OrderBy(x => x.Loai);
            return View(loaiSp);
        }
    }
}