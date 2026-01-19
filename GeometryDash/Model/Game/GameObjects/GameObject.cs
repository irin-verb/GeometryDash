using Model.Game.GameObjects.Other;
using Model.Game.Geometry.Polygons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Game.GameObjects
{
    public abstract class GameObject 
    {
        public GeometryObject Shape { get; }

        public GameObject(GeometryObject parShape)
        {
            Shape = parShape;
        }

        public abstract PlayerIntersectionResult OnPlayerIntersection(Player player);    

        public IntersectionType GetIntersection(GameObject parObj) => Shape.GetIntersection(parObj.Shape);
        public IntersectionType GetIntersection(GeometryObject parObj) => Shape.GetIntersection(parObj);



    }
}
