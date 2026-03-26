using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLVali.Models;
using QLVali.ViewModels;
using System.Diagnostics;
using X.PagedList;

namespace QLVali.Controllers
{
    public class HomeController : Controller
    {
        QlbanVaLiContext db = new QlbanVaLiContext();
        public IActionResult Index(int? page)
        {
            int pageSize = 8;
            int pageNumber = page ?? 1;

            var listProduct = db.TDanhMucSps.AsNoTracking().OrderBy(x=>x.TenSp);

            var pagedList = new PagedList<TDanhMucSp>(listProduct, pageNumber, pageSize);

            return View(pagedList);
        }

        public IActionResult SanPhamTheoLoai(String maLoai, int? page)
        {

            int pageSize = 8;
            int pageNumber = page ?? 1;

            var listProduct = db.TDanhMucSps.Where(x => x.MaLoai == maLoai).OrderBy(x => x.TenSp).ToList();

            var pagedList = new PagedList<TDanhMucSp>(listProduct, pageNumber, pageSize);

            ViewBag.MaLoai = maLoai;

            return View(pagedList);
        }

        public IActionResult ChiTietSanPham(String maSp)
        {
            var sp = db.TDanhMucSps.Where(x => x.MaSp == maSp).FirstOrDefault();
            var listAnh = db.TAnhSps.Where(x => x.MaSp == maSp).ToList();
            ViewBag.listAnh = listAnh;
            return View(sp);
        }

        public IActionResult ProductDetail(string maSp)
        {
            var sanPham = db.TDanhMucSps.SingleOrDefault(item => item.MaSp == maSp);
            var anhSanPham = db.TAnhSps.Where(item => item.MaSp == maSp).ToList();
            var homeProductDetailViewModel = new HomeProductDetailViewModel() { danhMucSp = sanPham, listAnh = anhSanPham };
            return View(homeProductDetailViewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
