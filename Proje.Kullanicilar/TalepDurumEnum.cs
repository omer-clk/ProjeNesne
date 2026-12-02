using System;
using System.Collections.Generic;
using System.Text;

namespace Proje.Kullanicilar
{
    // Talep durumu string yerine enum, böylece "Onaylandi" / "Onaylandı" gibi yazım farkları hataya yol açmıyor
    public enum TalepDurumEnum
    {
        Beklemede,
        Onaylandi,
        Reddedildi
    }
}
