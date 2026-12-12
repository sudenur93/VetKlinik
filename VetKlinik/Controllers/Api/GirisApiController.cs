using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Models;

namespace VetKlinik.Controllers.Api;

[ApiController]
[Route("api")]
public class GirisApiController(SignInManager<IdentityUser> signInManager) : ControllerBase
{
    [HttpPost("giris")]
    public async Task<IActionResult> Giris(GirisIstegi istek)
    {
        var sonuc = await signInManager.PasswordSignInAsync(istek.Email, istek.Sifre, isPersistent: false, lockoutOnFailure: false);
        if (!sonuc.Succeeded)
            return Unauthorized(new { hata = "E-posta veya şifre hatalı." });

        return Ok(new { mesaj = "Giriş başarılı.", email = istek.Email });
    }

    [HttpPost("cikis")]
    public async Task<IActionResult> Cikis()
    {
        await signInManager.SignOutAsync();
        return Ok(new { mesaj = "Çıkış yapıldı." });
    }
}