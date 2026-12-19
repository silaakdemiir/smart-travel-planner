using Microsoft.EntityFrameworkCore;
using SmartTravel.Core.Interfaces;

namespace SmartTravel.Data;

public class Repository<T> : IRepository<T> where T : class
{
    private AppDbContext _context;
    private DbSet<T> _tablo;

    public Repository(AppDbContext context)
    {
        _context = context;
        _tablo = context.Set<T>();
    }

    public List<T> TumunuGetir()
    {
        return _tablo.ToList();
    }

    public T? IdyeGoreGetir(int id)
    {
        return _tablo.Find(id);
    }

    public void Ekle(T nesne)
    {
        try
        {
            _tablo.Add(nesne);
            _context.SaveChanges();
        }
        catch (Exception)
        {
            throw new Exception("Kayıt eklenirken hata oluştu.");
        }
    }

    public void Guncelle(T nesne)
    {
        try
        {
            _tablo.Update(nesne);
            _context.SaveChanges();
        }
        catch (Exception)
        {
            throw new Exception("Kayıt güncellenirken hata oluştu.");
        }
    }

    public void Sil(T nesne)
    {
        try
        {
            _tablo.Remove(nesne);
            _context.SaveChanges();
        }
        catch (Exception)
        {
            throw new Exception("Kayıt silinirken hata oluştu.");
        }
    }
}