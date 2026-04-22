using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QLVali.Models;
using QLVali.Models.ProductModels;

namespace QLVali.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductAPIController : Controller
{
    private readonly QlbanVaLiContext _dbContext;

    public ProductAPIController(QlbanVaLiContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public IEnumerable<Product> GetAllProducts()
    {
        return _dbContext.TDanhMucSps
            .Select(p => new Product
            {
                MaSp = p.MaSp.Trim(),
                TenSp = p.TenSp,
                MaLoai = p.MaLoai.Trim(),
                AnhDaiDien = p.AnhDaiDien.Trim(),
                GiaNhoNhat = p.GiaNhoNhat
            })
            .ToList();
    }

    [HttpGet("{maloai}")]
    public IEnumerable<Product> GetProductsByMaloai(string maloai)
    {
        return _dbContext.TDanhMucSps
            .Where(p => p.MaLoai != null && p.MaLoai.Trim() == maloai.Trim())
            .Select(p => new Product
            {
                MaSp = p.MaSp.Trim(),
                TenSp = p.TenSp,
                MaLoai = p.MaLoai.Trim(),
                AnhDaiDien = p.AnhDaiDien.Trim(),
                GiaNhoNhat = p.GiaNhoNhat
            })
            .ToList();
    }
}                     