using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GTA7
{
    internal static class Map
    {
        static MapTile[,] mapTiles = new MapTile[60,60]; //Storleken av mappen är 5,5 men en extra som kommer ligga utanför så när man kör runt skapas bara hela tiles


        public static MapTile[,] MapTiles
        {
            get { return mapTiles; }
            set { mapTiles = value; }
        }



    }
}
