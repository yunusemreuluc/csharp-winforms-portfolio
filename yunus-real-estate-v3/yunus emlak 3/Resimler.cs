using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace yunus_emlak_3
{
    internal class Resimler
    {
        public byte[] ResimYükleme(System.Drawing.Image Resim)
        {
            using (MemoryStream ms=new MemoryStream())
            {
                Resim.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }
        public Image ResimGetirme(byte[] GelenByteArray)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                Image Resim = Image.FromStream(ms);
                return Resim;
            }
        }
    }
}
