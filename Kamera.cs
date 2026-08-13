using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vetites_3D
{
    public static class Kamera
    {
        public static float X = 0;
        public static float Y = 0;
        public static float Z = -70;
        public static double DolesSzog = 0;
        public static double ForgasSzog = 0;

        public static Pont KameraNezopont(Pont pont)
        {
            float x = pont.X - X;
            float y = pont.Y - Y;
            float z = pont.Z - Z;

            double forgasCos = Math.Cos(ForgasSzog);
            double forgasSin = Math.Sin(ForgasSzog);
            double dolesCos = Math.Cos(DolesSzog);
            double dolesSin = Math.Sin(DolesSzog);

            float dx = (float)(x * forgasCos - z * forgasSin);
            float tempZ = (float)(x * forgasSin + z * forgasCos);
            float dy = (float)(y * dolesCos - tempZ * dolesSin);
            float dz = (float)(y * dolesSin + tempZ * dolesCos);

            return new Pont(dx, dy, dz);
        }

        public static void MozgasHelyi(float jobbra, float felfele, float elore)
        {
            double forgas = ForgasSzog;
            double doles = DolesSzog;

            float forgasCos = (float)Math.Cos(forgas);
            float forgasSin = (float)Math.Sin(forgas);
            float dolesCos = (float)Math.Cos(doles);
            float dolesSin = (float)Math.Sin(doles);

            float jobbX = forgasCos;
            float jobbY = 0f;
            float jobbZ = -forgasSin;

            float felX = -forgasSin * dolesSin;
            float felY = dolesCos;
            float felZ = -forgasCos * dolesSin;

            float eloreX = forgasSin * dolesCos;
            float eloreY = dolesSin;
            float eloreZ = forgasCos * dolesCos;

            X += jobbra * jobbX + felfele * felX + elore * eloreX;
            Y += jobbra * jobbY + felfele * felY + elore * eloreY;
            Z += jobbra * jobbZ + felfele * felZ + elore * eloreZ;
        }
    }
}
